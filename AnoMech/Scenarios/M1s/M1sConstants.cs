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
    }
}
