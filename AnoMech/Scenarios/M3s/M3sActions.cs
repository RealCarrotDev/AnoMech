using System.Linq;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Core.EnemyActions.Targets;
using AnoMech.Core.Game;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s;

public static class M3sActions
{
    // -- Lariat: a late circle (or, while the boss burns, a donut) and a narrow cone at each target --

    public static readonly EnemyAction OctupleLariatCircle = Out(ActionId.OctupleLariatCircle);
    public static readonly EnemyAction QuadrupleLariatCircle = Out(ActionId.QuadrupleLariatCircle);
    public static readonly EnemyAction OctupleLariatDonut = In(ActionId.OctupleLariatDonut);
    public static readonly EnemyAction QuadrupleLariatDonut = In(ActionId.QuadrupleLariatDonut);

    private static EnemyAction Out(uint actionId) => new(actionId)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the Lariat's late circle: stand out of melee range",
    };

    // UNVERIFIED: the donut's hole.
    private static EnemyAction In(uint actionId) => new(actionId)
    {
        Area = new() { Size = 6f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "the burning Lariat is a donut: stand in melee range",
    };

    // UNVERIFIED: the cones' width.
    public static readonly EnemyAction OctupleBlazingLariat = new(ActionId.OctupleBlazingLariat)
    {
        Area = new() { Size = System.MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Octuple Lariat aims a cone at everyone: spread so no cone crosses another player",
    };

    public static readonly EnemyAction QuadrupleBlazingLariat = new(ActionId.QuadrupleBlazingLariat)
    {
        Area = new() { Size = System.MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), split: Stack(2)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Quadruple Lariat aims a shared cone at one role group: stand behind your partner, away from the other cones",
    };

    // -- Dive: Brute Bomber lands on a wall, then a circle on everyone (Octo) or on one role group (Quadro) --

    // UNVERIFIED: how close to the landing the proximity damage kills.
    public static readonly EnemyAction OctoboomDiveProximity = Proximity(ActionId.OctoboomDiveProximity);
    public static readonly EnemyAction QuadroboomDiveProximity = Proximity(ActionId.QuadroboomDiveProximity);

    private static EnemyAction Proximity(uint actionId) => new(actionId)
    {
        Effects = [Damage(split: Falloff(15f))],
        DeathExplanation = "the Dive's landing: get to the far side of the arena",
    };

    public static readonly EnemyAction OctoboomDiveboom = new(ActionId.OctoboomDiveboom)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Octoboom Dive's Diveboom is a spread",
    };

    public static readonly EnemyAction QuadroboomDiveboom = new(ActionId.QuadroboomDiveboom)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), split: Stack(2)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Quadroboom Dive's Diveboom is a partner stack",
    };

    // -- Final Fusedown --

    public static readonly EnemyAction SelfDestructShort = SelfDestruct(ActionId.SelfDestructShort);
    public static readonly EnemyAction SelfDestructLong = SelfDestruct(ActionId.SelfDestructLong);

    private static EnemyAction SelfDestruct(uint actionId) => new(actionId)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a Lit Fuse's Self-destruct",
    };

    public static readonly EnemyAction FuseExplosionShort = FuseExplosion(ActionId.FuseExplosionShort);
    public static readonly EnemyAction FuseExplosionLong = FuseExplosion(ActionId.FuseExplosionLong);

    private static EnemyAction FuseExplosion(uint actionId) => new(actionId)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 3f)],
        DeathExplanation = "a fuse went off on another player or on you twice: players whose fuse goes off stand clear of everyone",
    };

    // -- Brutal Impact and Knuckle Sandwich: the first hit is the cast, the rest follow every 1.1s --

    public static readonly EnemyAction BrutalImpact = new(ActionId.BrutalImpact) { Effects = [Damage()] };
    public static readonly EnemyAction BrutalImpactHit = new(ActionId.BrutalImpactHit) { Effects = [Damage()] };

    public static readonly EnemyAction KnuckleSandwich = Sandwich(ActionId.KnuckleSandwich);
    public static readonly EnemyAction KnuckleSandwichHit = Sandwich(ActionId.KnuckleSandwichHit);

    private static EnemyAction Sandwich(uint actionId) => new(actionId)
    {
        Effects = [Damage(TankBuster, split: Exactly(2))],
        DeathExplanation = "Knuckle Sandwich is shared by the two tanks alone",
    };

    // -- Barbarous Barrage: each tower throws its soakers away from its centre --

    // UNVERIFIED: the knockbacks' speed.
    public static readonly EnemyAction BarrageFourTower = Tower(ActionId.BarrageFourTower, 23f);
    public static readonly EnemyAction BarrageTwoTower = Tower(ActionId.BarrageTwoTower, 19f);
    public static readonly EnemyAction BarrageEightTower = Tower(ActionId.BarrageEightTower, 15f);

    private static EnemyAction Tower(uint actionId, float distance) => new(actionId)
    {
        Effects = [Damage(), Push(distance, 2f * distance)],
    };

    public static readonly EnemyAction BarrageUnmitigated = new(ActionId.BarrageUnmitigated)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a Barbarous Barrage tower went off short of soakers",
    };

    public static readonly EnemyAction MurderousMist = new(ActionId.MurderousMist)
    {
        Area = new() { Size = 3f * System.MathF.PI / 4f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Murderous Mist covers all but the quarter behind Brute Bomber",
    };

    // -- Tag Team: each clone's first Lariat must hit only the players chained to it --

    public static readonly EnemyAction FirstCloneLariatRight = CloneLariat(ActionId.LariatComboFirstRight, Designations.ChainedToFirstClone, Designations.ChainedToSecondClone);
    public static readonly EnemyAction FirstCloneLariatLeft = CloneLariat(ActionId.LariatComboFirstLeft, Designations.ChainedToFirstClone, Designations.ChainedToSecondClone);
    public static readonly EnemyAction SecondCloneLariatRight = CloneLariat(ActionId.LariatComboFirstRight, Designations.ChainedToSecondClone, Designations.ChainedToFirstClone);
    public static readonly EnemyAction SecondCloneLariatLeft = CloneLariat(ActionId.LariatComboFirstLeft, Designations.ChainedToSecondClone, Designations.ChainedToFirstClone);

    private static EnemyAction CloneLariat(uint actionId, Designation own, Designation other) => new(actionId)
    {
        Effects = [On(Designated(own), Damage()), On(Designated(other), Damage(Lethal))],
        DeathExplanation = "took the other clone's Lariat; be hit only by the clone you are chained to",
    };

    public static readonly EnemyAction LariatComboReturnRight = LariatReturn(ActionId.LariatComboSecondRight);
    public static readonly EnemyAction LariatComboReturnLeft = LariatReturn(ActionId.LariatComboSecondLeft);

    private static EnemyAction LariatReturn(uint actionId) => new(actionId)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the clones charge back with the same fist: the quarter both first Lariats hit is safe",
    };

    // -- Fuses of Fury: Tag Team again, with everyone also chained to Brute Bomber's Murderous Mist --

    public static readonly EnemyAction FuryFirstCloneLariatRight = CloneLariat(ActionId.FuryLariatComboFirstRight, Designations.ChainedToFirstClone, Designations.ChainedToSecondClone);
    public static readonly EnemyAction FuryFirstCloneLariatLeft = CloneLariat(ActionId.FuryLariatComboFirstLeft, Designations.ChainedToFirstClone, Designations.ChainedToSecondClone);
    public static readonly EnemyAction FurySecondCloneLariatRight = CloneLariat(ActionId.FuryLariatComboFirstRight, Designations.ChainedToSecondClone, Designations.ChainedToFirstClone);
    public static readonly EnemyAction FurySecondCloneLariatLeft = CloneLariat(ActionId.FuryLariatComboFirstLeft, Designations.ChainedToSecondClone, Designations.ChainedToFirstClone);
    public static readonly EnemyAction FuryLariatComboReturnRight = LariatReturn(ActionId.FuryLariatComboSecondRight);
    public static readonly EnemyAction FuryLariatComboReturnLeft = LariatReturn(ActionId.FuryLariatComboSecondLeft);

    // UNVERIFIED: a quarter cone behind Brute Bomber, as BossMod draws it; the sheet says only "cone".
    public static readonly EnemyAction FuryMurderousMist = new(ActionId.FuryMurderousMist)
    {
        Area = new() { Size = System.MathF.PI / 4f },
        Effects = [Damage()],
    };

    // -- Fuse or Foe: a turning cone, two waves of rings out of the corners, then everyone's fuse --

    public static readonly EnemyAction InfernalSpinFirst = InfernalSpin(ActionId.InfernalSpinFirst);
    public static readonly EnemyAction InfernalSpinRest = InfernalSpin(ActionId.InfernalSpinRest);

    private static EnemyAction InfernalSpin(uint actionId) => new(actionId)
    {
        Area = new() { Size = System.MathF.PI / 6f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Infernal Spin turns a cone round Brute Bomber; follow just behind it",
    };

    public static readonly EnemyAction[] ExplosiveRainOne = ExplosiveRain(ActionId.ExplosiveRainCircleOne, ActionId.ExplosiveRainInnerOne, ActionId.ExplosiveRainOuterOne);
    public static readonly EnemyAction[] ExplosiveRainTwo = ExplosiveRain(ActionId.ExplosiveRainCircleTwo, ActionId.ExplosiveRainInnerTwo, ActionId.ExplosiveRainOuterTwo);

    private static EnemyAction[] ExplosiveRain(uint circle, uint inner, uint outer) =>
    [
        new(circle) { Effects = [Damage(Lethal)], DeathExplanation = "Explosive Rain starts as a circle, then rings out from it" },
        new(inner) { Area = new() { Size = 8f }, Effects = [Damage(Lethal)], DeathExplanation = "Explosive Rain's first ring: stand where its circle went off" },
        new(outer) { Area = new() { Size = 16f }, Effects = [Damage(Lethal)], DeathExplanation = "Explosive Rain's last ring: stand where its first ring went off" },
    ];

    // -- Barbarous Barrage 2: Brute Bomber charges across from a wall and back, each time with a fist up --

    public static readonly EnemyAction[] BarrageLariatFirst = [BarrageLariat(ActionId.BarrageLariatComboFirstRight), BarrageLariat(ActionId.BarrageLariatComboFirstLeft)];
    public static readonly EnemyAction[] BarrageLariatSecond = [BarrageLariat(ActionId.BarrageLariatComboSecondRight), BarrageLariat(ActionId.BarrageLariatComboSecondLeft)];

    private static EnemyAction BarrageLariat(uint actionId) => new(actionId)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Lariat Combo covers the charge and the raised fist's whole side",
    };

    // -- Fusefield: a spark that meets a player bursts for everyone --

    // UNVERIFIED: the vulnerability's length.
    public static readonly EnemyAction ManaExplosion = new(ActionId.ManaExplosion)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 3f)],
        DeathExplanation = "a spark burst while the last burst's vulnerability was up; one at a time",
    };

    public static readonly EnemyAction ManaExplosionKill = new(ActionId.ManaExplosionKill)
    {
        Effects = [On(OnlyCastTarget, Damage(Lethal)), On(ExceptCastTarget, Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 3f))],
        DeathExplanation = "touched a spark with no Bombarium left to spend",
    };

    public static readonly EnemyAction Fuseflare = new(ActionId.Fuseflare)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a spark reached the fusefield in the middle",
    };

    // -- Bombarian Special: six raidwides with an out and an in between, then a push from the middle --

    public static readonly EnemyAction[] SpecialRaidwides =
    [
        .. System.Linq.Enumerable.Range(0, 5).Select(i => new EnemyAction(ActionId.SpecialRaidwideOne + (uint)i) { Effects = [Damage()] }),
        new EnemyAction(ActionId.SpecialRaidwideSix) { Effects = [Damage()] },
    ];

    public static readonly EnemyAction SpecialOut = new(ActionId.SpecialOut)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Bombarian Special's first circle: out of the middle",
    };

    public static readonly EnemyAction SpecialIn = new(ActionId.SpecialIn)
    {
        Area = new() { Size = 6f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Bombarian Special's donut follows the circle: back in",
    };

    public static readonly EnemyAction SpecialMiddle = new(ActionId.SpecialMiddle)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Bombarian Special's last circle in the middle",
    };

    // UNVERIFIED: the push's speed.
    public static readonly EnemyAction SpecialKnockback = new(ActionId.SpecialKnockback) { Effects = [Damage(), Push(10f, 20f)] };

    public static readonly EnemyAction BombariboomSpread = new(ActionId.BombariboomSpread)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Octoboom Bombarian Special ends in a spread",
    };

    public static readonly EnemyAction BombariboomPair = new(ActionId.BombariboomPair)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), split: Stack(2)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Quadroboom Bombarian Special ends in partner stacks",
    };
}
