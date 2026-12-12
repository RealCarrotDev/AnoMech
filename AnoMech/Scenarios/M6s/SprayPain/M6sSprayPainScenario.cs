using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M6s.M6sConstants;

namespace AnoMech.Scenarios.M6s.SprayPain;

// The desert Layer: cacti go off five at a time, a new five every three seconds, each a 10y circle.
public sealed class M6sSprayPainScenario : IScenario<M6sSprayPainRolls>
{
    public string Name => "Spray Pain (desert)";
    public IPhase Phase => M6sZone.SugarRiot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M6sSprayPainAi()];

    public const float FirstWaveStarts = 4.00f;
    public const float WaveEvery = 3.03f;
    public const float WaveCast = 7.0f;

    public static readonly Vector2[][] Waves =
    [
        [new(11f, 16f), new(-16f, 8f), new(-10f, 0f), new(16f, -8f), new(11f, -16f)],
        [new(-16f, 16f), new(0f, 10f), new(0f, 0f), new(-16f, -8f), new(16f, -16f)],
        [new(16f, 16f), new(-7.5f, 7.5f), new(16f, 0f), new(0f, -10f), new(0f, -16f)],
        [new(-11f, 16f), new(7.5f, 7.5f), new(-16f, 0f), new(7.5f, -7.5f), new(-16f, -16f)],
        [new(0f, 16f), new(16f, 8f), new(10f, 0f), new(-7.5f, -7.5f), new(-11f, -16f)],
        [new(16f, 16f), new(-7.5f, 7.5f), new(0f, 0f), new(0f, -10f), new(11f, -16f)],
    ];

    private SimWorld world = null!;
    private SimEnemy? riot;

    public void Run(SimWorld worldParam, Rolls<M6sSprayPainRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M6sSprayPainRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnRiot);
        world.Events.Add(1.00f, () => riot?.Cast(ActionId.DesertLayer));
        for (var i = 0; i < Waves.Length; i++)
        {
            var wave = Waves[i];
            world.Events.Add(FirstWaveStarts + i * WaveEvery, () => Cacti(wave));
        }
    }

    private void SpawnRiot()
    {
        riot = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.SugarRiot,
            NameId: BNpcNameId.SugarRiot,
            Level: Level,
            Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f)));
    }

    private void Cacti(Vector2[] wave)
    {
        foreach (var at in wave)
            riot?.CastFromHelper(M6sActions.SprayPain, at: new Placement(new Vector3(at.X, 0f, at.Y), 0f));
    }
}
