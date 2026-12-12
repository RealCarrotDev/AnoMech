using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M1s.M1sConstants;
using Scenario = AnoMech.Scenarios.M1s.PredaceousPounce.M1sPredaceousPounceScenario;

namespace AnoMech.Scenarios.M1s.PredaceousPounce;

public sealed class M1sPredaceousPounceAi : IScenarioAi<Rolls<M1sPredaceousPounceRolls>>
{
    public string Name => "Wait out the leaps on the east side, cross west after the first paw";

    private const float LandingRadius = 11f;
    private const float PathHalfWidth = 3f;
    private const float Reach = 18f;
    private const float SafetyMargin = 1.5f;
    private const float CrossedOver = 3f;

    public void Run(Rolls<M1sPredaceousPounceRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var spot = NearestTheMiddleClearOfEveryLeap(rolls.Path);
        ai.Move(Scenario.PounceCastAt + 0.5f, () => Everyone(spot));
        ai.Move(Scenario.PounceCastAt + Scenario.PawCastAfterPounce + Scenario.FirstCleaveAfterPaw + 0.15f, () => Everyone(new Vector2(-CrossedOver, spot.Y)));
    }

    private static Vector2 NearestTheMiddleClearOfEveryLeap(PouncePath path)
    {
        var lines = path.Spots.Select((to, i) => (From: i == 0 ? PounceStart : path.Spots[i - 1], To: to)).ToList();
        float Clearance(Vector2 p) => Math.Min(
            path.Spots.Min(s => Vector2.Distance(p, s) - LandingRadius),
            lines.Min(l => DistanceToSegment(p, l.From, l.To) - PathHalfWidth));
        return EastHalf().Where(p => Clearance(p) >= SafetyMargin).OrderBy(p => p.X).ThenByDescending(Clearance).First();
    }

    private static IEnumerable<Vector2> EastHalf()
    {
        for (var x = 2f; x <= Reach; x += 0.5f)
        for (var z = -Reach; z <= Reach; z += 0.5f)
            yield return new Vector2(x, z);
    }

    private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        var t = Math.Clamp(Vector2.Dot(p - a, ab) / ab.LengthSquared(), 0f, 1f);
        return Vector2.Distance(p, a + ab * t);
    }

    private static IAiMove Everyone(Vector2 spot) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)spot).ToArray()).NaturalOrder();
}
