namespace AnoMech.Scenarios.M10s;

public static class M10sConstants
{
    public const byte Level = 100;

    // UNVERIFIED: the arena's half-width.
    public const float ArenaHalfWidth = 20f;

    // The content director, for the fire floors' EObj spawns (0x80030000 | InstanceContent 30157).
    public const uint DirectorEventId = 0x800375CD;

    public static class BNpcBaseId
    {
        public const uint RedHot = 19287;
        public const uint DeepBlue = 19288;
        public const uint XtremeAether = 19289;
        public const uint SickSwell = 19290;
        public const uint TheXtremes = 19423;
        public const uint WateryGrave = 19292;
    }

    public static class BNpcNameId
    {
        public const uint RedHot = 14370;
        public const uint DeepBlue = 14369;
        public const uint TheXtremes = 14470;
    }

    public static class ActionId
    {
        public const uint HotImpact = 0xB5B6;
        public const uint AlleyOopInfernoCast = 0xB5C0;
        public const uint AlleyOopInferno = 0xB5C1;
        public const uint PyrotationCast = 0xB5C2;
        public const uint Pyrotation = 0xB5C3;
        public const uint CutbackBlazeCast = 46537;
        public const uint FlameFloaterCast = 46522;
        public const uint InsaneAirRedFirst = 47255;
        public const uint InsaneAirBlueFirst = 47256;
        public const uint InsaneAirRedRest = 47257;
        public const uint InsaneAirBlueRest = 47258;
        public const uint BlastingSnapBoss = 46575;
        public const uint PlungingSnapBoss = 46576;
        public const uint BlastingSnap = 46577;
        public const uint PlungingSnap = 46578;
        public const uint ReEntryBlastBoss = 46579;
        public const uint ReEntryPlungeBoss = 46580;
        public const uint ReEntryBlast = 46581;
        public const uint ReEntryPlunge = 46582;
        public const uint VerticalBlastBoss = 46583;
        public const uint VerticalPlungeBoss = 46584;
        public const uint VerticalBlast = 46585;
        public const uint VerticalPlunge = 46586;
        public const uint FlameFloater1 = 46523;
        public const uint FlameFloater2 = 46524;
        public const uint FlameFloater3 = 46525;
        public const uint FlameFloater4 = 46526;
        public const uint CutbackBlaze = 46538;
        public const uint HotAerialCast = 46532;
        public const uint HotAerial1 = 47390;
        public const uint HotAerial2 = 47391;
        public const uint HotAerial3 = 47392;
        public const uint HotAerial4 = 47393;
        public const uint DeepVarialBoss = 47249;
        public const uint DeepVarial = 46547;
        public const uint AwesomeSplash2 = 46551;
        public const uint AwesomeSlab2 = 46552;
        public const uint SickSwellCast = 46539;
        public const uint SickSwell = 46540;
        public const uint SickestTakeOffCast = 46541;
        public const uint SickestTakeOff = 46542;
        public const uint AwesomeSplash = 46543;
        public const uint AwesomeSlab = 46544;
        public const uint AlleyOopDoubleDipCast = 46557;
        public const uint AlleyOopDoubleDipFirst = 46558;
        public const uint AlleyOopDoubleDipRepeat = 46559;
        public const uint ReverseAlleyOopCast = 46560;
        public const uint ReverseAlleyOopFirst = 46561;
        public const uint ReverseAlleyOopRepeat = 46562;
        public const uint DeepImpactCast = 46519;
        public const uint DeepImpact = 44486;
        public const uint HotImpact2 = 46464;
        public const uint FiresnakingCast = 45953;
        public const uint WatersnakingCast = 45954;
        public const uint DeepAerialBoss = 46563;
        public const uint DeepAerialTower = 46564;
        public const uint XtremeWaveRedFirst = 46533;
        public const uint XtremeWaveBlueFirst = 46534;
        public const uint XtremeWaveRedRest = 46535;
        public const uint XtremeWaveBlueRest = 46536;
        public const uint XtremeWaveRed = 46545;
        public const uint XtremeWaveBlue = 46546;
        public const uint ImpactZone = 46571;
        public const uint FlameFloaterSplitCast = 46548;
        public const uint FlameFloaterSplit = 46527;
        public const uint FreakyPyrotationCast = 46486;
        public const uint FreakyPyrotation = 46487;
        public const uint SteamBurst = 46587;
        public const uint XtremeFiresnakingCast = 46510;
        public const uint XtremeWatersnakingCast = 46511;
        public const uint InsaneAir2RedFirst = 46566;
        public const uint InsaneAir2BlueFirst = 46567;
        public const uint InsaneAir2RedRest = 46568;
        public const uint InsaneAir2BlueRest = 46569;
        public const uint BailoutRed = 46512;
        public const uint BailoutBlue = 46513;
        public const uint DiversDareRed = 46520;
        public const uint DiversDareBlue = 46521;
        public const uint XtremeSpectacularRed = 46553;
        public const uint XtremeSpectacularBlue = 46554;
        public const uint XtremeSpectacularProximity = 46500;
        public const uint XtremeSpectacularRepeat = 46556;
        public const uint XtremeSpectacularFinal = 47050;
        public const uint EpicBrotherhoodRed = 46458;
        public const uint EpicBrotherhoodBlue = 46459;
        public const uint HotAerialJump = 47389;
        public const uint JumpRed = 46456;
        public const uint JumpBlue = 46457;
        public const uint ScathingSteam = 44487;
    }

