using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;

namespace AnoMech.Scenarios.M2s;

public static class M2sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: the arena's radius.
    public const float ArenaRadius = 20f;

    public static IReadOnlyList<Waymark> Waymarks =>
    [
        new(WaymarkSlot.A,     new Vector3(  0f, 0f, -15f)),
        new(WaymarkSlot.B,     new Vector3( 15f, 0f,   0f)),
        new(WaymarkSlot.C,     new Vector3(  0f, 0f,  15f)),
        new(WaymarkSlot.D,     new Vector3(-15f, 0f,   0f)),
        new(WaymarkSlot.One,   new Vector3(-10.6f, 0f, -10.6f)),
        new(WaymarkSlot.Two,   new Vector3( 10.6f, 0f, -10.6f)),
        new(WaymarkSlot.Three, new Vector3( 10.6f, 0f,  10.6f)),
        new(WaymarkSlot.Four,  new Vector3(-10.6f, 0f,  10.6f)),
    ];

    public static class BNpcBaseId
    {
        public const uint HoneyBLovely = 16941;
    }

    public static class BNpcNameId
    {
        public const uint HoneyBLovely = 12685;
    }

    public static class StatusId
    {
        public const ushort PoisonResistanceDownII = 3935;
    }

    public static class ActionId
    {
        public const uint CallMeHoney = 0x9183;
        public const uint SplashOfVenom = 0x9184;
        public const uint DropOfVenom = 0x9185;
        public const uint HoneyBeeline = 0x9186;
        public const uint TemptingTwist = 0x9187;
        public const uint SplashOfVenomHit = 0x9189;
        public const uint DropOfVenomHit = 0x918A;
        public const uint HoneyBeelineLine = 0x9AC9;
        public const uint TemptingTwistDonut = 0x9ACA;

        public const uint CenterstageCombo = 0x91AC;
        public const uint OuterstageCombo = 0x91AD;
        public const uint ComboDonutStep = 0x91AE;
        public const uint ComboPlusStep = 0x91AF;
        public const uint ComboCircleStep = 0x91B0;
        public const uint LacerationCircle = 0x91B1;
        public const uint LacerationPlus = 0x91B2;
        public const uint LacerationCone = 0x91B3;
        public const uint LacerationDonut = 0x91B4;
    }
}
