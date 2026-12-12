using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;

namespace AnoMech.Scenarios.M2s;

public static class M2sConstants
{
    public const byte Level = 100;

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
        public const ushort PhysicalVulnerabilityUp = 2940;
        public const ushort MagicVulnerabilityUp = 2941;
        public const ushort DamageDown = 2911;
        public const ushort BeelovedVenomAlpha = 3932;
        public const ushort BeelovedVenomBeta = 3933;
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

        public const uint StingingSlash = 0x919B;
        public const uint KillerSting = 0x919C;
        public const uint StingingSlashCone = 0x919D;
        public const uint KillerStingStack = 0x919E;

        public const uint HoneyBLiveFirstBeat = 0x9C24;
        public const uint HoneyBLiveFirstBeatHit = 0x9A7F;
        public const uint HoneyBLiveSecondBeat = 0x9C25;
        public const uint HoneyBLiveSecondBeatHit = 0x9C27;
        public const uint HoneyBLiveThirdBeat = 0x9C26;
        public const uint HoneyBLiveThirdBeatHit = 0x9C28;
        public const uint HoneyBFinale = 0x918F;
        public const uint LoveMeTender = 0x919F;
        public const uint Fracture = 0x91A3;
        public const uint FractureBigBurst = 0x91A4;
        public const uint Loveseeker = 0x9B7D;
        public const uint LoveseekerCircle = 0x9B7E;
        public const uint Heartsick = 0x91A0;
        public const uint Heartsore = 0x91A1;
        public const uint HeartStruck = 0x91A7;
        public const uint SpreadLove = 0x9B08;
        public const uint DropOfLove = 0x9B09;
        public const uint SpreadLoveHit = 0x9B0E;
        public const uint DropOfLoveHit = 0x9B0F;
        public const uint BeatHoneyBeeline = 0x9B0C;
        public const uint BeatTemptingTwist = 0x9B0D;
        public const uint BeatHoneyBeelineLine = 0x9B10;
        public const uint BeatTemptingTwistDonut = 0x9B11;
        public const uint PoisonNPopBurst = 0x91B6;
        public const uint RottenHeart = 0x91AA;
        public const uint RottenHeartHit = 0x91D2;
        public const uint RottenHeartBigBurst = 0x91AB;
        public const uint AlarmPheromones = 0x917D;
        public const uint BlindingLoveCharge = 0x9ACC;
        public const uint BlindingLoveBait = 0x9ACD;
        public const uint PoisonSting = 0x9194;
        public const uint PoisonStingRest = 0x9195;
        public const uint PoisonStingHit = 0x9193;
        public const uint BeeSting = 0x91A8;
        public const uint BeeStingStack = 0x91A9;
    }

    public static class LockonId
    {
        public const uint StingingSlash = 0x01D7;
        public const uint KillerSting = 0x0103;
        public const uint Heartsick = 0x0205;
        public const uint Heartsore = 0x0203;
        public const uint PoisonSting = 0x00EA;
        public const uint BeeSting = 0x00A1;
    }

    public static class TetherId
    {
        public const ushort RottenHeart = 224;
    }
}
