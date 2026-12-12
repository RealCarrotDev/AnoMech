using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;

namespace AnoMech.Scenarios.M1s;

public static class M1sConstants
{
    public const byte Level = 100;

    // The MapEffect slot of each tile is its index.
    public static readonly TileGrid Floor = new(4, 4, 10f);

    public static IReadOnlyList<Waymark> Waymarks =>
    [
        new(WaymarkSlot.A,     new Vector3(  0f, 0f, -15f)),
        new(WaymarkSlot.B,     new Vector3( 15f, 0f,   0f)),
        new(WaymarkSlot.C,     new Vector3(  0f, 0f,  15f)),
        new(WaymarkSlot.D,     new Vector3(-15f, 0f,   0f)),
        new(WaymarkSlot.One,   new Vector3(-15f, 0f, -15f)),
        new(WaymarkSlot.Two,   new Vector3( 15f, 0f, -15f)),
        new(WaymarkSlot.Three, new Vector3( 15f, 0f,  15f)),
        new(WaymarkSlot.Four,  new Vector3(-15f, 0f,  15f)),
    ];

    // Mouser's tile sequence, one wave a second, before mirroring east-west. Every tile is hit once
    // in the first waves; the second hits break all but the four alternating middle tiles.
    public static readonly IReadOnlyList<IReadOnlyList<int>> MouserWaves =
    [
        [0x0C, 0x0A, 0x01],
        [0x0D, 0x07, 0x00],
        [0x0F, 0x08, 0x06],
        [0x0B, 0x05, 0x03],
        [0x0E, 0x09, 0x02],
        [0x0F, 0x04, 0x01],
        [0x0C, 0x05, 0x03],
        [0x0E, 0x08, 0x00],
        [0x0A, 0x02],
        [0x0D, 0x07],
    ];

    // Predaceous Pounce: Copy Cat starts at the north edge and lands six times. UNVERIFIED: whether
    // there are paths beyond these two.
    public static readonly Vector2 PounceStart = new(0f, -20f);

    public static readonly Vector2[] PouncePathA =
        [new(15f, -5f), new(-12.5f, 3.5f), new(-15f, -15f), new(3.5f, -3f), new(5f, 15f), new(5f, -15f)];

    public static readonly Vector2[] PouncePathB =
        [new(15f, -15f), new(-12.5f, -3.5f), new(15f, 15f), new(3.5f, 3f), new(-15f, 15f), new(-15f, -15f)];

    // The middle rows, which rebuild as soon as Mouser breaks them.
    public static bool IsMiddleRow(int tile) => Floor.Row(tile) is 1 or 2;

    public static class BNpcBaseId
    {
        public const uint BlackCat = 17193;
        public const uint CopyCat = 17194;
        public const uint Soulshade = 17196;
    }

    public static class BNpcNameId
    {
        public const uint BlackCat = 12686;
        public const uint CopyCat = 13071;
        public const uint Soulshade = 13072;
    }

    public static class StatusId
    {
        public const ushort SlashingResistanceDown = 3130;
    }

    public static class LockonId
    {
        public const uint Pawprint = 0x021A;
        public const uint GrimalkinGale = 0x0178;
        public const uint Nailchipper = 0x00F4;
    }

    public static class TetherId
    {
        public const ushort Soulshade = 102;
        public const ushort RainingCats = 89;
    }

    public static class TileEffect
    {
        public const uint Cracked = 0x00020001;
        public const uint Refreshing = 0x00800004;
        public const uint Broken = 0x00200010;
        public const uint QuickRebuild = 0x00080004;
        public const uint Rebuilding = 0x01000004;
    }

    public static class ActionId
    {
        public const uint Mouser = 0x9441;
        public const uint MouserEnd = 0x9442;
        public const uint MouserFirstTelegraph = 0x9443;
        public const uint MouserSecondTelegraph = 0x996C;
        public const uint MouserHit = 0x94A6;
        public const uint Copycat = 0x9445;
        public const uint ElevateAndEviscerateLaunch = 0x9446;
        public const uint ElevateAndEviscerateLaunchHit = 0x9447;
        public const uint ElevateAndEviscerateSmash = 0x9448;
        public const uint ElevateAndEviscerateSmashHit = 0x9449;
        public const uint CloneShockwave = 0x944A;
        public const uint Shockwave = 0x944B;
        public const uint ShockwaveKnockback = 0x944C;
        public const uint ImpactLaunch = 0x9953;
        public const uint ImpactSmash = 0x9954;
        public const uint GrimalkinGale = 0x9B84;

        public const uint QuadrupleCrossing = 0x943C;
        public const uint QuadrupleCrossingSecond = 0x943D;
        public const uint QuadrupleCrossingThird = 0x943E;
        public const uint QuadrupleCrossingCone = 0x943F;
        public const uint QuadrupleCrossingLateCone = 0x9440;

