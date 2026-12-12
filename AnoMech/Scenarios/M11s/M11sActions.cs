using System;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s;

public static class M11sActions
{
    public static readonly EnemyAction AxeAssault = new(ActionId.AxeAssault)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the axe slams around where the Tyrant lands: get away from it",
    };

    // UNVERIFIED: the hole's radius; 4.3 was safe and 6.5 was not.
    public static readonly EnemyAction ScytheAssault = new(ActionId.ScytheAssault)
    {
        Area = new() { Size = 5f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "the scythe sweeps everything but right next to where the Tyrant lands",
    };

    public static readonly EnemyAction SwordAssault = new(ActionId.SwordAssault)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the sword strikes a cross lined up with the Tyrant's dash: stand between the arms",
    };

    // UNVERIFIED: who it follows; all eight took it in the log.
    public static readonly EnemyAction HeavyWeight = new(ActionId.HeavyWeight)
    {
        Effects = [Damage(split: Stack(6))],
        DeathExplanation = "Heavy Weight is a party stack after the axe",
    };

    // UNVERIFIED: the cone's width.
    public static readonly EnemyAction SweepingVictory = new(ActionId.SweepingVictory)
    {
        Area = new() { Size = MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 1f)],
        DeathExplanation = "Sweeping Victory cleaves toward every player after the scythe: spread around the Tyrant",
    };

    // UNVERIFIED: that it follows the healers.
    public static readonly EnemyAction SharpTaste = new(ActionId.SharpTaste)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), split: Stack(4)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 1f)],
        DeathExplanation = "Sharp Taste is a line stack on each healer after the sword: four in each, not both",
    };
}
