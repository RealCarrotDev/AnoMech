using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.BarbarousBarrage;

// M3S first Barbarous Barrage. While the middle tower throws everyone out, Brute Bomber jumps a few
// yalms off centre and casts Murderous Mist: everyone must land in the quarter behind him.
public sealed class M3sBarbarousBarrageScenario : IScenario<M3sBarbarousBarrageRolls>
{
    public string Name => "Barbarous Barrage into Murderous Mist";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sBarbarousBarrageAi()];

    public const float BarrageAt = 2.00f;
    public const float JumpAt = 16.61f;
    public const float MistAt = 19.24f;
    public const float LandingRadius = 4f;

    private SimWorld world = null!;
    private Rolls<M3sBarbarousBarrageRolls> rolls = null!;
    private SimEnemy? bomber;

    public void Run(SimWorld worldParam, Rolls<M3sBarbarousBarrageRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sBarbarousBarrageRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => bomber = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteBomber,
            NameId: BNpcNameId.BruteBomber,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        M3sBarrage.Schedule(world, () => bomber, BarrageAt, rolls.NorthSouth);
        world.Events.Add(JumpAt, () => bomber?.TeleportTo(Landing(rolls)));
        world.Events.Add(MistAt, () => bomber?.Cast(M3sActions.MurderousMist));
    }

    public void OnActionResolved(ActionResolved resolved) => M3sBarrage.Resolve(world, resolved);

    public static Placement Landing(Rolls<M3sBarbarousBarrageRolls> rolls)
    {
        var b = rolls.LandingBearing;
        var at = new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b)) * LandingRadius;
        return new Placement(at, MathF.PI - rolls.MistBearing);
    }
}
