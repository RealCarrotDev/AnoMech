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
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s.Hustle;

// M5S Frogtourage 2. Two pairs of frogs on the intercardinals Do the Hustle one after the other,
// each frog sweeping the half split off by its diagonal, so one cardinal stays safe from each pair;
// Dancing Green sweeps a half after them. Then frogs dance the floor from one edge and Moonwalk
// burns either the middle four rows or the outer three on each side, twice, the other way round
// the second time, while four frogs by the middle cone the nearest player each (Back-Up Dance):
// supports bait the first, DPS the second. Last, a pair of frogs and Dancing Green sweep at once,
// leaving half of one cardinal.
// UNVERIFIED: the frogs' distance from the middle, and who baits which Back-Up Dance.
public sealed class M5sHustleScenario : IScenario<M5sHustleRolls>
{
    public string Name => "Frogtourage 2: Do the Hustle and Moonwalk";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sHustleAi()];

    public const float FrogtourageAt = 2.00f;
    public static readonly float[] HustleLands = [12.17f, 16.27f];
    public const float BossHustleLands = 20.22f;
    public static readonly float[] Floors = [36.90f, 52.70f];
    public static readonly float[] Baits = [37.10f, 52.80f];
    public const float FinalLands = 62.20f;

    public const float HustleFrogRadius = 10f;
    public const float BackUpFrogOffset = 5f;
    public static readonly float[] MiddleBands = [-2.5f, 2.5f];
    public static readonly float[] OuterBands = [-12.5f, 12.5f];

    private const float CastShortfall = 0.3f;
    private const float HustleCast = 5f;
    private const float MoonburnCast = 10.5f;
    private const float DanceCast = 8.9f;
    private const float FrogLead = 2f;

    public static Placement Facing(Vector3 at, float bearing) => new(at, MathF.PI - bearing);

    public static Vector3 OnBearing(float bearing, float radius) => new(MathF.Sin(bearing) * radius, 0f, -MathF.Cos(bearing) * radius);

    // The two frogs that leave `safe` open: on the diagonals behind it, each facing along the other's diagonal.
    public static IEnumerable<Placement> HustleFrogs(float safe)
    {
        yield return Facing(OnBearing(safe + 0.75f * MathF.PI, HustleFrogRadius), safe + 1.25f * MathF.PI);
        yield return Facing(OnBearing(safe + 1.25f * MathF.PI, HustleFrogRadius), safe + 0.75f * MathF.PI);
    }

    // (along the bands, across them) to the floor.
    public static Vector3 Floor(bool rows, float along, float across) => rows ? new Vector3(along, 0f, across) : new Vector3(across, 0f, along);

    private SimWorld world = null!;
    private Rolls<M5sHustleRolls> rolls = null!;
    private SimEnemy? dancer;
    private readonly List<SimEnemy> backUpFrogs = [];

    public void Run(SimWorld worldParam, Rolls<M5sHustleRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sHustleRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => dancer = Spawn(BNpcBaseId.DancingGreen, BNpcNameId.DancingGreen, new Placement(Vector3.Zero, MathF.PI), true));
        world.Events.Add(FrogtourageAt, () => dancer?.Cast(ActionId.Frogtourage, animationLock: 1.1f));
        Hustle(HustleLands[0], rolls.FirstSafe);
        Hustle(HustleLands[1], rolls.SecondSafe);
        BossHustle(BossHustleLands, rolls.BossFaces);

        for (var f = 0; f < 2; f++)
        {
            var floor = f;
            world.Events.Add(Floors[f] - MoonburnCast + CastShortfall, () => Moonburn(floor));
            world.Events.Add(Baits[f] - DanceCast + CastShortfall, () =>
            {
                foreach (var frog in backUpFrogs) frog.Cast(ActionId.BackUpDanceVisual, animationLock: 1.1f);
            });
            world.Events.Add(Baits[f], Dance);
        }
        world.Events.Add(Floors[0] - MoonburnCast - FrogLead, () =>
        {
            foreach (var x in new[] { -1f, 1f })
                foreach (var z in new[] { -1f, 1f })
                {
                    var at = new Vector3(x * BackUpFrogOffset, 0f, z * BackUpFrogOffset);
                    if (Spawn(BNpcBaseId.Frogtourage, BNpcNameId.Frogtourage, new Placement(at, 0f).Face(at * 2f), false) is { } frog)
                        backUpFrogs.Add(frog);
                }
        });

        Hustle(FinalLands, rolls.FinalSafe);
        BossHustle(FinalLands, rolls.FinalBossFaces);
    }

    private void Hustle(float lands, float safe)
    {
        var frogs = new List<SimEnemy>();
        world.Events.Add(lands - HustleCast + CastShortfall - FrogLead, () =>
        {
            foreach (var at in HustleFrogs(safe))
                if (Spawn(BNpcBaseId.Frogtourage, BNpcNameId.Frogtourage, at, false) is { } frog)
                    frogs.Add(frog);
        });
        world.Events.Add(lands - HustleCast + CastShortfall, () =>
        {
            foreach (var frog in frogs) frog.Cast(M5sActions.DoTheHustleFrog);
        });
    }

    private void BossHustle(float lands, float faces)
    {
        world.Events.Add(lands - HustleCast + CastShortfall - 0.5f, () => dancer?.SetRotation(MathF.PI - faces));
        world.Events.Add(lands - HustleCast + CastShortfall, () => dancer?.Cast(M5sActions.DoTheHustleBoss));
    }

    private void Moonburn(int floor)
    {
        var bands = rolls.MiddleBurned(floor) ? MiddleBands : OuterBands;
        for (var i = 0; i < bands.Length; i++)
        {
            var at = rolls.Rows
                ? new Placement(new Vector3(ArenaHalfWidth, 0f, bands[i]), -MathF.PI / 2f)
                : new Placement(new Vector3(bands[i], 0f, ArenaHalfWidth), MathF.PI);
            dancer?.CastFromHelper(i == 0 ? M5sActions.MoonburnA : M5sActions.MoonburnB, at: at);
        }
    }

    private void Dance()
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        foreach (var frog in backUpFrogs)
        {
            if (living.Count == 0) return;
            var bait = living.OrderBy(m => Vector3.Distance(m.Position, frog.Position)).First();
            var d = bait.Position - frog.Position;
            frog.CastFromHelper(M5sActions.BackUpDance, bait, at: new Placement(frog.Position, MathF.Atan2(d.X, d.Z)));
        }
    }

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at, bool boss) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: boss,
        EnemyList: boss ? EnemyListMode.Always : EnemyListMode.Never,
        Placement: at));
}
