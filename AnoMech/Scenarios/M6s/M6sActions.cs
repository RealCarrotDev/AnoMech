using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Core.EnemyActions.Targets;
using static AnoMech.Scenarios.M6s.M6sConstants;

namespace AnoMech.Scenarios.M6s;

public static class M6sActions
{
    public static readonly EnemyAction SprayPain = new(ActionId.SprayPain)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a cactus's Spray Pain: watch which five light up next",
    };

    public static readonly EnemyAction MousseMural = new(ActionId.MousseMural) { Effects = [Damage()] };

    // -- Color Riot --

    // UNVERIFIED: how long the tints last; a tint the next Color Riot hits again kills.
    private const float TintSeconds = 70f;

    public static readonly EnemyAction CoolBomb = new(ActionId.CoolBomb)
    {
        Effects = [On(OnlyCastTarget, Damage(VulnerableTo(StatusId.CoolTint), TankBuster)), On(ExceptCastTarget, Damage(Lethal)),
            On(OnlyCastTarget, ApplyStatus(StatusId.CoolTint, TintSeconds))],
        DeathExplanation = "Color Riot: the raised gun hits the nearest, the lowered one the farthest; a tank never takes the same colour twice",
    };

    public static readonly EnemyAction WarmBomb = new(ActionId.WarmBomb)
    {
        Effects = [On(OnlyCastTarget, Damage(VulnerableTo(StatusId.WarmTint), TankBuster)), On(ExceptCastTarget, Damage(Lethal)),
            On(OnlyCastTarget, ApplyStatus(StatusId.WarmTint, TintSeconds))],
        DeathExplanation = "Color Riot: the raised gun hits the nearest, the lowered one the farthest; a tank never takes the same colour twice",
    };

    // -- Sticky Mousse --

    public static readonly EnemyAction StickyMousse = new(ActionId.StickyMousse)
    {
        Effects = [Damage(split: Exactly(1)), ApplyStatus(StatusId.MousseMine, 6f)],
        DeathExplanation = "Sticky Mousse marks two players where they stand: spread out first",
    };

    public static readonly EnemyAction Burst = new(ActionId.Burst)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(4)), ApplyStatus(StatusId.MagicVulnerabilityUp, 1f)],
        DeathExplanation = "Sticky Mousse bursts on each rooted player: four to a stack, and never both",
    };
}
