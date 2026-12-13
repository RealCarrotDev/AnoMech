namespace AnoMech.Scenarios.M12s;

public static class M12sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: the arena's half-width.
    public const float ArenaHalfWidth = 20f;

    public static class BNpcBaseId
    {
        public const uint Lindwurm = 19195;
        // UNVERIFIED: the boss-rank BNpcBase row after Lindwurm's, with the next model.
        public const uint LindwurmII = 19202;
    }

    public static class BNpcNameId
    {
        public const uint Lindwurm = 14378;
        public const uint LindwurmII = 14379;
    }

    public static class ActionId
    {
        public const uint MortalSlayerCast = 0xB495;
        public const uint MortalSlayerGreen = 0xB496;
        public const uint MortalSlayerPurple = 0xB498;
        public const uint GrotesquerieActOne = 0xBEBD;
        public const uint PhagocyteSpotlight = 0xB49E;
        public const uint RavenousReachBoss = 46185;
        public const uint RavenousReachCone = 46237;
        public const uint HemorrhagicProjection = 46255;
        public const uint DramaticLysis = 46250;
        public const uint FourthWallFusion = 46254;
        public const uint Burst = 46239;
        public const uint VisceralBurst = 46294;
        public const uint Act1FourthWallFusion = 47545;
        public const uint SnakingKick = 46375;
        public const uint DoubleSobatCast = 46368;
        public const uint DoubleSobatBuster = 46369;
        public const uint DoubleSobatRepeat = 46373;
        public const uint EsotericFinisher = 46374;
        public const uint NetherwrathNear = 46382;
        public const uint NetherwrathFar = 46383;
        public const uint TimelessSpite = 46384;
        public const uint GrotesquerieActTwo = 48830;
        public const uint Act2Spotlight = 46262;
        public const uint CruelCoil = 46266;
        public const uint CruelCoilBind = 46194;
        public const uint SkinsplitterBoss = 46268;
        public const uint Skinsplitter = 46398;
        public const uint LysisBreak = 46260;
        public const uint RoilingMassChain = 46259;
        public const uint RoilingMassBlob = 46263;
        public const uint ConstrictorBoss = 46271;
        public const uint Constrictor = 46274;
        public const uint GrotesquerieActThree = 48831;
        public const uint FeralFission = 48649;
        public const uint GrandEntrance = 46243;
        public const uint BringDownTheHouse = 48650;
        public const uint BringDownTheHouseLarge = 46244;
        public const uint MitoticLysis = 46256;
        public const uint MetamitosisTower = 47395;
        public const uint SplitScourge = 46251;
        public const uint VenomousScourge = 46248;
        public const uint GrotesquerieCurtainCall = 48832;
        public const uint CellShedding = 46252;
        public const uint SlaughtershedBoss = 46278;
        public const uint SlaughtershedRaidwide = 44489;
        public const uint SlaughtershedLysis = 46292;
        public const uint SlaughtershedFusion = 46293;
        public const uint RaptorKnucklesWestEast = 46284;
        public const uint RaptorKnucklesEastWest = 46286;
        public const uint RaptorKnucklesKnockback = 47559;
        public const uint SerpentineScourgeWestEast = 46283;
        public const uint SerpentineScourgeEastWest = 46285;
        public const uint SerpentineScourgeRect = 47548;
        public const uint Replication = 46296;
        public const uint CloneDash = 46297;
        public const uint WingedScourgeVertical = 46298;
        public const uint WingedScourge = 46300;
        public const uint TopTierSlamCast = 46301;
        public const uint TopTierSlam = 46302;
        public const uint MightyMagicCast = 46303;
        public const uint MightyMagic = 46304;
        public const uint Staging = 46305;
        public const uint FirefallSplashCast = 46307;
        public const uint FirefallSplash = 46308;
        public const uint ScaldingWaves = 46309;
        public const uint ManaBurstVisual = 46310;
        public const uint ManaBurst = 46311;
        public const uint HeavySlam = 46312;
        public const uint CloneGrotesquerie = 46313;
        public const uint CloneProjection = 46315;
        public const uint BloodWakening = 46336;
        public const uint LindwurmsWaterIII = 46337;
        public const uint LindwurmsAeroIII = 46338;
        public const uint StraightforwardThunderII = 46339;
        public const uint SidewaysFireII = 46340;
        public const uint NetherworldNear = 46379;
        public const uint NetherworldFar = 46380;
        public const uint WailingWave = 46381;
        public const uint TwistedVision = 48098;
        public const uint PowerGusherHorizontal = 46351;
        public const uint PowerGusherVertical = 46352;
        public const uint CloneSnakingKick = 46353;
        public const uint CloneSnakingKickHit = 48789;
        public const uint PowerGusher = 46358;
    }

    public static class StatusId
    {
        // UNVERIFIED: which Magic Vulnerability Up row an orb applies, and for how long.
        public const ushort MagicVulnerabilityUp = 3516;
        public const ushort BondsAlpha = 4752;
        public const ushort BondsBeta = 4754;
        public static readonly ushort[] InLine = [3004, 3005, 3006, 3451];
        public const ushort MitoticPhase = 4764;
        public const ushort BurstingGrotesquerie = 4761;
        public const ushort RottingFlesh = 4763;
        public const ushort FireResistanceDown = 2937;
        public const ushort DarkResistanceDown = 3323;
        public const ushort MutationAlpha = 4769;
        public const ushort MutationBeta = 4771;
    }
}
