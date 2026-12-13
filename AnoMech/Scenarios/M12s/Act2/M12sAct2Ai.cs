using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M12s.Act2.M12sAct2Scenario;

namespace AnoMech.Scenarios.M12s.Act2;

public sealed class M12sAct2Ai : IScenarioAi<Rolls<M12sAct2Rolls>>
{
    public string Name => "When your chain appears, Alpha waits by the exit and runs out through it, Beta stands on the far side of the coil. Each soaks the tower two places ahead: In Line 3 and 4 the first two (ground towers for Alpha, Beta towers for Beta), then 1 and 2 the last two. Everyone left leaves through the last exit";

    private const float PreRadius = 5f;
    private const float BetaRadius = 8f;
    private const float OutRadius = 14.6f;
    private const float RouteRadius = 15.8f;
    private const float RouteMaxZ = 14.6f;
    private const float Speed = 8f;


    public void Run(Rolls<M12sAct2Rolls> rolls, SimWorld world)
    {
        var plan = Enum.GetValues<PartyRole>().ToDictionary(r => r, _ => new List<(float T, Vector2 P)>());
        Vector2 Gap(int splitter) => S.GapAt(rolls, splitter);
        float T(int k) => S.TetherAt(k);
        Vector2 BetaSpot(int k) => -Gap(k + 1) * BetaRadius;
        var flip = rolls.Mirrored ? -1f : 1f;
        Vector2[] WaitSpots = [new(1.8f * flip, -1.8f), new(-1.8f * flip, 1.8f)];

        for (var k = 0; k < 4; k++)
        {
            var alpha = S.Alpha(rolls, k + 1);
            var beta = S.Beta(rolls, k + 1);
            var wait = WaitSpots[k % 2];
            var exit = Gap(k + 1) * OutRadius;

            plan[alpha].Add((0.5f, wait));
            plan[beta].Add((0.5f, WaitSpots[(k + 1) % 2]));

            if (k >= 2)
            {
                var ground = S.GroundTower(rolls, k - 2);
                plan[alpha].Add((S.GroundTowerTimes[k - 2] - 2.5f, ground * 1.2f));
                plan[alpha].Add((S.GroundTowerTimes[k - 2] + 0.2f, Gap(k + 1) * PreRadius));
            }
            else
                plan[alpha].Add((T(k) - 4f, Gap(k + 1) * PreRadius));
            plan[alpha].Add((T(k) + 0.1f, exit));
            if (k < 2)
            {
                var at = T(k) + 0.1f + (OutRadius - PreRadius) / Speed + 0.2f;
                foreach (var point in Route(exit, S.GroundTower(rolls, k + 2)))
                {
                    plan[alpha].Add((at, point));
                    at += 2.2f;
                }
            }

            if (k >= 2)
            {
                plan[beta].Add((T(k - 2) + 0.7f, BetaSpot(k - 2)));
                plan[beta].Add((T(k - 2) + 4.6f, BetaSpot(k)));
            }
            else
                plan[beta].Add((T(k) - 4f, BetaSpot(k)));
            plan[beta].Add((T(k) + 0.7f, WaitSpots[(k + 1) % 2]));
            if (k < 2)
            {
                plan[beta].Add((T(k + 2) + 0.7f, BetaSpot(k + 2)));
                plan[beta].Add((T(k + 2) + 4.6f, WaitSpots[(k + 1) % 2]));
            }
            plan[beta].Add((S.Skinsplitters[^1] + 0.2f, Gap(S.Skinsplitters.Length - 1) * OutRadius));
        }

        var ai = new AiManager(world);
        foreach (var time in plan.Values.SelectMany(l => l.Select(e => e.T)).Distinct().OrderBy(t => t))
        {
            var at = time;
            ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>()
                .Select(role => plan[role].Where(e => e.T == at).Select(e => (Vector2?)e.P).LastOrDefault()).ToArray()).NaturalOrder(), jitter: 0.05f, sprint: true);
        }
    }

    private static IEnumerable<Vector2> Route(Vector2 from, Vector2 to)
    {
        var a0 = MathF.Atan2(from.Y, from.X);
        var a1 = MathF.Atan2(to.Y, to.X);
        var delta = a1 - a0;
        while (delta > MathF.PI) delta -= 2f * MathF.PI;
        while (delta < -MathF.PI) delta += 2f * MathF.PI;
        var steps = (int)MathF.Ceiling(MathF.Abs(delta) / (MathF.PI / 6f));
        for (var i = 1; i < steps; i++)
        {
            var a = a0 + delta * i / steps;
            yield return new Vector2(RouteRadius * MathF.Cos(a), Math.Clamp(RouteRadius * MathF.Sin(a), -RouteMaxZ, RouteMaxZ));
        }
        yield return to;
    }
}
