using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Scenarios;
using AnoMech.Scenarios.Dsr.P3Nidhogg;
using AnoMech.Scenarios.Dsr.P5DeathOfTheHeavens;
using AnoMech.Scenarios.Dsr.P5WrathOfTheHeavens;
using AnoMech.Scenarios.Dsr.P6WrothFlames;
using AnoMech.Scenarios.Dsr.P7ExaflaresEdge;
using AnoMech.Scenarios.Fru.P2DiamondDust;
using AnoMech.Scenarios.M1s.LeapingShades;
using AnoMech.Scenarios.M1s.Mouser;
using AnoMech.Scenarios.M1s.PredaceousPounce;
using AnoMech.Scenarios.M1s.QuadrupleCrossing;
using AnoMech.Scenarios.M1s.RainingCats;
using AnoMech.Scenarios.M1s.Soulshade;
using AnoMech.Scenarios.M2s.FirstBeat;
using AnoMech.Scenarios.M2s.SecondBeat;
using AnoMech.Scenarios.M2s.ThirdBeat;
using AnoMech.Scenarios.M2s.PoisonSting;
using AnoMech.Scenarios.M2s.BlindingLove;
using AnoMech.Scenarios.M2s.RottenHeart;
using AnoMech.Scenarios.M2s.StageCombo;
using AnoMech.Scenarios.M2s.Venom;
using AnoMech.Scenarios.M3s.Fusedown;
using AnoMech.Scenarios.M3s.LariatDive;
using AnoMech.Scenarios.M3s.Opener;
using AnoMech.Scenarios.M3s.BarbarousBarrage;
using AnoMech.Scenarios.M3s.TagTeam;
using AnoMech.Scenarios.M3s.Fusefield;
using AnoMech.Scenarios.M3s.BombarianSpecial;
using AnoMech.Scenarios.M3s.FusesOfFury;
using AnoMech.Scenarios.M3s.FuseOrFoe;
using AnoMech.Scenarios.M3s.BarbarousBarrageTwo;
using AnoMech.Scenarios.M4s.BewitchingFlight;
using AnoMech.Scenarios.M4s.ElectropeEdge;
using AnoMech.Scenarios.M4s.LightningCage;
using AnoMech.Scenarios.M4s.ElectropeTransplant;
using AnoMech.Scenarios.M4s.AetherialConversion;
using AnoMech.Scenarios.M4s.FlameSlash;
using AnoMech.Scenarios.M4s.IonCluster;
using AnoMech.Scenarios.M4s.MustardBomb;
using AnoMech.Scenarios.M4s.Sabertail;
using AnoMech.Scenarios.M4s.SunriseSabbath;
using AnoMech.Scenarios.M4s.SwordQuiver;
using AnoMech.Scenarios.M4s.WickedBolt;
using AnoMech.Scenarios.M4s.TwilightSabbath;
using AnoMech.Scenarios.M4s.MidnightSabbath;
using AnoMech.Scenarios.M4s.WitchHunt;
using AnoMech.Scenarios.M5s.SnapTwist;
using AnoMech.Scenarios.M5s.DiscoInfernal;
using AnoMech.Scenarios.M5s.DeepCut;
using AnoMech.Scenarios.M5s.ArcadyNightFever;
using AnoMech.Scenarios.M5s.ArcadyNightEncore;
using AnoMech.Scenarios.M5s.RideTheWaves;
using AnoMech.Scenarios.M5s.Moonburn;
using AnoMech.Scenarios.M5s.BackUpDance;
using AnoMech.Scenarios.M5s.Hustle;
using AnoMech.Scenarios.M5s.FinalFloor;
using AnoMech.Scenarios.M6s.SprayPain;
using AnoMech.Scenarios.M6s.ColorRiot;
using AnoMech.Scenarios.M6s.Wingmark;
using AnoMech.Scenarios.M6s.Quicksand;
using AnoMech.Scenarios.M6s.River;
using AnoMech.Scenarios.M7s.Stoneringer;
using AnoMech.Scenarios.M7s.SinisterSeeds;
using AnoMech.Scenarios.M7s.PulpSmash;
using AnoMech.Scenarios.M7s.Stoneringers;
using AnoMech.Scenarios.M8s.Reign;
using AnoMech.Scenarios.M8s.Fangs;
using AnoMech.Scenarios.M8s.Titans;
using AnoMech.Scenarios.M9s.Aetherletting;
using AnoMech.Scenarios.M9s.Coffinmaker;
using AnoMech.Scenarios.M9s.HalfMoon;
using AnoMech.Scenarios.M9s.UndeadDeathmatch;
using AnoMech.Scenarios.M10s.Cutback;
using AnoMech.Scenarios.M10s.FlameFloater;
using AnoMech.Scenarios.M10s.DeepBlue;
using AnoMech.Scenarios.M10s.DeepVarial;
using AnoMech.Scenarios.M10s.HotAerial;
using AnoMech.Scenarios.M10s.InsaneAir;
using AnoMech.Scenarios.M10s.Opener;
using AnoMech.Scenarios.M10s.Snaking;
using AnoMech.Scenarios.M10s.WateryGrave;
using AnoMech.Scenarios.M10s.ArenaSplit;
using AnoMech.Scenarios.M10s.InsaneAir2;
using AnoMech.Scenarios.M10s.Finale;
using AnoMech.Scenarios.M10s.XtremeSpectacular;
using AnoMech.Scenarios.M11s.ArcadionAvalanche;
using AnoMech.Scenarios.M11s.AssaultApex;
using AnoMech.Scenarios.M11s.DanceOfDomination;
using AnoMech.Scenarios.M11s.EclipticStampede;
using AnoMech.Scenarios.M11s.Flatliner;
using AnoMech.Scenarios.M11s.GreatWallOfFire;
using AnoMech.Scenarios.M11s.HeartbreakKick;
using AnoMech.Scenarios.M11s.Meteorain;
using AnoMech.Scenarios.M11s.AssaultEvolved;
using AnoMech.Scenarios.M11s.OrbitalOmen;
using AnoMech.Scenarios.M11s.PowerfulGust;
using AnoMech.Scenarios.M11s.RawSteel;
using AnoMech.Scenarios.M11s.VoidStardust;
using AnoMech.Scenarios.M12s.Act1;
using AnoMech.Scenarios.M12s.MortalSlayer;
using AnoMech.Scenarios.M12s.Netherwrath;
using AnoMech.Scenarios.M12s.Act2;
using AnoMech.Scenarios.M12s.Act3;
using AnoMech.Scenarios.M12s.BloodMana;
using AnoMech.Scenarios.M12s.IdyllicDream;
using AnoMech.Scenarios.M12s.CurtainCall;
using AnoMech.Scenarios.M12s.LindwurmII;
using AnoMech.Scenarios.M12s.PhagocyteSpotlight;
using AnoMech.Scenarios.M12s.Replication1;
using AnoMech.Scenarios.M12s.Replication2;
using AnoMech.Scenarios.M12s.Slaughtershed;
using AnoMech.Scenarios.Fru.P2LightRampant;
using AnoMech.Scenarios.Fru.P3Apocalypse;
using AnoMech.Scenarios.Fru.P3UltimateRelativity;
using AnoMech.Scenarios.Fru.P4CrystallizeTime;
using AnoMech.Scenarios.Fru.P4DarklitDragonsong;
using AnoMech.Scenarios.Fru.P5FulgentBlade;
using AnoMech.Scenarios.Fru.P5ParadiseRegained;
using AnoMech.Scenarios.Top.P2PartySynergy;
using AnoMech.Scenarios.Top.P5Delta;
using AnoMech.Scenarios.Top.P5Omega;
using AnoMech.Scenarios.Top.P5Sigma;
using AnoMech.Scenarios.Tea.I1LimitCut;
using AnoMech.Scenarios.Tea.P3Wormhole;
using AnoMech.Scenarios.Top.P6WaveCannon2;
using AnoMech.Scenarios.Ucob.P5Exaflares;
using AnoMech.Scenarios.Umad;
using AnoMech.Scenarios.Umad.P1TeleTrouncing;
using AnoMech.Scenarios.Umad.P2Forsaken;
using AnoMech.Scenarios.Umad.P3BlackHole;
using AnoMech.Scenarios.Umad.P3LimitCut;
using AnoMech.Scenarios.Umad.P4KefkaSays;
using AnoMech.Scenarios.Umad.P5Celestriad;
using AnoMech.Scenarios.Umad.P5Exaflares;
using AnoMech.Scenarios.Umad.P5Flood;
using AnoMech.Scenarios.Uwu.P3TitanGaols;
using AnoMech.Scenarios.Uwu.UltimateAnnihilation;
using AnoMech.Scenarios.Uwu.UltimatePredation;
using AnoMech.Scenarios.Uwu.UltimateSuppression;

