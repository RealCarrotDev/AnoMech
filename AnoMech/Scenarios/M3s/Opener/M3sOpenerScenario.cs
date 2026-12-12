using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.Opener;

// M3S pull: four hits of Brutal Impact, then four of Knuckle Sandwich shared by the tanks.
public sealed class M3sOpenerScenario : IScenario<M3sOpenerRolls>
{
    public string Name => "Brutal Impact / Knuckle Sandwich";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sOpenerAi()];

    public const float ImpactAt = 2.00f;
    public const float SandwichAt = 11.36f;
    public const int Hits = 4;

    private SimWorld world = null!;
    private SimEnemy? bomber;

    public void Run(SimWorld worldParam, Rolls<M3sOpenerRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sOpenerRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => bomber = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteBomber,
            NameId: BNpcNameId.BruteBomber,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        M3sMultiHit.BrutalImpact(world, () => bomber, ImpactAt, Hits);
        M3sMultiHit.KnuckleSandwich(world, () => bomber, SandwichAt, Hits);
    }
}
