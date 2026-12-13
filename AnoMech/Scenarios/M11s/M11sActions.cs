using System;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Core.EnemyActions.Targets;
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

    // UNVERIFIED: how many it takes; all eight took it in the log.
    public static readonly EnemyAction HeavyWeight = new(ActionId.HeavyWeight)
    {
        Effects = [Damage(split: Stack(6))],
        DeathExplanation = "Heavy Weight is a party stack on a healer after the axe",
    };

    // UNVERIFIED: the cone's width.
    public static readonly EnemyAction SweepingVictory = new(ActionId.SweepingVictory)
    {
        Area = new() { Size = MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 1f)],
        DeathExplanation = "Sweeping Victory cleaves toward every player after the scythe: spread around the Tyrant",
    };

    public static readonly EnemyAction SharpTaste = new(ActionId.SharpTaste)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), split: Stack(4)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 1f)],
        DeathExplanation = "Sharp Taste is a line stack on each healer after the sword: four in each, not both",
    };

    public static readonly EnemyAction RawSteelAxeBuster = new(ActionId.RawSteelAxeBuster)
    {
        Effects = [Damage(TankBuster, split: Exactly(2))],
        DeathExplanation = "Axe: Raw Steel is shared by the two tanks, and only them",
    };

    public static readonly EnemyAction RawSteelAxeImpact = new(ActionId.RawSteelAxeImpact)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Axe: Impact drops on every non-tank, spread out away from the tanks",
    };

    public static readonly EnemyAction RawSteelScytheBuster = new(ActionId.RawSteelScytheBuster)
    {
        Area = new() { Size = MathF.PI / 4f },
        Effects = [Damage(TankBuster, split: Exactly(1))],
        DeathExplanation = "Scythe: a wide cone on each tank, apart from each other and away from the party",
    };

    public static readonly EnemyAction RawSteelScytheHeavyHitter = new(ActionId.RawSteelScytheHeavyHitter)
    {
        Area = new() { Size = MathF.PI / 8f },
        Effects = [Damage(split: Stack(4))],
        DeathExplanation = "Scythe: Heavy Hitter is a cone shared by the party, stacked behind the boss",
    };

    public static readonly EnemyAction Cometite = new(ActionId.Cometite)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Cometite drops under everyone three times: keep moving",
    };

    public static readonly EnemyAction CometSpread = new(ActionId.CometSpread)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Comet hits everyone: fan out 6 apart",
    };

    public static readonly EnemyAction CrushingCometStack = new(ActionId.CrushingCometStack)
    {
        Effects = [Damage(split: Stack(6))],
        DeathExplanation = "Crushing Comet is a stack on a healer: everyone in",
    };

    // UNVERIFIED: the guide calls these a 35% damage down rather than a death.
    public static readonly EnemyAction OrbitalOmen = new(ActionId.OrbitalOmen)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Orbital Omen fires a row and a column at a time, in the order the portals appeared: wait out the first pair, then step into where they crossed",
    };

    public static readonly EnemyAction FireAndFuryFront = new(ActionId.FireAndFuryFront)
    {
        Area = new() { Size = MathF.PI / 4f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Fire and Fury cleaves his front and back: stand to his sides",
    };

    public static readonly EnemyAction FireAndFuryBack = FireAndFuryFront with { ActionId = ActionId.FireAndFuryBack };

    public static readonly EnemyAction DanceOfDominationFirst = new(ActionId.DanceOfDominationFirst) { Effects = [Damage()] };
    public static readonly EnemyAction DanceOfDominationRepeat = DanceOfDominationFirst with { ActionId = ActionId.DanceOfDominationRepeat };
    public static readonly EnemyAction DanceOfDominationLast = DanceOfDominationFirst with { ActionId = ActionId.DanceOfDominationLast };

    public static readonly EnemyAction EyeOfTheHurricane = new(ActionId.EyeOfTheHurricane)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "Eye of the Hurricane is a partner stack: exactly two players in each",
    };

    public static readonly EnemyAction HurricaneExplosion = new(ActionId.HurricaneExplosion)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the Dance of Domination lines explode: find the gap between the parallel lines that the diagonals miss",
    };

    public static readonly EnemyAction WallExplosion = new(ActionId.WallExplosion)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the Great Wall of Fire line explodes where the Tyrant was facing just after it: the tanks walk round before it goes off",
    };

    public static readonly EnemyAction CosmicKiss = new(ActionId.CosmicKiss)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction CometExplosion = new(ActionId.CometExplosion)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a rock broken by Fearsome Fireball explodes: get well clear of it",
    };

    public static readonly EnemyAction Shockwave = new(ActionId.Shockwave)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction HeartbreakKickTower = new(ActionId.HeartbreakKickTower)
    {
        Effects = [Damage(split: Stack(8))],
        DeathExplanation = "Heartbreak Kick is a tower in the middle the whole party soaks, every hit",
    };

    public static readonly EnemyAction ExplosionTower = new(ActionId.ExplosionTower)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "each Majestic Meteor tower needs exactly two players",
    };

    public static readonly EnemyAction MajesticMeteorPuddle = new(ActionId.MajesticMeteorPuddle)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Majestic Meteor drops three puddles under everyone in turn: keep moving, away from everyone's puddles",
    };

    public static readonly EnemyAction FireBreathLine = new(ActionId.FireBreathLine)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction MajesticMeteowrath = new(ActionId.MajesticMeteowrath)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction MajesticMeteorain = new(ActionId.MajesticMeteorain)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction MassiveMeteorStack = new(ActionId.MassiveMeteorStack)
    {
        Effects = [Damage(split: Stack(4))],
        DeathExplanation = "Massive Meteor is a five-hit stack on one player per platform: all four on the platform stack",
    };

    public static readonly EnemyAction ArcadionAvalanchePlatform = new(ActionId.ArcadionAvalanchePlatform)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction MammothMeteor = new(ActionId.MammothMeteor)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction AtomicImpact = new(ActionId.AtomicImpact)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction EclipticMajesticMeteor = new(ActionId.EclipticMajesticMeteor)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Majestic Meteor drops six puddles under everyone without prey: move a puddle's width each time",
    };

    public static readonly EnemyAction EclipticCosmicKiss = new(ActionId.EclipticCosmicKiss)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "the Cosmic Kiss towers take exactly one tank each",
    };

    public static readonly EnemyAction WeightyImpact = new(ActionId.WeightyImpact)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "the Weighty Impact towers take exactly two players each, not tanks or prey",
    };

    public static readonly EnemyAction EclipticMeteowrath = new(ActionId.EclipticMeteowrath)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction FireballLine = new(ActionId.FourWayFireballLine)
    {
        Area = new() { AdjustTargets = Nobody },
        Effects = [],
    };

    public static readonly EnemyAction PowerfulGust = new(ActionId.PowerfulGust)
    {
        Area = new() { Size = MathF.PI / 4f },
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Powerful Gust: each tornado cones its two nearest players: two per tornado, wide apart, supports left and DPS right facing in",
    };
}
