namespace AnoMech.Scenarios.M5s;

public static class M5sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: the 8x8 floor's half-width.
    public const float ArenaHalfWidth = 20f;

    public static class BNpcBaseId
    {
        public const uint DancingGreen = 18361;
    }

    public static class BNpcNameId
    {
        public const uint DancingGreen = 13778;
    }

    public static class ActionId
    {
        public const uint FlipToASide = 0xA780;
        public const uint FlipToBSide = 0xA781;
        public const uint PlayASideCast = 0x93C8;
        public const uint PlayBSideCast = 0x93C9;
        public const uint PlayASide = 0xA783;
        public const uint PlayBSide = 0xA784;

        public const uint TwoSnapTwist = 0xA72B;
        public const uint ThreeSnapTwist = 0xA732;
        public const uint FourSnapTwist = 0xA4E0;

        public const uint TwoSnapFirst = 0xA72E;
        public const uint TwoSnapNeedle = 0xA72F;
        public const uint ThreeSnapFirst = 0xA736;
        public const uint ThreeSnapSecond = 0xA737;
        public const uint ThreeSnapNeedle = 0xA738;
        public const uint FourSnapFirst = 0xA73F;
        public const uint FourSnapSecond = 0xA740;
        public const uint FourSnapThird = 0xA741;
        public const uint FourSnapNeedle = 0xA742;
    }
}
