using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.Fusedown;

// Final Fusedown: eight Lit Fuses self-destruct, the short ones first, and each player's own fuse goes
// off with the bombs of its length. Retail shows a player's fuse length only on the character model,
// which the sim doesn't draw: the "Short fuses on" roll says whose is short.
public sealed class M3sFusedownScenario : IScenario<M3sFusedownRolls>
{
    public string Name => "Final Fusedown";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sFusedownAi()];

    public const float BombsAppear = 6.00f;
    public const float ShortGoesOff = 18.20f;
    public const float LongGoesOff = 23.20f;

    // UNVERIFIED: where the bombs sit; the cardinal four nearer the middle than the intercardinal four.
    public static readonly Vector3[] LongBombsNortheast =
        [new(0f, 0f, -10f), new(10f, 0f, -10f), new(10f, 0f, 0f), new(-10f, 0f, 10f)];

    public static readonly Vector3[] ShortBombsNortheast =
        [new(0f, 0f, 10f), new(-10f, 0f, 0f), new(-10f, 0f, -10f), new(10f, 0f, 10f)];

    private SimWorld world = null!;
    private Rolls<M3sFusedownRolls> rolls = null!;
    private SimEnemy? bomber;

    public void Run(SimWorld worldParam, Rolls<M3sFusedownRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;

        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sFusedownRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnBomber);
        world.Events.Add(2.00f, () => bomber?.Cast(ActionId.FinalFusedown, animationLock: 1.1f));
        world.Events.Add(BombsAppear, SpawnBombs);
        world.Events.Add(ShortGoesOff, () => FusesGoOff(rolls.ShortFuses, M3sActions.FuseExplosionShort));
        world.Events.Add(LongGoesOff, () => FusesGoOff(rolls.LongFuses, M3sActions.FuseExplosionLong));
    }

    private void SpawnBomber()
    {
        bomber = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteBomber,
            NameId: BNpcNameId.BruteBomber,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, System.MathF.PI)));
    }

    private void SpawnBombs()
    {
        foreach (var at in LongBombsNortheast)
            SpawnBomb(at * rolls.Flip, M3sActions.SelfDestructLong);
        foreach (var at in ShortBombsNortheast)
            SpawnBomb(at * rolls.Flip, M3sActions.SelfDestructShort);
    }

    // Both lengths start together; the long cast is twice the short one.
    private void SpawnBomb(Vector3 at, EnemyAction selfDestruct)
    {
        var bomb = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LitFuse,
            NameId: BNpcNameId.LitFuse,
            Level: Level,
            EnemyList: EnemyListMode.Never,
            Placement: new Placement(at, 0f)));
        world.Events.Add(ShortGoesOff - 5f - BombsAppear, () => bomb?.Cast(selfDestruct));
    }

    private void FusesGoOff(RoleGroup group, EnemyAction explosion)
    {
        foreach (var role in group.Roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                bomber?.CastFromHelper(explosion, target, at: target.Placement());
    }
}
