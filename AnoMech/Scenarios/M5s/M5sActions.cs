using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Core.EnemyActions.Targets;
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s;

public static class M5sActions
{
    // Every snap sweeps one half of the floor; Drop the Needle sweeps the other half.
    private static EnemyAction Snap(uint actionId) => new(actionId)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Twist & Drop the Needle: dodge the snaps, then cross over for the last sweep",
    };

    public static readonly EnemyAction[] TwoSnap = [Snap(ActionId.TwoSnapFirst), Snap(ActionId.TwoSnapNeedle)];

    public static readonly EnemyAction[] ThreeSnap =
        [Snap(ActionId.ThreeSnapFirst), Snap(ActionId.ThreeSnapSecond), Snap(ActionId.ThreeSnapNeedle)];

    public static readonly EnemyAction[] FourSnap =
        [Snap(ActionId.FourSnapFirst), Snap(ActionId.FourSnapSecond), Snap(ActionId.FourSnapThird), Snap(ActionId.FourSnapNeedle)];

    public static readonly EnemyAction PlayASideTanks = PlayASide(2);
    public static readonly EnemyAction PlayASideHealers = PlayASide(2);
    public static readonly EnemyAction PlayASideDps = PlayASide(4);

    private static EnemyAction PlayASide(int stack) => new(ActionId.PlayASide)
    {
        Effects = [Damage(split: Exactly(stack))],
        DeathExplanation = "Play A-side is a cone stack per role: tanks, healers and DPS apart",
    };

    public static readonly EnemyAction PlayBSide = new(ActionId.PlayBSide)
    {
        Effects = [Damage(split: Exactly(4))],
        DeathExplanation = "Play B-side is a line stack per light party",
    };

    public static readonly EnemyAction CelebrateGoodTimes = new(ActionId.CelebrateGoodTimes) { Effects = [Damage()] };

    // -- Disco Infernal --

    public static readonly EnemyAction DiscoInfernal = new(ActionId.DiscoInfernal) { Effects = [Damage()] };

    public static readonly EnemyAction FunkyFloorFlash = new(ActionId.FunkyFloorActivate)
    {
        Area = new() { AdjustTargets = Targets.Nobody },
    };

    public static readonly EnemyAction InsideOutCircle = new(ActionId.InsideOutCircle)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Inside Out: get out of the middle first, then in",
    };

    public static readonly EnemyAction InsideOutDonut = new(ActionId.InsideOutDonut)
    {
        Area = new() { Size = 5f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Inside Out: get out of the middle first, then in",
    };

    public static readonly EnemyAction OutsideInDonut = new(ActionId.OutsideInDonut)
    {
        Area = new() { Size = 5f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Outside In: hug the middle first, then get out",
    };

    public static readonly EnemyAction OutsideInCircle = new(ActionId.OutsideInCircle)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Outside In: hug the middle first, then get out",
    };

    // -- Deep Cut --

    public static readonly EnemyAction DeepCut = new(ActionId.DeepCut)
    {
        Effects = [On(OnlyCastTarget, Damage(TankBuster)), On(ExceptCastTarget, Damage(Lethal)), On(OnlyCastTarget, ApplyStatus(StatusId.Bleeding, 12f))],
        DeathExplanation = "Deep Cut cleaves at the top two in enmity: tanks angle the cones apart, everyone else stays out",
    };

    // -- Arcady Night Fever / Encore --

    private const float GetDownHalfAngle = 22.5f * System.MathF.PI / 180f;

    public static readonly EnemyAction GetDownFirst = new(ActionId.GetDownFirst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Get Down!: out of the middle first, then in and out by turns",
    };

    public static readonly EnemyAction GetDownCircle = new(ActionId.GetDownCircle)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Get Down!: out of the middle first, then in and out by turns",
    };

    public static readonly EnemyAction GetDownDonut = new(ActionId.GetDownDonut)
    {
        Area = new() { Size = 5f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Get Down!: out of the middle first, then in and out by turns",
    };

    public static readonly EnemyAction GetDownProtean = new(ActionId.GetDownProtean)
    {
        Area = new() { Size = GetDownHalfAngle },
        Effects = [On(OnlyCastTarget, Damage()), On(ExceptCastTarget, Damage(Lethal))],
        DeathExplanation = "Get Down!'s cone takes one player at a time: keep your own bearing, away from the others",
    };

    public static readonly EnemyAction GetDownRepeat = new(ActionId.GetDownRepeat)
    {
        Area = new() { Size = GetDownHalfAngle },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Get Down!'s cone strikes again where it hit: whoever it took steps aside",
    };

    public static readonly EnemyAction LetsDance = new(ActionId.LetsDanceAoe)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Let's Dance!: each frog in turn points at the half Dancing Green sweeps",
    };

    public static readonly EnemyAction LetsDanceRemix = new(ActionId.LetsDanceRemixAoe)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Let's Dance! Remix: each frog in turn points at the half Dancing Green sweeps, any of the four",
    };

    public static readonly EnemyAction MinorFreakOut = new(ActionId.MinorFreakOut)
    {
        Area = new() { AdjustTargets = Nobody },
    };

    // -- Ride the Waves / Quarter and Eighth Beats --

    public static readonly EnemyAction RideTheWavesFlash = new(ActionId.RideTheWaves)
    {
        Area = new() { AdjustTargets = Nobody },
    };

    public static readonly EnemyAction QuarterBeats = new(ActionId.QuarterBeats)
    {
        Effects = [Damage(split: Exactly(2)), ApplyStatus(StatusId.MagicVulnerabilityUp, 2f)],
        DeathExplanation = "Quarter Beats: four of one role are stacked on, each by exactly one partner",
    };

    public static readonly EnemyAction EighthBeats = new(ActionId.EighthBeats)
    {
        Effects = [Damage(split: Exactly(1)), ApplyStatus(StatusId.MagicVulnerabilityUp, 2f)],
        DeathExplanation = "Eighth Beats: everyone is marked, spread out",
    };

    // -- Frogtourage: Moonburn --

    public static readonly EnemyAction MoonburnA = new(ActionId.MoonburnA)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Moonburn: each frog burns the three columns or rows it danced down; frogs that parted leave the middle open",
    };

    public static readonly EnemyAction MoonburnB = MoonburnA with { ActionId = ActionId.MoonburnB };

    // -- Disco Infernal 2: Back-Up Dance --

    // UNVERIFIED: a cone that takes anyone besides its bait as lethal, and the Fan lasting long enough
    // that no one baits twice.
    public static readonly EnemyAction BackUpDance = new(ActionId.BackUpDance)
    {
        Area = new() { Size = GetDownHalfAngle },
        Effects = [On(OnlyCastTarget, Damage(VulnerableTo(StatusId.FrogtourageFan))), On(OnlyCastTarget, ApplyStatus(StatusId.FrogtourageFan, 20f)), On(ExceptCastTarget, Damage(Lethal))],
        DeathExplanation = "Back-Up Dance: each frog cones whoever is nearest; its bait stands right outside it, everyone else well away",
    };

    // -- Frogtourage 2: Do the Hustle --

    public static readonly EnemyAction DoTheHustleFrog = new(ActionId.DoTheHustleFrogA)
    {
        Area = new() { Size = System.MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Do the Hustle: two frogs each sweep the half before them, leaving the cardinal behind both safe",
    };

    public static readonly EnemyAction DoTheHustleBoss = new(ActionId.DoTheHustleBossA)
    {
        Area = new() { Size = System.MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Do the Hustle: Dancing Green sweeps the half he faces",
    };
}
