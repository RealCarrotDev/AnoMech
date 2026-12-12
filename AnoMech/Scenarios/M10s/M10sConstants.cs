namespace AnoMech.Scenarios.M10s;

public static class M10sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: the arena's half-width.
    public const float ArenaHalfWidth = 20f;

    public static class BNpcBaseId
    {
        public const uint RedHot = 19287;
    }

    public static class BNpcNameId
    {
        public const uint RedHot = 14370;
    }

    public static class ActionId
    {
        public const uint HotImpact = 0xB5B6;
        public const uint AlleyOopInfernoCast = 0xB5C0;
        public const uint AlleyOopInferno = 0xB5C1;
        public const uint PyrotationCast = 0xB5C2;
        public const uint Pyrotation = 0xB5C3;
    }

    public static class StatusId
    {
        // UNVERIFIED: which Magic Vulnerability Up row the spread applies.
        public const ushort MagicVulnerabilityUp = 3516;
    }
}
