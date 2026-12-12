using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M2s.StageCombo;
using AnoMech.Scenarios.M2s.Venom;
using Scenario = AnoMech.Scenarios.M2s.ThirdBeat.M2sThirdBeatScenario;

namespace AnoMech.Scenarios.M2s.ThirdBeat;

public sealed class M2sThirdBeatAi : IScenarioAi<Rolls<M2sThirdBeatRolls>>
{
    public string Name => "Bursting role out to the intercardinal edge, the other waits in the middle then soaks";

    private const float BurstRadius = 18f;
    private static readonly float[] BurstBearings = [315f, 45f, 135f, 225f];

    public void Run(Rolls<M2sThirdBeatRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        M2sStageComboAi.Dodge(ai, rolls.FirstCombo, Scenario.FirstComboAt);
        BurstAndSoak(ai, rolls, 0, Scenario.FirstComboAt);
        M2sStageComboAi.Dodge(ai, rolls.SecondCombo, Scenario.SecondComboAt);
        BurstAndSoak(ai, rolls, 1, Scenario.SecondComboAt);

        var resolves = Scenario.PatternAt + Scenario.PatternResolvesAfter;
        ai.Move(resolves - M2sVenomAi.MoveInBefore, () => ByRole(role => M2sVenomAi.SafeFrom(rolls.Twist, role)), jitter: 0.2f, sprint: true);
        ai.Move(resolves + M2sVenomAi.MoveOutAfter, () => ByRole(role => M2sVenomAi.ReleaseSpot(!rolls.DropOfLove, role)), jitter: 0.2f, sprint: true);
    }

    private static void BurstAndSoak(AiManager ai, Rolls<M2sThirdBeatRolls> rolls, int wave, float comboAt)
    {
        var bursting = wave == 0 ? rolls.FirstBurst : rolls.SecondBurst;
        var towers = Scenario.Towers(Scenario.TowersNorthSouth(rolls, wave));
        ai.Move(comboAt + M2sStageComboScenario.LastHitAfter + 0.2f,
            () => ByRole(role => bursting.Contains(role) ? OnBearing(BurstBearings[Slot(role)], BurstRadius) : Vector3.Zero), sprint: true);
        ai.Move(Scenario.BurstAt[wave] + 0.1f,
            () => ByRole(role => bursting.Contains(role) ? Vector3.Zero : towers[Slot(role)]), sprint: true);
    }

    private static int Slot(PartyRole role) => (int)role % 4;

    private static Vector3 OnBearing(float degrees, float radius)
    {
        var r = degrees * MathF.PI / 180f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
