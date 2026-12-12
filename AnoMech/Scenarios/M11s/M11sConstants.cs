namespace AnoMech.Scenarios.M11s;

public static class M11sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: the arena's half-width.
    public const float ArenaHalfWidth = 20f;

    public const float LandingRadius = 12f;

    public static class BNpcBaseId
    {
        public const uint Tyrant = 19180;
    }

    public static class BNpcNameId
    {
        public const uint Tyrant = 14305;
    }

    public static class ActionId
    {
        public const uint TrophyWeapons = 0xB416;
        public const uint AssaultEvolved = 0xB417;
        public const uint AxeAssault = 0xB418;
        public const uint ScytheAssault = 0xB419;
        public const uint SwordAssault = 0xB41A;
        public const uint HeavyWeight = 0xB41B;
        public const uint SweepingVictory = 0xB41C;
        public const uint SharpTaste = 0xB41D;
        public const uint AxeDash = 0xB543;
        public const uint ScytheDash = 0xB544;
        public const uint SwordDash = 0xB545;
    }

    public static class StatusId
    {
        public const ushort PhysicalVulnerabilityUp = 4162;
    }
}