namespace AnoMech.Scenarios;

// Every runnable scenario, in menu order, plus the zone -> phase -> scenario tree derived from it in
// first-appearance order. Fresh instances per Create: a scenario holds its run state.
public sealed class ScenarioCatalog
{
    public IReadOnlyList<IScenario> Scenarios { get; }
    public IReadOnlyList<IZone> Zones { get; }
    private readonly Dictionary<IZone, IReadOnlyList<IPhase>> phasesByZone;
    private readonly Dictionary<IPhase, IReadOnlyList<IScenario>> scenariosByPhase;

    private ScenarioCatalog(IReadOnlyList<IScenario> scenarios)
    {
        Scenarios = scenarios;
        var zones = new List<IZone>();
        var phases = new Dictionary<IZone, List<IPhase>>();
        var byPhase = new Dictionary<IPhase, List<IScenario>>();
        foreach (var scenario in scenarios)
        {
            var phase = scenario.Phase;
            var zone = phase.Zone;
            if (!phases.TryGetValue(zone, out var zonePhases))
            {
                zonePhases = [];
                phases[zone] = zonePhases;
                zones.Add(zone);
            }
            if (!zonePhases.Contains(phase)) zonePhases.Add(phase);
            if (!byPhase.TryGetValue(phase, out var phaseScenarios))
            {
                phaseScenarios = [];
                byPhase[phase] = phaseScenarios;
            }
            phaseScenarios.Add(scenario);
        }
        Zones = zones;
        phasesByZone = phases.ToDictionary(kv => kv.Key, IReadOnlyList<IPhase> (kv) => kv.Value);
        scenariosByPhase = byPhase.ToDictionary(kv => kv.Key, IReadOnlyList<IScenario> (kv) => kv.Value);
    }

