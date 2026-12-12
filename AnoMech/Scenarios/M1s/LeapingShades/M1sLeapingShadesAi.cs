using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M1s.LeapingShades.M1sLeapingShadesScenario;

namespace AnoMech.Scenarios.M1s.LeapingShades;

public sealed class M1sLeapingShadesAi : IScenarioAi<Rolls<M1sLeapingShadesRolls>>
{
    public string Name => "Light parties north and south for Tear, unmarked role baits the cones first";

    private const float CleaveDodge = 4f;
    private const float TearDodge = 3f;
    private const float TearLightPartyOffset = 5f;
    private const float BaitRadius = 2.5f;
    private const float WaitRadius = 7f;
    private const float DodgeRadius = 5f;
    private const float SpreadRadius = 8f;
    private const float TuckedInRadius = 2f;

    private static readonly PartyRole[] FirstLightParty =
        [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    private Rolls<M1sLeapingShadesRolls> rolls = null!;

    public void Run(Rolls<M1sLeapingShadesRolls> rollsParam, SimWorld world)
    {
        rolls = rollsParam;
        var ai = new AiManager(world);
        var paw = rolls.Paw;

        var bossPaw = new Placement(Scenario.BossPawLeapSpot(paw.LeapsLeft), MathF.PI);
        ai.Move(Scenario.BossPawCastAt + 0.2f, () => Everyone(CleaveSafeSpot(bossPaw, paw.CleavesLeftFirst, CleaveDodge)));
        ai.Move(Scenario.BossPawFirstLands + 0.15f, () => Everyone(CleaveSafeSpot(bossPaw, !paw.CleavesLeftFirst, CleaveDodge)));

        var bossCrossing = Scenario.BossCrossingSpot(paw.LeapsLeft, rolls.CrossingLeapsLeft);
        ai.Move(Scenario.BossCrossingCastAt + 0.2f, () => ByRole(role => role.IsDps() ? Around(bossCrossing, role, 0f, WaitRadius) : Around(bossCrossing, role, 45f, BaitRadius)));
        ai.Move(Scenario.BossCrossingConesAt + 0.2f, () => ByRole(role => role.IsDps() ? Around(bossCrossing, role, 45f, BaitRadius) : Around(bossCrossing, role, 0f, WaitRadius)));
        ai.Move(Scenario.BossCrossingConesAt + Scenario.ConesEvery + 0.2f, () => ByRole(role => Around(bossCrossing, role, 0f, DodgeRadius)));
        ai.Move(47f, () => Everyone(Vector3.Zero));

        ScheduleTear(ai, Scenario.PawShadeWakesAt(rolls.PawShadeFirst));
        ScheduleNailchipper(ai, Scenario.CrossingShadeWakesAt(rolls.PawShadeFirst));
    }

    private void ScheduleTear(AiManager ai, float wakes)
    {
        var paw = rolls.Paw;
        var shade = Scenario.ShadePlacement(rolls.PawShadeNorth);
        var landing = new Placement(Scenario.Leap(shade, paw.LeapsLeft), shade.Rotation);
        ai.Move(wakes + 1f, () => ByRole(role => TearSpot(CleaveSafeSpot(landing, paw.CleavesLeftFirst, TearDodge), role)));
        ai.Move(wakes + Scenario.PawShadeFirstLandsAfter + 0.15f, () => ByRole(role => TearSpot(CleaveSafeSpot(landing, !paw.CleavesLeftFirst, TearDodge), role)));
    }

    private void ScheduleNailchipper(AiManager ai, float wakes)
    {
        var shade = Scenario.ShadePlacement(!rolls.PawShadeNorth);
        var landing = Scenario.Leap(shade, rolls.CrossingLeapsLeft);
        var markedFirst = rolls.NailchipperFirst;
        ai.Move(wakes + 1f, () => ByRole(role => markedFirst.Contains(role) ? Around(landing, role, 0f, SpreadRadius) : Around(landing, role, 45f, BaitRadius)));
        ai.Move(wakes + Scenario.CrossingShadeConesAfter + 0.25f, () => ByRole(role => markedFirst.Contains(role) ? Around(landing, role, 45f, BaitRadius) : Around(landing, role, 0f, SpreadRadius)));
        ai.Move(wakes + Scenario.CrossingShadeConesAfter + Scenario.ConesEvery + 0.2f, () => ByRole(role => markedFirst.Contains(role) ? Around(landing, role, 0f, TuckedInRadius) : null));
    }

    private static Vector3 CleaveSafeSpot(Placement caster, bool cleavedSideIsLeft, float offset)
        => caster.Position + Scenario.LeftOf(caster.Rotation) * (cleavedSideIsLeft ? -offset : offset);

    private static Vector3 TearSpot(Vector3 safe, PartyRole role)
        => safe + new Vector3(0f, 0f, FirstLightParty.Contains(role) ? -TearLightPartyOffset : TearLightPartyOffset);

    private static Vector3 Around(Vector3 centre, PartyRole role, float offsetDegrees, float radius)
    {
        var theta = (offsetDegrees + (int)role % 4 * 90f) * MathF.PI / 180f;
        return centre + new Vector3(MathF.Sin(theta), 0f, -MathF.Cos(theta)) * radius;
    }

    private static IAiMove Everyone(Vector3 spot) => ByRole(_ => spot);

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
