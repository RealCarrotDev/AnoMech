using System;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Core.EnemyActions.Targets;
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s;

public static class M10sActions
{
    public static readonly EnemyAction HotImpact = new(ActionId.HotImpact)
    {
        Effects = [Damage(TankBuster, split: Exactly(2))],
        DeathExplanation = "Hot Impact is shared by the two tanks, and only them",
    };

    public static readonly EnemyAction HotImpact2 = HotImpact with
    {
        ActionId = ActionId.HotImpact2,
        DeathExplanation = "in the snaking phase Hot Impact lands on the fire team's tank: the water team's tank comes to share it, everyone else stays clear",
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

    // UNVERIFIED: the fire's size and how much it hurts.
    public static readonly EnemyAction PyrotationFire = new(ActionId.Pyrotation)
    {
        Cast = new() { CastSecondsOverride = 1.5f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "each Pyrotation hit leaves fire where it landed: step out together before the next",
    };

    public static readonly EnemyAction CutbackBlaze = new(ActionId.CutbackBlaze)
    {
        Area = new() { Size = 11f * MathF.PI / 12f },
        Effects = [Damage()],
        DeathExplanation = "Cutback Blaze sets all but a 30° cone behind Red Hot alight, the cone pointing away from the furthest player",
    };

    public static readonly EnemyAction SickSwell = new(ActionId.SickSwell)
    {
        Effects = [Damage()],
        DeathExplanation = "Sick Swell washes 10 away from Deep Blue's wall: don't start within 10 of the far wall",
    };

    public static readonly EnemyAction SickestTakeOff = new(ActionId.SickestTakeOff)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Sickest Take-off crosses the arena down Deep Blue's own lane: take one of the two lanes beside it",
    };

    public static readonly EnemyAction AwesomeSplash = new(ActionId.AwesomeSplash)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Eight orbs: Awesome Splash hits everyone, spread in a line down your lane",
    };

    public static readonly EnemyAction AwesomeSlab = new(ActionId.AwesomeSlab)
    {
        Effects = [Damage(split: Exactly(4))],
        DeathExplanation = "Two orbs: Awesome Slab on each healer, stack with your light party",
    };

    public static readonly EnemyAction AlleyOopDoubleDipFirst = new(ActionId.AlleyOopDoubleDipFirst)
    {
        Area = new() { Size = MathF.PI / 12f },
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Alley-oop fires a cone at everyone: stand on your clock spot, 45° from the next",
    };

    public static readonly EnemyAction AlleyOopDoubleDipRepeat = new(ActionId.AlleyOopDoubleDipRepeat)
    {
        Area = new() { Size = MathF.PI / 12f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Double-dip fires again where everyone stood: step between the first cones",
    };

    public static readonly EnemyAction ReverseAlleyOopFirst = AlleyOopDoubleDipFirst with { ActionId = ActionId.ReverseAlleyOopFirst };

    public static readonly EnemyAction ReverseAlleyOopRepeat = new(ActionId.ReverseAlleyOopRepeat)
    {
        Area = new() { Size = MathF.PI / 24f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Reverse Alley-oop fires again between where everyone stood: stay put",
    };

    public static readonly EnemyAction DeepImpact = new(ActionId.DeepImpact)
    {
        Effects = [Damage(TankBuster)],
        DeathExplanation = "Deep Impact hits whoever is furthest from Deep Blue: the main tank at max melee, everyone else behind him",
    };

    public static readonly EnemyAction HotAerial1 = HotAerial(ActionId.HotAerial1);
    public static readonly EnemyAction HotAerial2 = HotAerial(ActionId.HotAerial2);
    public static readonly EnemyAction HotAerial3 = HotAerial(ActionId.HotAerial3);
    public static readonly EnemyAction HotAerial4 = HotAerial(ActionId.HotAerial4);

    private static EnemyAction HotAerial(uint id) => new(id)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Hot Aerial jumps four times, each onto the fire player furthest from where it last landed: one at a time, alone",
    };

    public static readonly EnemyAction DeepVarial = new(ActionId.DeepVarial)
    {
        Area = new() { Size = MathF.PI / 3f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Deep Varial cleaves 120° in from the wall Deep Blue lands on: hug that wall, out to its sides",
    };

    public static readonly EnemyAction AwesomeSplash2 = new(ActionId.AwesomeSplash2)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Four orbs on the wave: Awesome Splash hits everyone, spread 5 apart",
    };

    public static readonly EnemyAction AwesomeSlab2 = new(ActionId.AwesomeSlab2)
    {
        Effects = [Damage(split: Stack(6))],
        DeathExplanation = "One orb on the wave: Awesome Slab is one stack on a healer, everyone in",
    };

    public static readonly EnemyAction FlameFloaterDash = new(ActionId.FlameFloater1)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction DeepAerialTower = new(ActionId.DeepAerialTower)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "Deep Aerial's tower takes exactly two, who are trapped in the Watery Grave: the healers soak it, everyone else stays out",
    };

    public static readonly EnemyAction XtremeWaveRed = new(ActionId.XtremeWaveRed)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction XtremeWaveBlue = new(ActionId.XtremeWaveBlue)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction FlameFloaterSplit = new(ActionId.FlameFloaterSplit)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction FreakyPyrotation = new(ActionId.FreakyPyrotation)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "Freaky Pyrotation stacks on four of one role: each pairs up with their role partner, apart from the other pairs",
    };

    public static readonly EnemyAction SteamBurst = new(ActionId.SteamBurst)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction Bailout = new(ActionId.BailoutRed)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction InsaneAirCone = new(ActionId.BlastingSnap)
    {
        Area = new() { Size = MathF.PI / 8f, AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction InsaneAirCircle = new(ActionId.VerticalBlast)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };
}
