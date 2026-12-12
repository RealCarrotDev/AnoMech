using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s;

public static class M4sActions
{
    // -- Widening / Narrowing Witch Hunt --

    public static readonly EnemyAction LightningVortex = new(ActionId.LightningVortex)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Lightning Vortex is the point-blank half of the Witch Hunt: get out",
    };

    // UNVERIFIED: the hole's radius.
    public static readonly EnemyAction Thundering = new(ActionId.Thundering)
    {
        Area = new() { Size = 10f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Thundering is the donut half of the Witch Hunt: get in",
    };

    public static readonly EnemyAction WitchHuntBait = new(ActionId.WitchHuntBait)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 2f)],
        DeathExplanation = "the two Witch Hunt baits overlapped: baiters take opposite sides",
    };

    // -- Midnight Sabbath --

    public static readonly EnemyAction WickedCannon = new(ActionId.WickedCannon)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a cannon replica's Wicked Cannon fires straight across the arena",
    };

    // UNVERIFIED: the hole's radius, about the replica's summoning circle.
    public static readonly EnemyAction ReplicaThundering = new(ActionId.ReplicaThundering)
    {
        Area = new() { Size = 6f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "a winged replica's Thundering is a donut: stand by the replica",
    };

    public static readonly EnemyAction WickedSpark = new(ActionId.WickedSpark)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 2f)],
        DeathExplanation = "Scattered Burst is a spread",
    };

    public static readonly EnemyAction WickedFlare = new(ActionId.WickedFlare)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(2)), ApplyStatus(StatusId.MagicVulnerabilityUp, 2f)],
        DeathExplanation = "Concentrated Burst is taken with your partner",
    };
}
