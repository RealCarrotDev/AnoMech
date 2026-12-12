using System;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s;

public static class M2sActions
{
    public static readonly EnemyAction CallMeHoney = new(ActionId.CallMeHoney)
    {
        Cast = new() { AnimationLock = 1.1f },
        Effects = [Damage()],
    };

    // -- Stored venom: both leave Poison Resistance Down II, so a second circle kills --

    public static readonly EnemyAction SplashOfVenomHit = new(ActionId.SplashOfVenomHit)
    {
        Effects = [Damage(VulnerableTo(StatusId.PoisonResistanceDownII)), ApplyStatus(StatusId.PoisonResistanceDownII, 10f)],
        DeathExplanation = "Splash of Venom is a spread: stood in a second circle",
    };

    public static readonly EnemyAction DropOfVenomHit = new(ActionId.DropOfVenomHit)
    {
        Effects = [Damage(VulnerableTo(StatusId.PoisonResistanceDownII), split: Stack(2)), ApplyStatus(StatusId.PoisonResistanceDownII, 10f)],
        DeathExplanation = "Drop of Venom is taken with your partner, away from the other pairs",
    };

    // The line runs through the boss both ways: cast from 30y behind her along her facing.
    public static readonly EnemyAction HoneyBeelineLine = new(ActionId.HoneyBeelineLine)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Honey Beeline is a wide line through the boss; the flanks are safe",
    };

    // UNVERIFIED: the hole's radius.
    public static readonly EnemyAction TemptingTwistDonut = new(ActionId.TemptingTwistDonut)
    {
        Area = new() { Size = 6f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Tempting Twist is a donut; stand close to the boss",
    };

    // -- Centerstage / Outerstage Combo --

    private static EnemyAction Laceration(uint actionId, string explanation, float? size = null) => new(actionId)
    {
        Area = new() { Size = size },
        Effects = [Damage(Lethal)],
        DeathExplanation = explanation,
    };

    public static readonly EnemyAction LacerationCircle = Laceration(ActionId.LacerationCircle, "the combo's point-blank circle");
    public static readonly EnemyAction LacerationPlus = Laceration(ActionId.LacerationPlus, "the combo's plus; the intercardinals away from the boss are safe");
    public static readonly EnemyAction LacerationCone = Laceration(ActionId.LacerationCone, "the combo's cones", MathF.PI / 8f);
    public static readonly EnemyAction LacerationDonut = Laceration(ActionId.LacerationDonut, "the combo's donut; hug the boss", 7f);

    // -- Tank busters --

    public static readonly EnemyAction StingingSlashCone = new(ActionId.StingingSlashCone)
    {
        Area = new() { Size = MathF.PI / 4f },
        Effects = [Damage(TankBuster)],
        DeathExplanation = "Stinging Slash cleaves the two tanks; stay out of their cones",
    };

    public static readonly EnemyAction KillerStingStack = new(ActionId.KillerStingStack)
    {
        Effects = [Damage(TankBuster, split: Exactly(2))],
        DeathExplanation = "Killer Sting is shared by the two tanks alone",
    };

    // -- Honey B. Live beats: what hits there adds to the Heart Gauge --

    public static readonly EnemyAction BeatRaidwide = new(ActionId.HoneyBLiveFirstBeatHit) { Effects = [Damage()] };
    public static readonly EnemyAction SecondBeatRaidwide = BeatRaidwide with { ActionId = ActionId.HoneyBLiveSecondBeatHit };

    public static readonly EnemyAction Fracture = new(ActionId.Fracture)
    {
        Effects = [Damage(), M2sHearts.Gain(1)],
    };

    public static readonly EnemyAction FractureBigBurst = new(ActionId.FractureBigBurst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a Fracture tower went unsoaked",
    };

    public static readonly EnemyAction LoveseekerCircle = new(ActionId.LoveseekerCircle)
    {
        Effects = [Damage(), M2sHearts.Gain(1)],
    };

    public static readonly EnemyAction Heartsick = new(ActionId.Heartsick)
    {
        Effects = [Damage(), M2sHearts.Share(4)],
    };

    public static readonly EnemyAction Heartsore = new(ActionId.Heartsore)
    {
        Effects = [Damage(), M2sHearts.Gain(1)],
    };

    public static readonly EnemyAction HeartStruck = new(ActionId.HeartStruck)
    {
        Effects = [Damage(), M2sHearts.Gain(1)],
    };

    public static readonly EnemyAction SpreadLoveHit = new(ActionId.SpreadLoveHit)
    {
        Effects = [Damage(), M2sHearts.Gain(1)],
    };

    public static readonly EnemyAction DropOfLoveHit = new(ActionId.DropOfLoveHit)
    {
        Effects = [Damage(split: Exactly(2)), M2sHearts.Gain(1)],
        DeathExplanation = "Drop of Love is taken with your partner, away from the other pairs",
    };

    public static readonly EnemyAction BeatHoneyBeelineLine = HoneyBeelineLine with { ActionId = ActionId.BeatHoneyBeelineLine };
    public static readonly EnemyAction BeatTemptingTwistDonut = TemptingTwistDonut with { ActionId = ActionId.BeatTemptingTwistDonut };

    public static readonly EnemyAction PoisonNPopBurst = new(ActionId.PoisonNPopBurst)
    {
        Effects = [Damage(), M2sHearts.Gain(1)],
    };
}
