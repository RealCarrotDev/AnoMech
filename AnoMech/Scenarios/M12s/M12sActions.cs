using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Scenarios.M12s.M12sConstants;

namespace AnoMech.Scenarios.M12s;

public static class M12sActions
{
    public static readonly EnemyAction MortalSlayerGreen = new(ActionId.MortalSlayerGreen)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 15f)],
        DeathExplanation = "a green Mortal Slayer orb takes one fresh non-tank: never soak two, never share",
    };

    public static readonly EnemyAction MortalSlayerPurple = new(ActionId.MortalSlayerPurple)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), TankBuster), ApplyStatus(StatusId.MagicVulnerabilityUp, 15f)],
        DeathExplanation = "a purple Mortal Slayer orb is a tank buster: main tank takes the first, off tank the second",
    };

    public static readonly EnemyAction PhagocyteSpotlight = new(ActionId.PhagocyteSpotlight)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Phagocyte Spotlight drops where you stand, four times: keep moving forward",
    };
}
