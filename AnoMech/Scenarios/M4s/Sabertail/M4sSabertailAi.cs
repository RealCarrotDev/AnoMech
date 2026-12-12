using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.Sabertail.M4sSabertailScenario;

namespace AnoMech.Scenarios.M4s.Sabertail;

public sealed class M4sSabertailAi : IScenarioAi<Rolls<M4sSabertailRolls>>
{
    public string Name => "Light parties stack on their healer, west and east, weaving behind the exaflares; then out of Wicked Special";

    private const float Margin = 1f;
    private const float Speed = 6f;
    private const float PlanStart = 3f;
    private const float PlanEnd = 14.5f;
    private const float InnerX = 6f;
    private const float OuterX = 19f;
    private const float EdgeZ = 14f;

    private static readonly PartyRole[] WestParty = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M4sSabertailRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var times = new[] { PlanStart }.Concat(Scenario.Steps.Select(t => t + 0.05f)).ToArray();
        var west = Plan(rolls, times, -1f);
        var east = Plan(rolls, times, 1f);
        for (var i = 0; i < times.Length; i++)
        {
            var w = west[i];
            var e = east[i];
            ai.Move(times[i], () => ByRole(role => WestParty.Contains(role) ? w : e), jitter: 0.1f);
        }
        var sides = rolls.SidesCleaved;
        ai.Move(PlanEnd, () => ByRole(role => DodgeSpecial(sides, WestParty.Contains(role) ? -1f : 1f)), jitter: 0.1f);
    }

    private static Vector3 DodgeSpecial(bool sidesCleaved, float side) => new(side * (sidesCleaved ? 2f : 15f), 0f, 0f);

    private static Vector3[] Plan(Rolls<M4sSabertailRolls> rolls, float[] times, float side)
    {
        var explosions = Scenario.Explosions(rolls).ToArray();
        var grid = new List<Vector3>();
        for (var x = InnerX; x <= OuterX; x += 1f)
            for (var z = -EdgeZ; z <= EdgeZ; z += 1f)
                grid.Add(new Vector3(side * x, 0f, z));

        bool Unsafe(Vector3 p, float time) => explosions.Any(e => MathF.Abs(e.Time - time) < 0.01f && Vector3.Distance(p, e.At) < Scenario.ExaflareRadius + Margin);

        var layers = times.Length;
        var cost = new float[layers][];
        var from = new int[layers][];
        cost[0] = grid.Select(p => explosions.Where(e => e.Time <= times[1]).Any(e => Unsafe(p, e.Time)) ? float.PositiveInfinity : 0f).ToArray();
        from[0] = new int[grid.Count];
        for (var i = 1; i < layers; i++)
        {
            var start = times[i];
            var end = i + 1 < layers ? times[i + 1] : PlanEnd;
            var inSegment = explosions.Select(e => e.Time).Distinct().Where(t => t > start && t <= end).ToArray();
            cost[i] = Enumerable.Repeat(float.PositiveInfinity, grid.Count).ToArray();
            from[i] = new int[grid.Count];
            for (var a = 0; a < grid.Count; a++)
            {
                if (float.IsPositiveInfinity(cost[i - 1][a])) continue;
                var p = grid[a];
                for (var b = 0; b < grid.Count; b++)
                {
                    var q = grid[b];
                    var distance = Vector3.Distance(p, q);
                    if (distance > Speed * (end - start)) continue;
                    var total = cost[i - 1][a] + distance;
                    if (total >= cost[i][b]) continue;
                    if (inSegment.Any(t => Unsafe(Along(p, q, distance, t - start), t))) continue;
                    cost[i][b] = total;
                    from[i][b] = a;
                }
            }
        }

        var last = Enumerable.Range(0, grid.Count).OrderBy(b => cost[layers - 1][b]).First();
        if (float.IsPositiveInfinity(cost[layers - 1][last]))
            throw new InvalidOperationException("no path through Sabertail");
        var path = new Vector3[layers];
        for (var i = layers - 1; i >= 0; i--)
        {
            path[i] = grid[last];
            last = from[i][last];
        }
        return path;
    }

    private static Vector3 Along(Vector3 p, Vector3 q, float distance, float elapsed)
        => distance < 0.01f ? q : p + (q - p) * MathF.Min(1f, Speed * elapsed / distance);

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
