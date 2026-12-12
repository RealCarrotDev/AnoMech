using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M3s.BarbarousBarrage;
using Scenario = AnoMech.Scenarios.M3s.BarbarousBarrageTwo.M3sBarbarousBarrageTwoScenario;

namespace AnoMech.Scenarios.M3s.BarbarousBarrageTwo;

public sealed class M3sBarbarousBarrageTwoAi : IScenarioAi<Rolls<M3sBarbarousBarrageTwoRolls>>
{
    public string Name => "Barrage as before; the middle tower throws everyone into the corner away from the first fist, then cross if the charge back covers it";

    private const float MiddleSpot = 2f;
    private const float MiddleKnock = 15f;
    private const float Margin = 2f;

    public void Run(Rolls<M3sBarbarousBarrageTwoRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var ns = rolls.NorthSouth;
        var at = Scenario.BarrageAt;
        var corners = Enumerable.Range(0, 4).Select(i => (2 * i + 1) * MathF.PI / 4f)
            .Select(b => new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b))).ToArray();
        var wall = Vector3.Normalize(Scenario.Wall(rolls));
        var first = Scenario.First(rolls);
        var second = Scenario.Second(rolls);
        var landing = corners.Where(d => Clear(first, M3sLariatCombo.FirstLength, d * (MiddleSpot + MiddleKnock)))
            .OrderByDescending(d => Vector3.Dot(d, wall)).First();
        var afterCharge = corners.Where(d => Clear(second, M3sLariatCombo.SecondLength, d * (MiddleSpot + MiddleKnock)))
            .OrderByDescending(d => Vector3.Dot(d, landing)).First();

        ai.Move(at + 6f, () => ByRole(role => M3sBarrageAi.FourTowerSpot(ns, role)), jitter: 0f);
        ai.Move(at + M3sBarrage.FourAfterCast + 1.3f, () => ByRole(role => M3sBarrageAi.CornerSpot(ns, role)), jitter: 0f);
        ai.Move(at + M3sBarrage.TwoAfterCast + 1.2f, () => ByRole(_ => landing * MiddleSpot), jitter: 0f);
        ai.Move(at + M3sBarrage.EightAfterCast + 1.2f, () => ByRole(_ => landing * (MiddleSpot + MiddleKnock)), jitter: 0f);
        ai.Move(Scenario.FirstLands + 0.2f, () => ByRole(_ => afterCharge * (MiddleSpot + MiddleKnock)), jitter: 0.2f, sprint: true);
    }

    private static bool Clear(AnoMech.Core.Game.Placement box, float length, Vector3 p) =>
        new[] { p, p + new Vector3(Margin, 0f, 0f), p - new Vector3(Margin, 0f, 0f), p + new Vector3(0f, 0f, Margin), p - new Vector3(0f, 0f, Margin) }
            .All(q => !M3sLariatCombo.Hits(box, length, q));

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
