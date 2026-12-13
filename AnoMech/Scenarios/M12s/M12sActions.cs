using System;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Core.EnemyActions.Targets;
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

    public static readonly EnemyAction RavenousReachCone = new(ActionId.RavenousReachCone)
    {
        Area = new() { Size = MathF.PI / 3f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Ravenous Reach: the arm moves to one side, then looks across and cleaves 120°: get behind it, on the arm's side",
    };

    public static readonly EnemyAction HemorrhagicProjection = new(ActionId.HemorrhagicProjection)
    {
        Area = new() { Size = MathF.PI / 12f, AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction DramaticLysis = new(ActionId.DramaticLysis)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Bursting Grotesquerie: the spreading role spreads, 6 apart and away from the stack",
    };

    public static readonly EnemyAction FourthWallFusion = new(ActionId.FourthWallFusion)
    {
        Effects = [Damage(split: Exactly(4))],
        DeathExplanation = "Shared Grotesquerie: the other role's four stack on it, in the corner",
    };

    public static readonly EnemyAction Burst = new(ActionId.Burst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Burst: the flesh Ravenous Reach left grows into five big puddles: find the gaps, the party in the small one on the arm's side",
    };

    public static readonly EnemyAction Act1FourthWallFusion = new(ActionId.Act1FourthWallFusion)
    {
        Effects = [Damage(split: Stack(6))],
        DeathExplanation = "Fourth-wall Fusion: the six non-tanks share the healer's stack",
    };

    public static readonly EnemyAction SnakingKick = new(ActionId.SnakingKick)
    {
        Area = new() { Size = MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Snaking Kick: Lindwurm turns to a random player and kicks the half in front: get behind him",
    };

    // Its sheet shape is custom (cast type 6), so the scenario judges who is in front.
    public static readonly EnemyAction DoubleSobatBuster = new(ActionId.DoubleSobatBuster)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction DoubleSobatRepeat = new(ActionId.DoubleSobatRepeat)
    {
        Area = new() { Size = MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Double Sobat: he turns and kicks again: move to the half he turned away from",
    };

    public static readonly EnemyAction EsotericFinisher = new(ActionId.EsotericFinisher)
    {
        Effects = [Damage(TankBuster, split: Exactly(1))],
        DeathExplanation = "Esoteric Finisher: 10y busters on both tanks: tanks out through the boss, apart from each other and the party",
    };

    public static readonly EnemyAction TimelessSpite = new(ActionId.TimelessSpite)
    {
        Effects = [Damage(split: Exactly(4))],
        DeathExplanation = "Netherwrath: two stacks on the two players nearest (or furthest from) Lindwurm, four in each, light parties apart",
    };

    public static readonly EnemyAction MitoticLysis = new(ActionId.MitoticLysis)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Mitotic Phase bursts 9 round everyone: spread to the corners of your platform",
    };

    public static readonly EnemyAction CellShedding = new(ActionId.CellShedding)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Rotting Flesh bursts 6 round each player Ravenous Reach cleansed: spread inside the cleave",
    };

    public static readonly EnemyAction SlaughtershedLysis = new(ActionId.SlaughtershedLysis)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Dramatic Lysis: the four marked spread, 6 apart, in the corner the puddles leave open",
    };

    public static readonly EnemyAction SlaughtershedFusion = new(ActionId.SlaughtershedFusion)
    {
        Effects = [Damage(split: Exactly(4))],
        DeathExplanation = "Fourth-wall Fusion: the other role's four stack in the small gap in the other north corner",
    };

    public static readonly EnemyAction TopTierSlam = new(ActionId.TopTierSlam)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "Top-tier Slam: the fire clone's nearest player shares it with one partner, no more",
    };

    public static readonly EnemyAction MightyMagic = new(ActionId.MightyMagic)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Mighty Magic: the dark clone hits its two nearest players, who must be apart from everyone",
    };

    public static readonly EnemyAction FirefallSplash = new(ActionId.FirefallSplash)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Firefall Splash: Lindwurm lands on the player with his tether: keep 5 away from them",
    };

    public static readonly EnemyAction ManaBurst = new(ActionId.ManaBurst)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Mana Burst covers 20 round each defamation and the untethered player: those go to the west, east and south walls, everyone else north",
    };

    public static readonly EnemyAction HeavySlam = new(ActionId.HeavySlam)
    {
        Effects = [Damage(split: Stack(4))],
        DeathExplanation = "Heavy Slam: four share each stack, the west half south-west of Lindwurm and the east half south-east",
    };

    public static EnemyAction Visual(uint actionId) => new(actionId)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };
}
