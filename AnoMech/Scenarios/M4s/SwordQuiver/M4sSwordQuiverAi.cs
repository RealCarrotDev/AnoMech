using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.SwordQuiver.M4sSwordQuiverScenario;

namespace AnoMech.Scenarios.M4s.SwordQuiver;

public sealed class M4sSwordQuiverAi : IScenarioAi<Rolls<M4sSwordQuiverRolls>>
{
    public string Name => "Pairs in the four gaps: tanks and melee the northern two, healers and ranged the southern two";

    private const float Margin = 1.5f;
    private const float Step = 0.5f;
    private const float HalfWidth = 19f;
    private const float HalfDepth = 14f;
    private const float MoveAfter = 7f;

    private static readonly PartyRole[][] Pairs =
    [
        [PartyRole.MainTank, PartyRole.MeleeDpsA], [PartyRole.OffTank, PartyRole.MeleeDpsB],
        [PartyRole.RegenHealer, PartyRole.PhysRangedDps], [PartyRole.ShieldHealer, PartyRole.CasterDps],
    ];

    public void Run(Rolls<M4sSwordQuiverRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        for (var q = 0; q < Scenario.Quivers; q++)
        {
            var gaps = Gaps(rolls, q);
            ai.Move(Scenario.QuiverAt(q) + MoveAfter, () => ByRole(role => gaps[Array.FindIndex(Pairs, p => p.Contains(role))]), jitter: 0.1f, sprint: true);
        }
    }

    private static Vector3[] Gaps(Rolls<M4sSwordQuiverRolls> rolls, int quiver)
    {
        var columns = (int)(2 * HalfWidth / Step) + 1;
        var rows = (int)(2 * HalfDepth / Step) + 1;
        Vector3 At(int c, int r) => new(-HalfWidth + c * Step, 0f, -HalfDepth + r * Step);
        var clearance = new float[columns, rows];
        for (var c = 0; c < columns; c++)
            for (var r = 0; r < rows; r++)
                clearance[c, r] = Scenario.DistanceToLines(rolls, quiver, At(c, r));

        var component = new int[columns, rows];
        var best = new List<(int Size, Vector3 Spot, float Clearance)>();
        for (var c = 0; c < columns; c++)
            for (var r = 0; r < rows; r++)
            {
                if (component[c, r] != 0 || clearance[c, r] < Scenario.LineHalfWidth + Margin) continue;
                var id = best.Count + 1;
                var queue = new Queue<(int, int)>();
                queue.Enqueue((c, r));
                component[c, r] = id;
                var size = 0;
                var spot = At(c, r);
                var spotClearance = clearance[c, r];
                while (queue.Count > 0)
                {
                    var (x, z) = queue.Dequeue();
                    size++;
                    if (clearance[x, z] > spotClearance) (spot, spotClearance) = (At(x, z), clearance[x, z]);
                    foreach (var (nx, nz) in new[] { (x + 1, z), (x - 1, z), (x, z + 1), (x, z - 1) })
                    {
                        if (nx < 0 || nz < 0 || nx >= columns || nz >= rows || component[nx, nz] != 0) continue;
                        if (clearance[nx, nz] < Scenario.LineHalfWidth + Margin) continue;
                        component[nx, nz] = id;
                        queue.Enqueue((nx, nz));
                    }
                }
                best.Add((size, spot, spotClearance));
            }

        var four = best.OrderByDescending(b => b.Size).Take(4).Select(b => b.Spot).ToList();
        if (four.Count < 4) throw new InvalidOperationException("fewer than four Sword Quiver gaps");
        var north = four.OrderBy(p => p.Z).Take(2).OrderBy(p => p.X).ToList();
        var south = four.OrderBy(p => p.Z).Skip(2).OrderBy(p => p.X).ToList();
        return [north[0], north[1], south[0], south[1]];
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
