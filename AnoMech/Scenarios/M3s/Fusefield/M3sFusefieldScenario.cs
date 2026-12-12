using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.Fusefield;

// M3S Fusefield and Bombarian Flame. A field in the middle kills whoever steps in, and eight sparks
// creep along the fuses towards it; one that reaches it wipes the party. A player with Bombarium
// who touches a spark spends it and bursts the spark for everyone, which leaves a short magic
// vulnerability; one without it dies. Bombarium kills its holder when it runs out.
public sealed class M3sFusefieldScenario : IScenario<M3sFusefieldRolls>
{
    public string Name => "Fusefield / Bombarian Flame";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sFusefieldAi()];

    public const float FusefieldAt = 2.00f;
    public const float FlameAt = 9.13f;
    public const float BombariumAt = 12.13f;
    public const float ShortBombarium = 26f;
    public const float LongBombarium = 44f;
    public const float SparksAt = 14.25f;
    public const float EndAt = 56.50f;
    public const float FieldRadius = 5f;
    // UNVERIFIED: where the sparks start, how fast they creep, and how close counts as touching.
    public const float ShortStart = 12f;
    public const float LongStart = 15f;
    public const float ShortSpeed = 0.29f;
    public const float LongSpeed = 0.238f;
    public const float TouchRadius = 1.5f;

    private SimWorld world = null!;
    private Rolls<M3sFusefieldRolls> rolls = null!;
    private SimEnemy? bomber;
    private readonly List<SimEnemy> sparks = [];
    private bool active;

    public void Run(SimWorld worldParam, Rolls<M3sFusefieldRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sFusefieldRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => bomber = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteBomber,
            NameId: BNpcNameId.BruteBomber,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(FusefieldAt, () => bomber?.Cast(ActionId.Fusefield, animationLock: 1.1f));
        world.Events.Add(FlameAt, () => bomber?.Cast(ActionId.BombarianFlame, animationLock: 1.1f));
        world.Events.Add(BombariumAt, GiveBombarium);
        world.Events.Add(SparksAt, LightFuses);
        world.Events.Add(EndAt, () =>
        {
            active = false;
            foreach (var spark in sparks) spark.Despawn();
            sparks.Clear();
        });
    }

    public static Vector3 Direction(int fuse)
    {
        var b = fuse * MathF.PI / 4f;
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b));
    }

    public static float SparkRadius(bool isShort, float time)
        => (isShort ? ShortStart : LongStart) - (isShort ? ShortSpeed : LongSpeed) * MathF.Max(0f, time - SparksAt);

    public void Tick(float delta, float elapsed)
    {
        if (!active) return;
        foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive() && m.Position.Length() < FieldRadius).ToList())
            member.Die(SimCharacterDeathExtensions.Environment, "stepped into the fusefield in the middle");

        foreach (var spark in sparks.ToList())
        {
            if (spark.Position.Length() <= FieldRadius + 0.05f)
            {
                bomber?.CastFromHelper(M3sActions.Fuseflare);
                foreach (var s in sparks) s.Despawn();
                sparks.Clear();
                active = false;
                return;
            }
            var toucher = world.Party.ActiveMembers()
                .Where(m => m.IsAlive() && Vector3.Distance(m.Position, spark.Position) <= TouchRadius)
                .OrderBy(m => Vector3.Distance(m.Position, spark.Position))
                .FirstOrDefault();
            if (toucher == null) continue;
            if (toucher.HasStatus(StatusId.Bombarium))
            {
                toucher.RemoveStatus(StatusId.Bombarium);
                bomber?.CastFromHelper(M3sActions.ManaExplosion, at: spark.Placement());
            }
            else
                bomber?.CastFromHelper(M3sActions.ManaExplosionKill, toucher, at: spark.Placement());
            spark.Despawn();
            sparks.Remove(spark);
        }
    }

    public void OnStatusLost(StatusLost lost)
    {
        if (lost.StatusId == StatusId.Bombarium && lost.Reason == StatusLossReason.Expired && lost.Holder.IsAlive())
            lost.Holder.DieOfStatus(StatusId.Bombarium, "ran out before its holder touched a spark");
    }

    private void GiveBombarium()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            world.Party.Get(role)?.AddStatus(StatusId.Bombarium, rolls.ShortBombarium(role) ? ShortBombarium : LongBombarium);
    }

    private void LightFuses()
    {
        active = true;
        for (var fuse = 0; fuse < 8; fuse++)
        {
            var isShort = rolls.IsShort(fuse);
            var dir = Direction(fuse);
            var spark = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.SinisterSpark,
                NameId: BNpcNameId.SinisterSpark,
                Level: Level,
                Targetable: false,
                Placement: new Placement(dir * (isShort ? ShortStart : LongStart), 0f).Face(Vector3.Zero)));
            if (spark == null) continue;
            spark.MoveTo(dir * FieldRadius, isShort ? ShortSpeed : LongSpeed);
            sparks.Add(spark);
        }
    }
}
