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
        public const uint SnakingKick = 46375;
        public const uint DoubleSobatCast = 46368;
        public const uint DoubleSobatBuster = 46369;
        public const uint DoubleSobatRepeat = 46373;
        public const uint EsotericFinisher = 46374;
        public const uint NetherwrathNear = 46382;
        public const uint NetherwrathFar = 46383;
        public const uint TimelessSpite = 46384;
    }

    public static class StatusId
    {
        // UNVERIFIED: which Magic Vulnerability Up row an orb applies, and for how long.
        public const ushort MagicVulnerabilityUp = 3516;
    }
}
