using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.MidnightSabbath;

// Midnight Sabbath: two sets of four Wicked Replicas fire one after the other, cannons a line straight
// across, winged ones a donut round themselves, while Scattered and Concentrated Burst go off with them.
public sealed class M4sMidnightSabbathScenario : IScenario<M4sMidnightSabbathRolls>
{
    public string Name => "Midnight Sabbath";
    public IPhase Phase => M4sSecondZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sMidnightSabbathAi()];

    public const float ReplicaRadius = 15f;
    public const float FirstSetAppears = 5.00f;
    // UNVERIFIED: how long after the first set the second one appears.
    public const float SecondSetAppears = 7.00f;
    public const float FirstSetFires = 16.24f;
    public const float SecondSetFires = 20.24f;

    private static readonly float[] Cardinals = [0f, MathF.PI / 2f, MathF.PI, 3f * MathF.PI / 2f];
    private static readonly float[] Intercardinals = [MathF.PI / 4f, 3f * MathF.PI / 4f, 5f * MathF.PI / 4f, 7f * MathF.PI / 4f];

    private SimWorld world = null!;
    private Rolls<M4sMidnightSabbathRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sMidnightSabbathRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sMidnightSabbathRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnWitch);
        world.Events.Add(2.00f, () => witch?.Cast(ActionId.MidnightSabbath, animationLock: 1.1f));
        world.Events.Add(FirstSetAppears, () => SpawnSet(rolls.CardinalsFirst ? Cardinals : Intercardinals, rolls.FirstSet,
            FirstSetFires - FirstSetAppears));
        world.Events.Add(SecondSetAppears, () => SpawnSet(rolls.CardinalsFirst ? Intercardinals : Cardinals, rolls.SecondSet,
            SecondSetFires - SecondSetAppears));
        world.Events.Add(9.17f, () => witch?.Cast(rolls.FirstBurst.BossCast, animationLock: 1.1f));
        world.Events.Add(FirstSetFires, () => GoOff(rolls.FirstBurst));
        world.Events.Add(SecondSetFires, () => GoOff(rolls.SecondBurst));
    }

    private void SpawnWitch()
    {
        witch = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.WickedThunderSecond,
            NameId: BNpcNameId.WickedThunderSecond,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    // Each replica faces the middle; its one-second cast starts so it lands with its set.
    private void SpawnSet(float[] bearings, ReplicaKind kind, float firesAfter)
    {
        foreach (var bearing in bearings)
        {
            var replica = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.WickedReplica,
                NameId: BNpcNameId.WickedReplica,
                Level: Level,
                EnemyList: EnemyListMode.Never,
                Placement: new Placement(new Vector3(MathF.Sin(bearing), 0f, -MathF.Cos(bearing)) * ReplicaRadius, -bearing)));
            world.Events.Add(firesAfter - 1f, () => replica?.Cast(kind.Hit));
        }
    }

    private void GoOff(Burst burst)
    {
        var roles = burst.OnEveryone ? Enum.GetValues<PartyRole>() : rolls.ConcentratedGroup.Roles;
        foreach (var role in roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                witch?.CastFromHelper(burst.Hit, target, at: target.Placement());
    }
}
