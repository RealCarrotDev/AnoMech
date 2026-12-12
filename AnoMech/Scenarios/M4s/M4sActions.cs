using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Core.EnemyActions.Targets;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s;

public static class M4sActions
{
    // -- Bewitching Flight into Electrifying Witch Hunt --

    public static readonly EnemyAction BewitchingFlightLine = new(ActionId.BewitchingFlightLine)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Bewitching Flight's wings fire lines down the arena; stand between them",
    };

    public static readonly EnemyAction Electray = new(ActionId.Electray)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the gun batteries on the walls fire Electray across the arena",
    };

    public static readonly EnemyAction ElectrifyingBurst = new(ActionId.ElectrifyingBurst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the wing lines burst wide, the inner three or the outer two at a time",
    };

    // UNVERIFIED: the vulnerability's length; the guide says it lasts into the physical Witch Hunt bait.
    public static readonly EnemyAction ElectrifyingWitchHuntSpread = new(ActionId.ElectrifyingWitchHuntSpread)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f),
            On(OnlyCastTarget, ApplyStatus(StatusId.ForkedLightning, 8.5f))],
        DeathExplanation = "Electrifying Witch Hunt hits one role group: everyone spreads",
    };

    public static readonly EnemyAction ElectrifyingWitchHuntBait = new(ActionId.ElectrifyingWitchHuntBait)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 2f)],
        DeathExplanation = "Witch Hunt hits the four nearest or farthest: the role without Forked Lightning takes it, spread",
    };

    public static readonly EnemyAction ForkedLightning = new(ActionId.ForkedLightning)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 2f)],
        DeathExplanation = "Forked Lightning goes off round its holder: stand clear of them",
    };

    // -- Electrope Edge --

    public static readonly EnemyAction Witchgleam = new(ActionId.Witchgleam)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Witchgleam fires from Wicked Thunder at the electromines on the diagonals; stand on a cardinal",
    };

    public static readonly EnemyAction Spark = new(ActionId.Spark)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "an electromine hit once by Witchgleam bursts over its own square",
    };

    public static readonly EnemyAction SparkTwo = new(ActionId.SparkTwo)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "an electromine hit twice by Witchgleam bursts over its whole quarter",
    };

    public static readonly EnemyAction SidewiseSparkLeft = SidewiseSpark(ActionId.SidewiseSparkLeft);
    public static readonly EnemyAction SidewiseSparkRight = SidewiseSpark(ActionId.SidewiseSparkRight);

    private static EnemyAction SidewiseSpark(uint actionId) => new(actionId)
    {
        Area = new() { Size = System.MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Sidewise Spark cleaves half the arena",
    };

    // UNVERIFIED: the vulnerability's length.
    public static readonly EnemyAction FourStar = new(ActionId.FourStar)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(2)), ApplyStatus(StatusId.MagicVulnerabilityUp, 2f)],
        DeathExplanation = "Four Star is a pair stack on each support: one partner each",
    };

    public static readonly EnemyAction EightStar = new(ActionId.EightStar)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 2f)],
        DeathExplanation = "Eight Star is a spread",
    };

    // -- Lightning Cage --

    public static readonly EnemyAction CageWitchgleam = new(ActionId.CageWitchgleam)
    {
        Effects = [Damage()],
        DeathExplanation = "Witchgleam fires at a player and adds to the count of everyone in its line",
    };

    public static readonly EnemyAction LightningCageCell = new(ActionId.LightningCageCell)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Lightning Cage fills twelve of the twenty-five squares",
    };

    public static readonly EnemyAction SparkII = CondenserSpark(ActionId.SparkII);
    public static readonly EnemyAction SparkIII = CondenserSpark(ActionId.SparkIII);

    private static EnemyAction CondenserSpark(uint actionId) => new(actionId)
    {
        Effects = [On(OnlyCastTarget, Damage()), On(ExceptCastTarget, Damage(Lethal))],
        DeathExplanation = "Electrical Condenser bursts over three squares a side at two hits, five at three: stand in your count's square",
    };

    // -- Ion Cluster --

    // UNVERIFIED: that a second hit inside the vulnerability kills; the guide says three or more do.
    public static readonly EnemyAction StampedingThunder = new(ActionId.StampedingThunder)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 1.5f)],
        DeathExplanation = "Stampeding Thunder pounds three of the four columns: run to the one the cannon isn't aimed at",
    };

    public static readonly EnemyAction StampedingThunderFinish = new(ActionId.StampedingThunderFinish)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Stampeding Thunder breaks three of the four columns",
    };

    public static readonly EnemyAction PositronStream = new(ActionId.PositronStream) { Effects = [Damage()] };
    public static readonly EnemyAction NegatronStream = new(ActionId.NegatronStream) { Effects = [Damage()] };

    public static readonly EnemyAction AxeCurrent = new(ActionId.AxeCurrent)
    {
        Area = new() { Size = 12.5f * System.MathF.PI / 180f },
        Effects = [Damage()],
    };

    public static readonly EnemyAction SpinningCurrent = new(ActionId.SpinningCurrent)
    {
        Effects = [On(OnlyCastTarget, Damage()), On(ExceptCastTarget, Damage(Lethal))],
        DeathExplanation = "Spinning Conductor bursts a little round its holder",
    };

    public static readonly EnemyAction RoundhouseCurrent = new(ActionId.RoundhouseCurrent)
    {
        Area = new() { Size = 10f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Roundhouse Conductor is a donut round its holder: keep within ten yalms of it",
    };

    public static readonly EnemyAction ColliderCurrent = new(ActionId.ColliderCurrent)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a Collider Conductor was not hit by a current",
    };

    // -- Electrope Transplant --

    public static readonly EnemyAction FulminousField = new(ActionId.FulminousField)
    {
        Area = new() { Size = 15f * System.MathF.PI / 180f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Fulminous Field fires eight cones that turn by half a gap each hit; step into the slice just hit",
    };

    public static readonly EnemyAction FulminousFieldRest = FulminousField with { ActionId = ActionId.FulminousFieldRest };

    // UNVERIFIED: which vulnerability Conduction Point applies, and for how long.
    public static readonly EnemyAction ConductionPoint = new(ActionId.ConductionPoint)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 4f)],
        DeathExplanation = "Conduction Point marks one role group: everyone spreads",
    };

    public static readonly EnemyAction ForkedFissures = new(ActionId.ForkedFissures)
    {
        Effects = [Damage()],
        DeathExplanation = "Forked Fissures runs from the centre through each Conduction Point: a partner stands in front of it",
    };

    // -- Sabertail into Wicked Special --

    public static readonly EnemyAction SabertailFirst = new(ActionId.SabertailFirst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Sabertail runs exaflares across the grid; step in behind one once it has passed",
    };

    public static readonly EnemyAction SabertailRest = SabertailFirst with { ActionId = ActionId.SabertailRest };

    // UNVERIFIED: the vulnerability; it stands for two stacks overlapping being lethal.
    public static readonly EnemyAction WickedBlazeStack = new(ActionId.WickedBlazeStack)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(4)), ApplyStatus(StatusId.MagicVulnerabilityUp, 0.5f)],
        DeathExplanation = "Wicked Blaze stacks on both healers: one light party on each, apart from the other",
    };

    public static readonly EnemyAction WickedSpecialCenterLine = new(ActionId.WickedSpecialCenterLine)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Wicked Special cleaves the middle: go to the sides",
    };

    public static readonly EnemyAction WickedSpecialSidesLine = new(ActionId.WickedSpecialSidesLine)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Wicked Special cleaves both sides: go to the middle",
    };

    // -- Mustard Bomb --

    // UNVERIFIED: Magic Vulnerability Up stands in for Fire Resistance Down II; its length is a guess.
    public static readonly EnemyAction MustardBombFirst = new(ActionId.MustardBombFirst)
    {
        Effects = [On(OnlyCastTarget, Damage(TankBuster)), On(ExceptCastTarget, Damage(Lethal)),
            On(OnlyCastTarget, ApplyStatus(StatusId.MagicVulnerabilityUp, 20f)), On(OnlyCastTarget, ApplyStatus(StatusId.MustardBomb, 10f))],
        DeathExplanation = "Mustard Bomb's tethers are tank busters: tanks take them and stand apart",
    };

    public static readonly EnemyAction KindlingCauldron = new(ActionId.KindlingCauldron)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 20f)],
        DeathExplanation = "Kindling Cauldron hits four of the untethered: everyone spreads",
    };

    public static readonly EnemyAction MustardBombSecond = new(ActionId.MustardBombSecond)
    {
        Effects = [On(OnlyCastTarget, Damage(VulnerableTo(StatusId.MagicVulnerabilityUp))), On(ExceptCastTarget, Damage(Lethal))],
        DeathExplanation = "the tanks pass Mustard Bomb by touch to the two the Cauldron missed, who go off alone",
    };

    // -- Aetherial Conversion --

    public static readonly EnemyAction SwitchOfFlame = new(ActionId.SwitchOfFlame)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a fire tail bursts round its red dot: start away from the first tail, then cross over",
    };

    // UNVERIFIED: the push's speed.
    public static readonly EnemyAction SwitchOfTides = new(ActionId.SwitchOfTides)
    {
        Effects = [Damage(), Push(25f, 50f)],
        DeathExplanation = "a water tail knocks everyone away from its red dot: stand beside it, toward the middle",
    };

    // -- Twilight Sabbath --

    public static readonly EnemyAction WickedFirePuddle = new(ActionId.WickedFirePuddle)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Wicked Fire drops a big puddle where each player stood: bait it together, then leave",
    };

    public static readonly EnemyAction TwilightSidewiseSparkRight = TwilightSidewiseSpark(ActionId.TwilightSidewiseSparkRight);
    public static readonly EnemyAction TwilightSidewiseSparkLeft = TwilightSidewiseSpark(ActionId.TwilightSidewiseSparkLeft);

    private static EnemyAction TwilightSidewiseSpark(uint actionId) => new(actionId)
    {
        Area = new() { Size = System.MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "each Wicked Replica cleaves half the arena to one side: two together leave one quarter",
    };

    // -- Flame Slash, Raining Swords, Chain Lightning --

    public static readonly EnemyAction FlameSlashLine = new(ActionId.FlameSlashLine)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Flame Slash burns down the middle and breaks it away: go to the side columns",
    };

    public static readonly EnemyAction RainingSwordsTower = new(ActionId.RainingSwordsTower)
    {
        Effects = [Damage()],
        DeathExplanation = "Raining Swords drops four towers down each column, one player in each",
    };

    // UNVERIFIED: lethal stands in for the heavy raidwide and Sustained Damage a missed tower deals.
    public static readonly EnemyAction RainingSwordsUnsoaked = new(ActionId.RainingSwordsUnsoaked)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a Raining Swords tower went unsoaked",
    };

    public static readonly EnemyAction ChainLightningFirst = new(ActionId.ChainLightningFirst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Chain Lightning sets off three of a column's four swords at a time, in the order it ran through them: stand at the spared one",
    };

    public static readonly EnemyAction ChainLightningRest = ChainLightningFirst with { ActionId = ActionId.ChainLightningRest };

    // -- Sunrise Sabbath --

    public static readonly EnemyAction SunrisePositronStream = SunriseStream(ActionId.SunrisePositronStream);
    public static readonly EnemyAction SunriseNegatronStream = SunriseStream(ActionId.SunriseNegatronStream);
    public static readonly EnemyAction SunrisePositronStreamSecond = SunriseStream(ActionId.SunrisePositronStreamSecond);
    public static readonly EnemyAction SunriseNegatronStreamSecond = SunriseStream(ActionId.SunriseNegatronStreamSecond);

    private static EnemyAction SunriseStream(uint actionId) => new(actionId)
    {
        Effects = [Damage()],
        DeathExplanation = "each cannon fires at whoever is nearest: that must be a player of the other charge whose turn it is, alone in the line",
    };

    public static readonly EnemyAction SoaringSoulpress = new(ActionId.SoaringSoulpress)
    {
        Effects = [Damage()],
        DeathExplanation = "each Soaring Soulpress tower takes two players",
    };

    public static readonly EnemyAction SoaringSoulpressSecond = SoaringSoulpress with { ActionId = ActionId.SoaringSoulpressSecond };

    // UNVERIFIED: lethal stands in for the heavy raidwide and Sustained Damage a missed tower deals.
    public static readonly EnemyAction SoaringSoulpressUnsoaked = new(ActionId.SoaringSoulpressUnsoaked)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a Soaring Soulpress tower had fewer than two players",
    };

    // -- Sword Quiver --

    public static readonly EnemyAction SwordQuiverHit = new(ActionId.SwordQuiverHit)
    {
        Effects = [Damage()],
        DeathExplanation = "Sword Quiver hits the whole party",
    };

    public static readonly EnemyAction SwordQuiverBurst = new(ActionId.SwordQuiverBurst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the four sword lines burst: stand in a gap between them",
    };

    // UNVERIFIED: the cone's width.
    public static readonly EnemyAction SwordQuiverLaceration = new(ActionId.SwordQuiverLaceration)
    {
        Area = new() { Size = System.MathF.PI / 6f },
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), split: Exactly(2)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 1f)],
        DeathExplanation = "Laceration cones from the middle at one role group: each shares with one partner of the other",
    };

    // -- Wicked Bolt --

    public static readonly EnemyAction WickedBoltStack = new(ActionId.WickedBoltStack)
    {
        Effects = [Damage(split: Stack(8))],
        DeathExplanation = "Wicked Bolt is a five-hit stack for the whole party",
    };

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
