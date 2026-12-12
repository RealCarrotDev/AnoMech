using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M6s.M6sConstants;

namespace AnoMech.Scenarios.M6s.SprayPain;

// The desert's first Layer: cacti go off five at a time, a new five every three seconds, each a 10y
// circle. Sugarscape gave a tank and a DPS a short Heating Up (a 15y explosion around them) and
// another DPS Burning Up (a party stack); they go off soon after the sixth five. The healers' long
// Heating Up waits for the second Layer and is left out.
// UNVERIFIED: the debuffs' timers, counted here from the last cacti as in the log's gap.
public sealed class M6sSprayPainScenario : IScenario<M6sSprayPainRolls>
{
    public string Name => "Desert: Spray Pain, Heating Up and Burning Up";
    public IPhase Phase => M6sZone.SugarRiot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M6sSprayPainAi()];

    public const float FirstWaveStarts = 4.00f;
    public const float WaveEvery = 3.03f;
    public const float WaveCast = 7.0f;
    public const float DebuffsGained = 1.00f;
    public static readonly float LastCacti = FirstWaveStarts + 5 * WaveEvery + WaveCast;
    public static readonly float DebuffsExpire = LastCacti + 4.5f;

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
    private Rolls<M6sSprayPainRolls> rolls = null!;
    private SimEnemy? riot;

    public void Run(SimWorld worldParam, Rolls<M6sSprayPainRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M6sSprayPainRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnRiot);
        world.Events.Add(1.00f, () => riot?.Cast(ActionId.DesertLayer));
        world.Events.Add(DebuffsGained, () =>
        {
            foreach (var role in new[] { rolls.HeatingTank, rolls.HeatingDps })
                world.Party.Get(role)?.AddStatus(StatusId.HeatingUp, DebuffsExpire - DebuffsGained);
            world.Party.Get(rolls.BurningDps)?.AddStatus(StatusId.BurningUp, DebuffsExpire - DebuffsGained);
        });
        for (var i = 0; i < Waves.Length; i++)
        {
            var wave = Waves[i];
            world.Events.Add(FirstWaveStarts + i * WaveEvery, () => Cacti(wave));
        }
        world.Events.Add(DebuffsExpire, () =>
        {
            foreach (var role in new[] { rolls.HeatingTank, rolls.HeatingDps })
                if (world.Party.Get(role) is { } heating && heating.IsAlive())
                    riot?.CastFromHelper(M6sActions.Brulee, heating, at: heating.Placement());
            if (world.Party.Get(rolls.BurningDps) is { } burning && burning.IsAlive())
                riot?.CastFromHelper(M6sActions.CrowdBrulee, burning, at: burning.Placement());
        });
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
