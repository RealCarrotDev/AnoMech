using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;

namespace AnoMech.Scenarios.M3s;

public static class M3sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: the square's half-width; Brute Bomber lands on the wall 15y from the centre.
    public const float ArenaHalfWidth = 15f;

    public static IReadOnlyList<Waymark> Waymarks =>
    [
        new(WaymarkSlot.A,     new Vector3(  0f, 0f, -11f)),
        new(WaymarkSlot.B,     new Vector3( 11f, 0f,   0f)),
        new(WaymarkSlot.C,     new Vector3(  0f, 0f,  11f)),
        new(WaymarkSlot.D,     new Vector3(-11f, 0f,   0f)),
        new(WaymarkSlot.One,   new Vector3(-11f, 0f, -11f)),
        new(WaymarkSlot.Two,   new Vector3( 11f, 0f, -11f)),
        new(WaymarkSlot.Three, new Vector3( 11f, 0f,  11f)),
        new(WaymarkSlot.Four,  new Vector3(-11f, 0f,  11f)),
    ];

    public static class BNpcBaseId
    {
        public const uint BruteBomber = 17094;
        public const uint LitFuse = 17095;
        public const uint BruteDistortion = 17099;
        public const uint SinisterSpark = 17098;
    }

    public static class BNpcNameId
    {
        public const uint BruteBomber = 13356;
        public const uint LitFuse = 13357;
        public const uint BruteDistortion = 13358;
        public const uint SinisterSpark = 13446;
    }

    public static class StatusId
    {
        public const ushort PhysicalVulnerabilityUp = 4162;
        // UNVERIFIED: which of the Magic Vulnerability Up rows the fuse explosions apply.
        public const ushort MagicVulnerabilityUp = 3516;
        public const ushort Bombarium = 4020;
    }

    public static class TetherId
    {
        public const ushort ChainDeathmatch = 274;
        public const ushort FusesOfFury = 275;
    }

    public static class Designations
    {
        public static readonly Designation ChainedToFirstClone = new("chained to the first clone");
        public static readonly Designation ChainedToSecondClone = new("chained to the second clone");
    }

    public static class LockonId
    {
        public const uint KnuckleSandwich = 0x01D3;
    }

    public static class ActionId
    {
        public const uint OctupleLariatOut = 0x93D8;
        public const uint OctupleLariatIn = 0x93D9;
        public const uint QuadrupleLariatOut = 0x93DA;
        public const uint QuadrupleLariatIn = 0x93DB;
        public const uint OctupleBlazingLariat = 0x93DC;
        public const uint QuadrupleBlazingLariat = 0x93DD;
        public const uint OctoboomDive = 0x93DE;
        public const uint QuadroboomDive = 0x93E0;
        public const uint OctoboomDiveboom = 0x93E2;
        public const uint QuadroboomDiveboom = 0x93E3;
        public const uint OctupleLariatCircle = 0x93E8;
        public const uint OctupleLariatDonut = 0x93E9;
        public const uint QuadrupleLariatCircle = 0x93EA;
        public const uint QuadrupleLariatDonut = 0x93EB;
        public const uint OctoboomDiveProximity = 0x93EC;
        public const uint QuadroboomDiveProximity = 0x93F5;

        public const uint FinalFusedown = 0x9406;
        public const uint SelfDestructShort = 0x9401;
        public const uint SelfDestructLong = 0x9402;
        public const uint FuseExplosionShort = 0x9404;
        public const uint FuseExplosionLong = 0x9405;

        public const uint BrutalImpact = 0x9425;
        public const uint BrutalImpactHit = 0x9426;
        public const uint KnuckleSandwich = 0x9423;
        public const uint KnuckleSandwichHit = 0x9424;
        public const uint Teleport = 0x93F4;
        public const uint BarbarousBarrage = 0x93FB;
        public const uint BarrageFourTower = 0x968E;
        public const uint BarrageTwoTower = 0x93FC;
        public const uint BarrageEightTower = 0x968F;
        public const uint BarrageUnmitigated = 0x93FD;
        public const uint MurderousMist = 0x93FE;
        public const uint TagTeam = 0x93E7;
        public const uint ChainDeathmatch = 0x93E5;
        public const uint CloneLariatFirstRight = 0x9B2C;
        public const uint CloneLariatFirstLeft = 0x9B2E;
        public const uint CloneLariatSecondRight = 0x9B30;
        public const uint CloneLariatSecondLeft = 0x9B32;
        public const uint LariatComboFirstRight = 0x9B34;
        public const uint LariatComboFirstLeft = 0x9B35;
        public const uint LariatComboSecondRight = 0x9B36;
        public const uint LariatComboSecondLeft = 0x9B37;
        public const uint PunishingChain = 0x9BCE;
        public const uint FusesOfFury = 0x93FF;
        public const uint FuryMurderousMist = 0x9BD7;
        public const uint FuryCloneLariatFirstRight = 0x9BD8;
        public const uint FuryCloneLariatFirstLeft = 0x9BDA;
        public const uint FuryCloneLariatSecondRight = 0x9BE9;
        public const uint FuryCloneLariatSecondLeft = 0x9BEB;
        public const uint FuryLariatComboFirstRight = 0x9BED;
        public const uint FuryLariatComboFirstLeft = 0x9BEE;
        public const uint FuryLariatComboSecondRight = 0x9BEF;
        public const uint FuryLariatComboSecondLeft = 0x9BF0;
        public const uint FuseOrFoe = 0x9403;
        public const uint InfernalSpinFirstClockwise = 0x941C;
        public const uint InfernalSpinFirstCounterclockwise = 0x941D;
        public const uint InfernalSpinFirst = 0x9BAF;
        public const uint InfernalSpinRest = 0x9BB0;
        public const uint ExplosiveRainCircleOne = 0x9416;
        public const uint ExplosiveRainInnerOne = 0x9417;
        public const uint ExplosiveRainOuterOne = 0x9418;
        public const uint ExplosiveRainCircleTwo = 0x9419;
        public const uint ExplosiveRainInnerTwo = 0x941A;
        public const uint ExplosiveRainOuterTwo = 0x941B;
        public const uint BarrageLariatFirstRightRight = 0x9AE8;
        public const uint BarrageLariatFirstRightLeft = 0x9AE9;
        public const uint BarrageLariatFirstLeftLeft = 0x9AEA;
        public const uint BarrageLariatFirstLeftRight = 0x9AEB;
        public const uint BarrageLariatSecondRight = 0x9AEC;
        public const uint BarrageLariatSecondLeft = 0x9AEE;
        public const uint BarrageLariatComboFirstRight = 0x9AF0;
        public const uint BarrageLariatComboFirstLeft = 0x9AF1;
        public const uint BarrageLariatComboSecondRight = 0x9AF2;
        public const uint BarrageLariatComboSecondLeft = 0x9AF3;
        public const uint Fusefield = 0x93EE;
        public const uint BombarianFlame = 0x93EF;
        public const uint ManaExplosion = 0x93F3;
        public const uint ManaExplosionKill = 0x9A67;
        public const uint Fuseflare = 0x93F2;
        public const uint DopingDraughtTwo = 0x9427;
        public const uint OctoboomBombarianSpecial = 0x9752;
        public const uint QuadroboomBombarianSpecial = 0x940A;
        public const uint SpecialRaidwideOne = 0x940B;
        public const uint SpecialRaidwideSix = 0x9412;
        public const uint SpecialOut = 0x9410;
        public const uint SpecialIn = 0x9411;
        public const uint SpecialMiddle = 0x9413;
        public const uint SpecialKnockback = 0x9414;
        public const uint BombariboomSpread = 0x9753;
        public const uint BombariboomPair = 0x9754;
    }
}