    public static class StatusId
    {
        public const ushort MagicVulnerabilityUp = 2941;
        public const ushort FireResistanceDownII = 2937;
        public const ushort FirstInLine = 3004;
        public const ushort SecondInLine = 3005;
        public const ushort ThirdInLine = 3006;
        public const ushort FourthInLine = 3451;
        // Deep Blue's orbs: its param picks how many circle him.
        public const ushort Orbs = 2056;
        public const ushort DirectionalDisregard = 3808;
        public const ushort BrotherlyLove = 4972;
        public const ushort Stun = 2656;
        public const ushort Firesnaking = 4974;
        public const ushort Watersnaking = 4975;
        public const ushort WateryGrave = 4829;
        public const ushort XtremeFiresnaking = 4827;
        public const ushort XtremeWatersnaking = 4828;
    }

    public static class OrbParam
    {
        public const ushort HealerStacks = 0x3ED;
        public const ushort Spreads = 0x3EE;
        public const ushort WaterStack = 0x3EF;
        public const ushort WaterSpreads = 0x3F0;
    }

    // Headmarker icons, as VBM and cactbot log them.
    public static class IconId
    {
        public const uint SharedTankbuster = 259;
        public const uint BubbleTetherBlue = 635;
        public const uint BubbleTetherRed = 636;
        public const uint FreakyPyrotation = 659;
        public const uint FireSpread = 660;
        public const uint Pyrotation = 666;
    }

    public static class TetherId
    {
        public const ushort Stretched = 17;
        public const ushort Unstretched = 57;
        public const ushort SickSwell = 372;
        public const ushort FlameFloaterShort = 378;
        public const ushort FlameFloaterLong = 379;
    }

    // The fire floors (and their shapes, from VBM).
    public static class EObjId
    {
        public const uint FlameLine = 2015024;     // 60 long, 8 wide
        public const uint FlamePuddle5 = 2015025;  // 5y circle
        public const uint FlamePuddle6 = 2015026;  // 6y circle
        public const uint CutbackBlaze = 2015027;  // 330° cone
        public const uint FlameCone = 2015182;     // 45° cone
    }

    // Deep Blue's orbs on a Sick Swell wave: MapEffect slot 2 is the north wave, 4 the south.
    public static class MapEffect
    {
        public const byte NorthWave = 2;
        public const byte SouthWave = 4;
        public const uint WaveStack = 0x00800040;
        public const uint WaveSpreads = 0x08000400;

        // Insane Air's surfboards: slots 0x0E-0x16 run row by row from the north-west board, 13y apart.
        public const byte FirstBoard = 0x0E;
        public const uint BlueSpreadBoard = 0x00020001;
        public const uint BlueStackBoard = 0x00200010;
        public const uint BlueBusterBoard = 0x00800040;
        public const uint RedSpreadBoard = 0x02000100;
        public const uint RedStackBoard = 0x08000400;
        public const uint RedBusterBoard = 0x20001000;
        // UNVERIFIED: never seen in a log; the one bit pair the lit states leave unused.
        public const uint BoardOff = 0x00080004;
    }
}