    public IReadOnlyList<IPhase> PhasesOf(IZone zone) => phasesByZone[zone];
    public IReadOnlyList<IScenario> ScenariosOf(IPhase phase) => scenariosByPhase[phase];

    public static ScenarioCatalog Create() => new(
    [
        new UmadP1TeleTrouncingScenario(),
        new UmadP2ForsakenScenario(),
        new UmadP3LimitCutScenario(),
        new UmadP3BlackHoleScenario(),
        new UmadP4KefkaSaysScenario(),
        new UmadP5FloodScenario(),
        new UmadP5CelestriadScenario(),
        new UmadP5ExaflaresScenario(),
        new UmadP5ForsakenNull(),
        new FruP2DiamondDustScenario(),
        new FruP2LightRampantScenario(),
        new FruP3UltimateRelativityScenario(),
        new FruP3ApocalypseScenario(),
        new FruP4DarklitDragonsongScenario(),
        new FruP4CrystallizeTimeScenario(),
        new FruP5FulgentBladeScenario(),
        new FruP5ParadiseRegainedScenario(),
        new TopP2PartySynergyScenario(),
        new TopP5DeltaScenario(),
        new TopP5SigmaScenario(),
        new TopP5OmegaScenario(),
        new TopP6WaveCannon2Scenario(),
        new DsrP3NidhoggScenario(),
        new DsrP5WrathOfTheHeavensScenario(),
        new DsrP5DeathOfTheHeavensScenario(),
        new DsrP6WrothFlamesScenario(),
        new DsrP7ExaflaresEdgeScenario(),
        new TeaI1LimitCutScenario(),
        new TeaP3WormholeScenario(),
        new UwuP3TitanGaolsScenario(),
        new UltimatePredationScenario(),
        new UltimateAnnihilationScenario(),
        new UltimateSuppressionScenario(),
        new UcobP5ExaflaresScenario(),
        new M1sQuadrupleCrossingScenario(),
        new M1sSoulshadeScenario(),
        new M1sLeapingShadesScenario(),
        new M1sMouserScenario(),
        new M1sMouserTwoScenario(),
        new M1sRainingCatsScenario(),
        new M1sPredaceousPounceScenario(),
        new M2sVenomScenario(),
        new M2sStageComboScenario(),
        new M2sFirstBeatScenario(),
        new M2sBlindingLoveScenario(),
        new M2sSecondBeatScenario(),
        new M2sPoisonStingScenario(),
        new M2sThirdBeatScenario(),
        new M2sRottenHeartScenario(),
        new M3sOpenerScenario(),
        new M3sLariatDiveScenario(),
        new M3sBarbarousBarrageScenario(),
        new M3sTagTeamScenario(),
        new M3sFusedownScenario(),
        new M3sFusefieldScenario(),
        new M3sBombarianSpecialScenario(),
        new M3sFusesOfFuryScenario(),
        new M3sFuseOrFoeScenario(),
        new M3sBarbarousBarrageTwoScenario(),
        new M4sBewitchingFlightScenario(),
        new M4sWitchHuntScenario(),
        new M4sElectropeEdgeScenario(),
        new M4sLightningCageScenario(),
        new M4sIonClusterScenario(),
        new M4sElectropeTransplantScenario(),
        new M4sSabertailScenario(),
        new M4sMustardBombScenario(),
        new M4sAetherialConversionScenario(),
        new M4sTwilightSabbathScenario(),
        new M4sFlameSlashScenario(),
        new M4sSunriseSabbathScenario(),
        new M4sSwordQuiverScenario(),
        new M4sWickedBoltScenario(),
        new M4sMidnightSabbathScenario(),
        new M5sDeepCutScenario(),
        new M5sSnapTwistScenario(),
        new M5sDiscoInfernalScenario(),
        new M5sArcadyNightFeverScenario(),
        new M5sRideTheWavesScenario(),
        new M5sMoonburnScenario(),
        new M5sBackUpDanceScenario(),
        new M5sHustleScenario(),
        new M5sFinalFloorScenario(),
        new M5sArcadyNightEncoreScenario(),
        new M6sColorRiotScenario(),
        new M6sWingmarkScenario(),
        new M6sSprayPainScenario(),
        new M6sQuicksandScenario(),
        new M6sRiverScenario(),
        new M7sStoneringerScenario(),
        new M7sSinisterSeedsScenario(),
        new M7sPulpSmashScenario(),
        new M7sStoneringersScenario(),
        new M8sReignScenario(),
        new M8sFangsScenario(),
        new M8sTitansScenario(),
        new M9sHalfMoonScenario(),
        new M9sAetherlettingScenario(),
        new M9sUndeadDeathmatchScenario(),
        new M9sCoffinmakerScenario(),
        new M10sOpenerScenario(),
        new M10sFlameFloaterScenario(),
        new M10sCutbackScenario(),
        new M10sDeepBlueScenario(),
        new M10sXtremeSpectacularScenario(),
        new M10sInsaneAirScenario(),
        new M10sSnakingScenario(),
        new M10sDeepVarialScenario(),
        new M10sHotAerialScenario(),
        new M10sWateryGraveScenario(),
        new M10sArenaSplitScenario(),
        new M10sInsaneAir2Scenario(),
        new M10sFinaleScenario(),
        new M11sAssaultEvolvedScenario(),
        new M11sAssaultApexScenario(),
        new M11sDanceOfDominationScenario(),
        new M11sGreatWallOfFireScenario(),
        new M11sMeteorainScenario(),
        new M11sHeartbreakKickScenario(),
        new M11sFlatlinerScenario(),
        new M11sArcadionAvalancheScenario(),
        new M11sEclipticStampedeScenario(),
        new M11sRawSteelScenario(),
        new M11sVoidStardustScenario(),
        new M11sOrbitalOmenScenario(),
        new M11sPowerfulGustScenario(),
        new M12sMortalSlayerScenario(),
        new M12sPhagocyteSpotlightScenario(),
        new M12sAct1Scenario(),
        new M12sAct2Scenario(),
        new M12sAct3Scenario(),
        new M12sCurtainCallScenario(),
        new M12sSlaughtershedScenario(),
        new M12sReplication1Scenario(),
        new M12sReplication2Scenario(),
        new M12sLindwurmIIScenario(),
        new M12sBloodManaScenario(),
        new M12sIdyllicDreamScenario(),
        new M12sNetherwrathScenario(),
    ]);
}
