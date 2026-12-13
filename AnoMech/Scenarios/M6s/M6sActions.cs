using System;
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

    // -- Desert --

    public static readonly EnemyAction Brulee = new(ActionId.Brulee)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Heating Up explodes 15 around its player: take it to a wall away from the party",
    };

    // UNVERIFIED: how many Burning Up needs; the guide has the whole party take it.
    public static readonly EnemyAction CrowdBrulee = new(ActionId.CrowdBrulee)
    {
        Effects = [Damage(split: Stack(6))],
        DeathExplanation = "Burning Up is a party stack: everyone but the two Heating Up players shares it",
    };

    public static readonly EnemyAction SprayPain2 = new(ActionId.SprayPain2)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a cactus by the corner: stand on the side of the corner it leaves",
    };

    public static readonly EnemyAction PuddingGraf = new(ActionId.PuddingGraf)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Pudding Graf drops a bomb on everyone: spread six apart",
    };

    // -- River --

    public static readonly EnemyAction TasteOfFire = new(ActionId.TasteOfFire)
    {
        Effects = [Damage(split: Stack(4))],
        DeathExplanation = "Taste of Fire: a four-player stack on each healer, taken in the water",
    };

    public static readonly EnemyAction TasteOfThunder = new(ActionId.TasteOfThunder)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Taste of Thunder: everyone spreads six apart, out of the water",
    };

    // -- Wingmark and Double Style --

    public static readonly EnemyAction DarkMist = new(ActionId.DarkMist)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the succubus's Dark Mist covers everything near it: get launched away from it",
    };

    public static readonly EnemyAction BadBreath = new(ActionId.BadBreath)
    {
        Area = new() { Size = 50f * MathF.PI / 180f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "the morbol's Bad Breath sweeps the far side: the corners beside it are safe",
    };

    public static readonly EnemyAction PaintBombBurst = new(ActionId.PaintBombBurst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a paint bomb bursts where it sits",
    };

    public static readonly EnemyAction HeavenBombBurst = new(ActionId.HeavenBombBurst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a winged bomb flies forward before it bursts: where it sits is safe, where it faces is not",
    };

    public static readonly EnemyAction ColorClashParty = new(ActionId.ColorClash)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(4)), ApplyStatus(StatusId.MagicVulnerabilityUp, 1f)],
        DeathExplanation = "Color Clash, two shots: a four-player stack on each healer, never both",
    };

    public static readonly EnemyAction ColorClashPairs = new(ActionId.ColorClashPair)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(2)), ApplyStatus(StatusId.MagicVulnerabilityUp, 1f)],
        DeathExplanation = "Color Clash, four shots: a pair stack on each support, never two",
    };
}