        public const uint NineLives = 0x9461;
        public const uint Soulshade = 0x9462;
        public const uint OneTwoPawRightLeft = 0x9436;
        public const uint OneTwoPawRightFirst = 0x9437;
        public const uint OneTwoPawLeftSecond = 0x9438;
        public const uint OneTwoPawLeftRight = 0x9439;
        public const uint OneTwoPawRightSecond = 0x943A;
        public const uint OneTwoPawLeftFirst = 0x943B;
        public const uint SoulshadeOneTwoPawRightLeft = 0x9464;
        public const uint SoulshadeOneTwoPawRightFirst = 0x9465;
        public const uint SoulshadeOneTwoPawLeftSecond = 0x9466;
        public const uint SoulshadeOneTwoPawLeftRight = 0x9467;
        public const uint SoulshadeOneTwoPawRightSecond = 0x9468;
        public const uint SoulshadeOneTwoPawLeftFirst = 0x9469;
        public const uint QuadrupleSwipe = 0x945D;
        public const uint QuadrupleSwipeStack = 0x945E;
        public const uint DoubleSwipe = 0x945F;
        public const uint DoubleSwipeStack = 0x9460;
        public const uint SoulshadeActivate = 0x9463;
        public const uint ShadeQuadrupleSwipe = 0x947F;
        public const uint ShadeQuadrupleSwipeStack = 0x9480;
        public const uint ShadeDoubleSwipe = 0x9481;
        public const uint ShadeDoubleSwipeStack = 0x9482;

        public const uint LeapingQuadrupleCrossingLeft = 0x9457;
        public const uint LeapingQuadrupleCrossingRight = 0x982F;
        public const uint LeapingQuadrupleCrossingJump = 0x9458;
        public const uint LeapingQuadrupleCrossingSecond = 0x9459;
        public const uint LeapingQuadrupleCrossingThird = 0x945A;
        public const uint LeapingQuadrupleCrossingCone = 0x945B;
        public const uint LeapingQuadrupleCrossingLateCone = 0x945C;
        public const uint ShadeLeapingQuadrupleCrossingLeft = 0x9479;
        public const uint ShadeLeapingQuadrupleCrossingRight = 0x9853;
        public const uint ShadeLeapingQuadrupleCrossingCone = 0x947D;
        public const uint ShadeLeapingQuadrupleCrossingLateCone = 0x947E;

        // Leaping One-two Paw: the leap side, then the side of the first cleave.
        public const uint LeapingOneTwoPawLeftRight = 0x944D;
        public const uint LeapingOneTwoPawLeftLeft = 0x944E;
        public const uint LeapingOneTwoPawRightRight = 0x944F;
        public const uint LeapingOneTwoPawRightLeft = 0x9450;
        public const uint LeapingOneTwoPawCleaveRightFirst = 0x9452;
        public const uint LeapingOneTwoPawCleaveLeftSecond = 0x9453;
        public const uint LeapingOneTwoPawCleaveRightSecond = 0x9455;
        public const uint LeapingOneTwoPawCleaveLeftFirst = 0x9456;
        public const uint ShadeLeapingOneTwoPawLeftRight = 0x946F;
        public const uint ShadeLeapingOneTwoPawLeftLeft = 0x9470;
        public const uint ShadeLeapingOneTwoPawRightRight = 0x9471;
        public const uint ShadeLeapingOneTwoPawRightLeft = 0x9472;
        public const uint ShadeLeapingOneTwoPawCleaveRightFirst = 0x9474;
        public const uint ShadeLeapingOneTwoPawCleaveLeftSecond = 0x9475;
        public const uint ShadeLeapingOneTwoPawCleaveRightSecond = 0x9477;
        public const uint ShadeLeapingOneTwoPawCleaveLeftFirst = 0x9478;

        public const uint TempestuousTear = 0x9483;
        public const uint TempestuousTearLine = 0x9484;
        public const uint Nailchipper = 0x9485;
        public const uint NailchipperSpread = 0x9486;

        public const uint Overshadow = 0x9497;
        public const uint OvershadowLine = 0x9498;
        public const uint SplinteringNails = 0x9499;
        public const uint SplinteringNailsCone = 0x949A;

        public const uint RainingCatsFirst = 0x9ABB;
        public const uint RainingCatsMiddle = 0x9ABC;
        public const uint RainingCatsLast = 0x9ABD;
        public const uint RainingCatsCone = 0x949D;
        public const uint RainingCatsStack = 0x949F;

        public const uint PredaceousPounce = 0x9AD3;
        public const uint PredaceousPounceFirstCharge = 0x9B18;
        public const uint PredaceousPounceFirstImpact = 0x9B1D;
        public const uint PredaceousPounceCharge = 0x9966;
        public const uint PredaceousPounceImpact = 0x9489;
    }
}
