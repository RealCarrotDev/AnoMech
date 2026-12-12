using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M5s.M5sConstants;
using GetDown = AnoMech.Scenarios.M5s.M5sGetDown;

namespace AnoMech.Scenarios.M5s.ArcadyNightEncore;

// M5S Arcady Night Encore: Get Down! again (see M5sGetDown) without Wavelength, then Let's Dance!
// Remix: the frogs may point any of the four ways, and the sweeps come faster.
public sealed class M5sArcadyNightEncoreScenario : IScenario<M5sArcadyNightEncoreRolls>
{
    public string Name => "Arcady Night Encore and Let's Dance! Remix";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sArcadyNightEncoreAi()];

    public const float CleaveEvery = 1.47f;
    public const int Cleaves = 8;

    public static float Cleave(int k) => GetDown.FirstCleave + k * CleaveEvery;

    private SimWorld world = null!;
    private SimEnemy? dancer;
    private IReadOnlyList<SimEnemy> frogs = [];

    public void Run(SimWorld worldParam, Rolls<M5sArcadyNightEncoreRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sArcadyNightEncoreRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            dancer = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.DancingGreen,
                NameId: BNpcNameId.DancingGreen,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(Vector3.Zero, MathF.PI)));
            frogs = GetDown.SpawnFrogs(world);
        });
        world.Events.Add(GetDown.FeverAt, () => dancer?.Cast(ActionId.ArcadyNightEncore, animationLock: 1.1f));
        GetDown.Schedule(world, () => dancer, rolls.Target);
        for (var k = 0; k < Cleaves; k++)
        {
            var cleave = k;
            var bearing = rolls.CleaveBearing(k);
            world.Events.Add(GetDown.FrogPoints[k], () =>
            {
                if (cleave < frogs.Count) frogs[cleave].Cast(Pointing(bearing), animationLock: 1.1f);
            });
            world.Events.Add(Cleave(k), () => dancer?.CastFromHelper(M5sActions.LetsDanceRemix, at: new Placement(Vector3.Zero, MathF.PI - bearing)));
        }
        world.Events.Add(GetDown.DanceCastAt, () => dancer?.Cast(ActionId.LetsDanceRemix, animationLock: 1.1f));
    }

    private static uint Pointing(float bearing) => (int)MathF.Round(bearing / (MathF.PI / 2f)) switch
    {
        0 or 4 => ActionId.FroggyUp,
        1 => ActionId.FroggyRight,
        2 => ActionId.FroggyDown,
        _ => ActionId.FroggyLeft,
    };
}
