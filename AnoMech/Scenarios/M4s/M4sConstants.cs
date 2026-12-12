namespace AnoMech.Scenarios.M4s;

public static class M4sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: both arenas' sizes; the Burst lines run 17.5y from the centre.
    public const float FirstArenaHalfWidth = 20f;
    public const float SecondArenaRadius = 20f;

    public static class BNpcBaseId
    {
        public const uint WickedThunder = 17322;
        public const uint WickedThunderSecond = 17326;
        public const uint WickedReplica = 17323;
        public const uint SerpentsTongue = 17327;
        public const uint Electromine = 17325;
    }

    public static class BNpcNameId
    {
        public const uint WickedThunder = 13057;
        public const uint WickedThunderSecond = 13058;
        public const uint WickedReplica = 13562;
        public const uint SerpentsTongue = 13061;
        public const uint Electromine = 13060;
    }

    public static class StatusId
    {
        public const ushort PhysicalVulnerabilityUp = 4162;
        // UNVERIFIED: which Magic Vulnerability Up row the Bursts apply.
        public const ushort MagicVulnerabilityUp = 3516;
        public const ushort ForkedLightning = 587;
        public const ushort ElectricalCondenser = 3999;
        public const ushort Positron = 4000;
        public const ushort Negatron = 4001;
        public const ushort RemoteCurrent = 4002;
        public const ushort ProximateCurrent = 4003;
        public const ushort SpinningConductor = 4004;
        public const ushort RoundhouseConductor = 4005;
        public const ushort ColliderConductor = 4006;
        public const ushort MustardBomb = 4007;
        public const ushort MustardBombproof = 4008;
        public const ushort Marker = 2970;
        public const ushort PositronCannon = 0x2F5;
        // UNVERIFIED: the negatron cannon's marker.
        public const ushort NegatronCannon = 0x2F4;
    }

    public static class ActionId
    {
        public const uint ElectropeEdge = 0x95C5;
        public const uint ElectropeEdgeWitchgleam = 0x95C6;
        public const uint Witchgleam = 0x95C7;
        public const uint SymphonyFantastique = 0x95C8;
        public const uint Spark = 0x95C9;
        public const uint SparkTwo = 0x95CA;
        public const uint SidewiseSparkLeft = 0x95EC;
        public const uint SidewiseSparkRight = 0x95ED;
        public const uint FourStar = 0x95D0;
        public const uint EightStar = 0x95D1;

        public const uint CageWitchgleamCast = 0x9785;
        public const uint CageWitchgleam = 0x9786;
        public const uint LightningCage = 0x95CE;
        public const uint LightningCageCell = 0x95CF;
        public const uint SparkII = 0x95CB;
        public const uint SparkIII = 0x95CC;

        public const uint IonCluster = 0x95D4;
        public const uint AimRight = 0x95D2;
        public const uint AimLeft = 0x95D3;
        public const uint StampedingThunder = 0x8D37;
        public const uint StampedingThunderFinish = 0x8E2F;
        public const uint ElectronStreamPositronNorth = 0x95D6;
        public const uint ElectronStreamPositronSouth = 0x95D7;
        public const uint PositronStream = 0x95D8;
        public const uint NegatronStream = 0x95D9;
        public const uint AxeCurrent = 0x95DA;
        public const uint SpinningCurrent = 0x95DB;
        public const uint RoundhouseCurrent = 0x95DC;
        public const uint ColliderCurrent = 0x95DD;

        public const uint ElectropeTransplant = 0x98D3;
        public const uint FulminousField = 0x90FE;
        public const uint FulminousFieldRest = 0x98CD;
        public const uint ConductionPoint = 0x98CE;
        public const uint ForkedFissures = 0x98CF;

        public const uint SabertailFirst = 0x95F5;
        public const uint SabertailRest = 0x95F6;
        public const uint WickedBlaze = 0x95F7;
        public const uint WickedBlazeStack = 0x95F8;
        public const uint WickedSpecialCenter = 0x9610;
        public const uint WickedSpecialCenterLine = 0x9611;
        public const uint WickedSpecialSides = 0x9612;
        public const uint WickedSpecialSidesLine = 0x9613;

        public const uint MustardBomb = 0x961E;
        public const uint MustardBombFirst = 0x961F;
        public const uint KindlingCauldron = 0x9620;
        public const uint MustardBombSecond = 0x9621;

        public const uint AetherialConversionFireWestFirst = 0x9602;
        public const uint AetherialConversionWaterWestFirst = 0x9603;
        public const uint AetherialConversionFireEastFirst = 0x9604;
        public const uint AetherialConversionWaterEastFirst = 0x9605;
        public const uint TailThrustFireWest = 0x9606;
        public const uint TailThrustWaterWest = 0x9607;
        public const uint TailThrustFireEast = 0x9608;
        public const uint TailThrustWaterEast = 0x9609;
        public const uint TailThrustSecondFireWest = 0x960A;
        public const uint TailThrustSecondWaterWest = 0x960B;
        public const uint TailThrustSecondFireEast = 0x960C;
        public const uint TailThrustSecondWaterEast = 0x960D;
        public const uint SwitchOfFlame = 0x960E;
        public const uint SwitchOfTides = 0x960F;

        public const uint TwilightSabbath = 0x9623;
        public const uint WickedFire = 0x9630;
        public const uint WickedFirePuddle = 0x9631;
        public const uint TwilightSidewiseSparkRight = 0x9629;
        public const uint TwilightSidewiseSparkLeft = 0x962A;

        public const uint FlameSlash = 0x9614;
        public const uint FlameSlashLine = 0x9615;
        public const uint RainingSwords = 0x9616;
        public const uint RainingSwordsTower = 0x9617;
        public const uint RainingSwordsUnsoaked = 0x9618;
        public const uint ChainLightning = 0x9619;
        public const uint ChainLightningFirst = 0x961A;
        public const uint ChainLightningRest = 0x961B;

        public const uint SunriseIonCluster = 0x9622;
        public const uint SunriseSabbath = 0x9ABA;
        public const uint SunrisePositronStream = 0x9625;
        public const uint SunriseNegatronStream = 0x9626;
        public const uint SoaringSoulpress = 0x9628;
        public const uint SunrisePositronStreamSecond = 0x9959;
        public const uint SunriseNegatronStreamSecond = 0x995A;
        public const uint SoaringSoulpressSecond = 0x995B;
        public const uint SoaringSoulpressUnsoaked = 0x9981;

        public const uint SwordQuiverNorth = 0x95F9;
        public const uint SwordQuiverCentre = 0x95FA;
        public const uint SwordQuiverSouth = 0x95FB;
        public const uint SwordQuiverHit = 0x95FC;
        public const uint SwordQuiverBurst = 0x9600;
        public const uint SwordQuiverLaceration = 0x9601;

        public const uint WickedBolt = 0x92C2;
        public const uint WickedBoltStack = 0x95EE;

        public const uint BewitchingFlightRight = 0x8DEF;
        public const uint BewitchingFlightLeft = 0x9671;
        public const uint BewitchingFlightLine = 0x95E9;
        public const uint Electray = 0x95EB;
        public const uint ElectrifyingWitchHunt = 0x95E5;
        public const uint ElectrifyingWitchHuntSpread = 0x95E6;
        public const uint ElectrifyingBurst = 0x95EA;
        public const uint ForkedLightning = 0x95E7;
        public const uint WitchHunt = 0x95DE;
        public const uint ElectrifyingWitchHuntBait = 0x95DF;

        public const uint WideningWitchHunt = 0x95E0;
        public const uint NarrowingWitchHunt = 0x95E1;
        public const uint LightningVortexCast = 0x95E2;
        public const uint ThunderingCast = 0x95E3;
        public const uint WitchHuntBait = 0x95E4;
        public const uint LightningVortex = 0x4D11;
        public const uint Thundering = 0x4D12;

        public const uint MidnightSabbath = 0x9AB9;
        public const uint ConcentratedBurst = 0x962B;
        public const uint ScatteredBurst = 0x962C;
        public const uint WickedCannon = 0x9624;
        public const uint ReplicaThundering = 0x9627;
        public const uint WickedSpark = 0x962D;
        public const uint WickedFlare = 0x962E;
    }

    public static class TetherId
    {
        public const ushort MustardBomb = 283;
        public const ushort ChainLightning = 279;
    }
}
