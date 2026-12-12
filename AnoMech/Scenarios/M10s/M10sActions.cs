using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s;

public static class M10sActions
{
    public static readonly EnemyAction HotImpact = new(ActionId.HotImpact)
    {
        Effects = [Damage(TankBuster, split: Exactly(2))],
        DeathExplanation = "Hot Impact is shared by the two tanks, and only them",
    };

    public static readonly EnemyAction AlleyOopInferno = new(ActionId.AlleyOopInferno)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 2f)],
        DeathExplanation = "Alley-oop Inferno drops on everyone: spread out",
    };

    // UNVERIFIED: how many it takes; all eight took it in the log.
    public static readonly EnemyAction Pyrotation = new(ActionId.Pyrotation)
    {
        Effects = [Damage(split: Stack(6))],
        DeathExplanation = "Pyrotation is a party stack, three times over",
    };
}
