using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.TwilightSabbath;

// M4S Twilight Sabbath, on the round platform Azure Thunder leaves: Wicked Replicas appear on two
// adjacent cardinals, each turned to the half it will cleave, so together they leave one quarter.
// Wicked Fire drops a puddle under everyone as they go. The other two replicas follow, and their
// cleaves land with a Wicked Special through the middle or down both sides.
public sealed class M4sTwilightSabbathScenario : IScenario<M4sTwilightSabbathRolls>
{
    public string Name => "Twilight Sabbath";
    public IPhase Phase => M4sSecondZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sTwilightSabbathAi()];

    public const float ArenaRadius = 15f;
    public const float ReplicaRadius = 10f;
    public const float TwilightAt = 2.00f;
    public const float FirstPairAppears = 9.14f;
    public const float WickedFireAt = 9.17f;
    public const float PuddlesLand = 17.17f;
    public static readonly float[] Cleaves = [16.24f, 24.26f];
    // UNVERIFIED: when the second pair appears.
    public const float SecondPairAppears = 16.60f;
    public const float WickedSpecialAt = 18.28f;
    public const float PuddleRadius = 10f;

    private const float CastShortfall = 0.3f;
    private const float PuddleCast = 4f;
    private const float SparkCast = 1f;
    private const float SpecialLineCast = 6f;

    private SimWorld world = null!;
    private Rolls<M4sTwilightSabbathRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sTwilightSabbathRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sTwilightSabbathRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            world.EnforceArenaBoundary(new CircleArena(ArenaRadius));
            witch = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.WickedThunderSecond,
                NameId: BNpcNameId.WickedThunderSecond,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(new Vector3(0f, 0f, -ArenaRadius), 0f)));
        });
        world.Events.Add(TwilightAt, () => witch?.Cast(ActionId.TwilightSabbath, animationLock: 1.1f));
        world.Events.Add(FirstPairAppears, () => SpawnPair(0));
        world.Events.Add(WickedFireAt, () => witch?.Cast(ActionId.WickedFire, animationLock: 1.1f));
        world.Events.Add(PuddlesLand - PuddleCast + CastShortfall, () =>
        {
            foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList())
                witch?.CastFromHelper(M4sActions.WickedFirePuddle, at: new Placement(member.Position, 0f));
        });
        world.Events.Add(SecondPairAppears, () => SpawnPair(1));
        world.Events.Add(WickedSpecialAt, () => witch?.Cast(rolls.SidesCleaved ? ActionId.WickedSpecialSides : ActionId.WickedSpecialCenter, animationLock: 1.1f));
        world.Events.Add(Cleaves[1] - SpecialLineCast + CastShortfall, () =>
        {
            if (rolls.SidesCleaved)
                foreach (var x in new[] { -12.5f, 12.5f })
                    witch?.CastFromHelper(M4sActions.WickedSpecialSidesLine, at: new Placement(new Vector3(x, 0f, -20f), 0f));
            else
                witch?.CastFromHelper(M4sActions.WickedSpecialCenterLine, at: new Placement(new Vector3(0f, 0f, -20f), 0f));
        });
    }

    public static Vector3 ReplicaAt(Rolls<M4sTwilightSabbathRolls> rolls, int pair, bool clockwise)
    {
        var b = rolls.FirstPair.RadiansFromNorth + (pair == 1 ? MathF.PI : 0f) + (clockwise ? MathF.PI / 4f : -MathF.PI / 4f);
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b)) * ReplicaRadius;
    }

    public static Vector3 CleavedSide(Rolls<M4sTwilightSabbathRolls> rolls, int pair, bool clockwise)
    {
        var facing = -Vector3.Normalize(ReplicaAt(rolls, pair, clockwise));
        var right = new Vector3(-facing.Z, 0f, facing.X);
        return rolls.CleavesRight(pair, clockwise) ? right : -right;
    }

    public static Vector3 SafeQuarter(Rolls<M4sTwilightSabbathRolls> rolls, int pair)
        => Vector3.Normalize(-(CleavedSide(rolls, pair, false) + CleavedSide(rolls, pair, true)));

    private void SpawnPair(int pair)
    {
        foreach (var clockwise in new[] { false, true })
        {
            var side = CleavedSide(rolls, pair, clockwise);
            var replica = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.WickedReplica,
                NameId: BNpcNameId.WickedReplica,
                Level: Level,
                EnemyList: EnemyListMode.Never,
                Placement: new Placement(ReplicaAt(rolls, pair, clockwise), MathF.Atan2(side.X, side.Z))));
            var action = rolls.CleavesRight(pair, clockwise) ? M4sActions.TwilightSidewiseSparkRight : M4sActions.TwilightSidewiseSparkLeft;
            world.Events.Add(Cleaves[pair] - SparkCast + CastShortfall - world.Events.Elapsed, () => replica?.Cast(action));
        }
    }
}
