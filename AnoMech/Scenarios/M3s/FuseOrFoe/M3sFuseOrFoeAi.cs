using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M3s.FuseOrFoe.M3sFuseOrFoeScenario;

namespace AnoMech.Scenarios.M3s.FuseOrFoe;

public sealed class M3sFuseOrFoeAi : IScenarioAi<Rolls<M3sFuseOrFoeRolls>>
{
    public string Name => "Weave the spin and rings together, spread on the rings' safe ground, then six in and two out for the late fuses";

    private const float Margin = 1f;
    private const float Speed = 6f;
    private const float Reach = 14f;
    private const float PlanStart = 10.5f;
    private const float PlanEnd = 23.6f;
    private const float OutsideCircle = 12f;
    private const float InsideDonut = 3f;

    private static readonly Vector3[] FirstSpreadSpots =
        [new(14.5f, 0f, 9f), new(9f, 0f, 14.5f), new(-14.5f, 0f, -9f), new(-9f, 0f, -14.5f),
         new(5f, 0f, -11f), new(11f, 0f, -5f), new(-5f, 0f, 11f), new(-11f, 0f, 5f)];

    private static readonly Vector3[] LateSpots =
        [new(7f, 0f, 7f), new(-7f, 0f, -7f), new(13f, 0f, -13f), new(-13f, 0f, 13f)];

    private static readonly Dictionary<PartyRole, int> Region = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsA] = 0,
        [PartyRole.OffTank] = 1, [PartyRole.MeleeDpsB] = 1,
        [PartyRole.ShieldHealer] = 2, [PartyRole.PhysRangedDps] = 2,
        [PartyRole.RegenHealer] = 3, [PartyRole.CasterDps] = 3,
    };

    private static readonly Dictionary<PartyRole, float> ClockSpot = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 90f, [PartyRole.ShieldHealer] = 180f, [PartyRole.RegenHealer] = 270f,
        [PartyRole.MeleeDpsA] = 315f, [PartyRole.MeleeDpsB] = 45f, [PartyRole.CasterDps] = 135f, [PartyRole.PhysRangedDps] = 225f,
    };

    private static readonly float[] PairBearing = [0f, 90f, 180f, 270f];

    private sealed record Hazard(float Time, Func<Vector3, bool> Unsafe);

    public void Run(Rolls<M3sFuseOrFoeRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var times = new[] { PlanStart }.Concat(Enumerable.Range(0, Scenario.Spins).Select(k => Scenario.SpinTime(k) + 0.1f)).ToArray();
        var path = Plan(rolls, times);
        for (var i = 0; i < path.Length; i++)
        {
            var spot = path[i];
            ai.Move(times[i], () => ByRole(_ => spot), jitter: 0.1f);
        }

        var nw = rolls.FirstRainNorthwest;
        var shorts = rolls.ShortFuses;
        ai.Move(PlanEnd, () => ByRole(role => Frame(nw, FirstSpreadSpots[Region[role] * 2 + (RoleGroup.Supports.Contains(role) ? 0 : 1)])), jitter: 0.1f, sprint: true);
        ai.Move(Scenario.ShortGoesOff + 0.5f, () => ByRole(role => shorts.Contains(role) ? Vector3.Zero : Frame(nw, LateSpots[Region[role]])), jitter: 0.1f);

        var radius = rolls.Burning ? InsideDonut : OutsideCircle;
        var spread = rolls.LariatKind.OnEveryone;
        ai.Move(Scenario.LongGoesOff + 0.2f, () => ByRole(role => OnBearing(spread ? ClockSpot[role] : PairBearing[Region[role]], radius)), jitter: 0.1f);
    }

    private static Vector3 Frame(bool firstRainNorthwest, Vector3 p) => firstRainNorthwest ? p : new Vector3(p.Z, 0f, -p.X);

    private static Vector3[] Plan(Rolls<M3sFuseOrFoeRolls> rolls, float[] times)
    {
        var hazards = Hazards(rolls);
        var grid = new List<Vector3>();
        for (var x = -Reach; x <= Reach; x += 1f)
            for (var z = -Reach; z <= Reach; z += 1f)
                grid.Add(new Vector3(x, 0f, z));

        var layers = times.Length;
        var cost = new float[layers][];
        var from = new int[layers][];
        cost[0] = grid.Select(p => hazards.Where(h => h.Time <= times[1]).Any(h => h.Unsafe(p)) ? float.PositiveInfinity : 0f).ToArray();
        from[0] = new int[grid.Count];
        for (var i = 1; i < layers; i++)
        {
            var start = times[i];
            var end = i + 1 < layers ? times[i + 1] : PlanEnd;
            var inSegment = hazards.Where(h => h.Time > start && h.Time <= end).ToArray();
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
                    if (inSegment.Any(h => h.Unsafe(Along(p, q, distance, h.Time - start)))) continue;
                    cost[i][b] = total;
                    from[i][b] = a;
                }
            }
        }

        var last = Enumerable.Range(0, grid.Count).OrderBy(b => cost[layers - 1][b] + grid[b].Length()).First();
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

    private static List<Hazard> Hazards(Rolls<M3sFuseOrFoeRolls> rolls)
    {
        var hazards = new List<Hazard>();
        var first = Scenario.SpinRotation(rolls, 0);
        hazards.Add(new(Scenario.BossSpinLands, p => InCone(new Vector3(MathF.Sin(first), 0f, MathF.Cos(first)), p)));
        for (var k = 0; k < Scenario.Spins; k++)
        {
            var r = Scenario.SpinRotation(rolls, k);
            var facing = new Vector3(MathF.Sin(r), 0f, MathF.Cos(r));
            hazards.Add(new(Scenario.SpinTime(k), p => InCone(facing, p)));
        }
        foreach (var (wave, at) in new[] { (0, Scenario.FirstRainAt), (1, Scenario.SecondRainAt) })
        {
            var centres = Scenario.RainCentres(rolls, wave);
            hazards.Add(new(at, p => centres.Any(c => Vector3.Distance(p, c) < 8f + Margin)));
            hazards.Add(new(at + Scenario.RainInterval, p => centres.Any(c => Between(Vector3.Distance(p, c), 8f, 16f))));
            hazards.Add(new(at + 2f * Scenario.RainInterval, p => centres.Any(c => Between(Vector3.Distance(p, c), 16f, 24f))));
        }
        return hazards;
    }

    private static bool Between(float d, float inner, float outer) => d > inner - Margin && d < outer + Margin;

    private static bool InCone(Vector3 facing, Vector3 p)
    {
        var length = p.Length();
        if (length < Margin) return true;
        var angle = MathF.Acos(Math.Clamp(Vector3.Dot(p / length, facing), -1f, 1f));
        return angle < MathF.PI / 6f + MathF.Asin(MathF.Min(1f, Margin / length));
    }

    private static Vector3 OnBearing(float degrees, float radius)
    {
        var r = degrees * MathF.PI / 180f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
