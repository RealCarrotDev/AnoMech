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
        public const uint Electromine = 17325;
    }

    public static class BNpcNameId
    {
        public const uint WickedThunder = 13057;
        public const uint WickedThunderSecond = 13058;
        public const uint WickedReplica = 13562;
        public const uint Electromine = 13060;
    }

    public static class StatusId
    {
        public const ushort PhysicalVulnerabilityUp = 4162;
        // UNVERIFIED: which Magic Vulnerability Up row the Bursts apply.
        public const ushort MagicVulnerabilityUp = 3516;
        public const ushort ForkedLightning = 587;
        public const ushort ElectricalCondenser = 3999;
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
}
