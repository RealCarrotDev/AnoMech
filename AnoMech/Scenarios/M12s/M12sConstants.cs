namespace AnoMech.Scenarios.M12s;

public static class M12sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: the arena's half-width.
    public const float ArenaHalfWidth = 20f;

    public static class BNpcBaseId
    {
        public const uint Lindwurm = 19195;
    }

    public static class BNpcNameId
    {
        public const uint Lindwurm = 14378;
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
    }

    public static class StatusId
    {
        // UNVERIFIED: which Magic Vulnerability Up row an orb applies, and for how long.
        public const ushort MagicVulnerabilityUp = 3516;
    }
}
