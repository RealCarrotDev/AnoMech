using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M3s.Fusedown;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.FusesOfFury;

// M3S Fuses of Fury: the Final Fusedown bombs, then Tag Team with every player chained to a clone and
// to Brute Bomber as well. After the bombs, each player must take their own clone's first Lariat and
// Murderous Mist together, then dodge the Lariats back.
// UNVERIFIED: Brute Bomber faces the corner both first Lariats cover, so the mist's quarter behind him
// reaches into both clones' own-only ground.
public sealed class M3sFusesOfFuryScenario : IScenario<M3sFusesOfFuryRolls>
{
    public string Name => "Fuses of Fury";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sFusesOfFuryAi()];

    public const float FuryAt = 2.00f;
    public const float TagTeamAt = 8.12f;
    public const float BombsAppear = 12.90f;
    public const float ChainsAt = 15.25f;
    public const float ShortGoesOff = 25.10f;
    public const float LongGoesOff = 30.10f;
    public const float FirstLariatAt = 29.10f;
    public const float FirstLariatCast = 8.1f;
    public const float SecondLariatAt = 38.43f;
    public const float SecondLariatCast = 3.1f;
    public const float CloneEdge = 15f;

    private SimWorld world = null!;
    private Rolls<M3sFusesOfFuryRolls> rolls = null!;
    private SimEnemy? bomber;
    private readonly SimEnemy?[] clones = new SimEnemy?[2];
    private readonly HashSet<SimCharacter> hitByOwnClone = [];
    private readonly HashSet<SimCharacter> hitByMist = [];

    public void Run(SimWorld worldParam, Rolls<M3sFusesOfFuryRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sFusesOfFuryRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => bomber = Spawn(BNpcBaseId.BruteBomber, BNpcNameId.BruteBomber, new Placement(Vector3.Zero, 0f).Face(BothHitCorner(rolls))));
        world.Events.Add(FuryAt, () => bomber?.Cast(ActionId.FusesOfFury, animationLock: 1.1f));
        world.Events.Add(TagTeamAt, () => bomber?.Cast(ActionId.TagTeam, animationLock: 1.1f));
        world.Events.Add(TagTeamAt + 4.0f, SpawnClones);
        world.Events.Add(BombsAppear, SpawnBombs);
        world.Events.Add(ChainsAt, Chain);
        world.Events.Add(ChainsAt + 0.1f, () => bomber?.Cast(ActionId.ChainDeathmatch, animationLock: 1.1f));
        world.Events.Add(FirstLariatAt, FirstLariats);
        world.Events.Add(FirstLariatAt + FirstLariatCast + 1.5f, PunishChains);
        world.Events.Add(SecondLariatAt, SecondLariats);
    }

    public void OnActionResolved(ActionResolved resolved)
    {
        if (resolved.Action == M3sActions.FuryMurderousMist)
        {
            foreach (var hit in resolved.Hits)
                hitByMist.Add(hit);
            return;
        }
        var own = resolved.Action == M3sActions.FuryFirstCloneLariatRight || resolved.Action == M3sActions.FuryFirstCloneLariatLeft
            ? Designations.ChainedToFirstClone
            : resolved.Action == M3sActions.FurySecondCloneLariatRight || resolved.Action == M3sActions.FurySecondCloneLariatLeft
                ? Designations.ChainedToSecondClone
                : null;
        if (own == null) return;
        foreach (var hit in resolved.Hits.Where(h => h.IsDesignated(own)))
            hitByOwnClone.Add(hit);
    }

    public static Vector3 CloneSpot(Rolls<M3sFusesOfFuryRolls> rolls, int clone)
        => M3sLariatCombo.Edge(clone == 0 ? rolls.FirstCardinal : rolls.SecondCardinal, CloneEdge);

    public static bool RightFist(Rolls<M3sFusesOfFuryRolls> rolls, int clone) => clone == 0 ? rolls.FirstRightFist : rolls.SecondRightFist;

    public static Placement FirstLariat(Rolls<M3sFusesOfFuryRolls> rolls, int clone) => M3sLariatCombo.First(CloneSpot(rolls, clone), RightFist(rolls, clone));

    public static Placement SecondLariat(Rolls<M3sFusesOfFuryRolls> rolls, int clone) => M3sLariatCombo.Second(CloneSpot(rolls, clone), RightFist(rolls, clone));

    public static Vector3 BothHitCorner(Rolls<M3sFusesOfFuryRolls> rolls)
    {
        var sides = Enumerable.Range(0, 2).Select(c => FirstLariat(rolls, c).Position - CloneSpot(rolls, c));
        return Vector3.Normalize(sides.Aggregate(Vector3.Zero, (a, b) => a + b)) * 10f;
    }

    public static Placement Mist(Rolls<M3sFusesOfFuryRolls> rolls) => new Placement(Vector3.Zero, 0f).Face(-BothHitCorner(rolls));

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at, EnemyListMode? list = null) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: baseId == BNpcBaseId.BruteBomber,
        EnemyList: list ?? (baseId == BNpcBaseId.BruteBomber ? EnemyListMode.Always : EnemyListMode.Never),
        Placement: at));

    private void SpawnBombs()
    {
        foreach (var at in M3sFusedownScenario.LongBombsNortheast)
            SpawnBomb(at * rolls.Flip, M3sActions.SelfDestructLong);
        foreach (var at in M3sFusedownScenario.ShortBombsNortheast)
            SpawnBomb(at * rolls.Flip, M3sActions.SelfDestructShort);
    }

    private void SpawnBomb(Vector3 at, EnemyAction selfDestruct)
    {
        var bomb = Spawn(BNpcBaseId.LitFuse, BNpcNameId.LitFuse, new Placement(at, 0f));
        world.Events.Add(ShortGoesOff - 5f - BombsAppear, () => bomb?.Cast(selfDestruct));
    }

    private void SpawnClones()
    {
        for (var clone = 0; clone < 2; clone++)
            clones[clone] = Spawn(BNpcBaseId.BruteDistortion, BNpcNameId.BruteDistortion, new Placement(CloneSpot(rolls, clone), 0f).Face(Vector3.Zero));
    }

    private void Chain()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (world.Party.Get(role) is { } member && member.IsAlive())
            {
                var first = rolls.ChainedToFirst(role);
                member.Designate(first ? Designations.ChainedToFirstClone : Designations.ChainedToSecondClone);
                if (clones[first ? 0 : 1] is { } clone)
                    world.Tether(clone, member, TetherId.ChainDeathmatch);
                if (bomber != null)
                    world.Tether(bomber, member, TetherId.FusesOfFury);
            }
    }

    private void FirstLariats()
    {
        bomber?.Cast(ActionId.FuryMurderousMist, animationLock: 1.1f);
        bomber?.CastFromHelper(M3sActions.FuryMurderousMist, at: Mist(rolls));
        for (var clone = 0; clone < 2; clone++)
        {
            var right = RightFist(rolls, clone);
            var action = clone == 0
                ? right ? M3sActions.FuryFirstCloneLariatRight : M3sActions.FuryFirstCloneLariatLeft
                : right ? M3sActions.FurySecondCloneLariatRight : M3sActions.FurySecondCloneLariatLeft;
            clones[clone]?.Cast(right ? ActionId.FuryCloneLariatFirstRight : ActionId.FuryCloneLariatFirstLeft, animationLock: 1.1f);
            clones[clone]?.CastFromHelper(action, at: FirstLariat(rolls, clone));
        }
    }

    private void PunishChains()
    {
        foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList())
        {
            if (!hitByOwnClone.Contains(member))
                member.Die(ActionId.PunishingChain, "the clone you are chained to must hit you with its first Lariat");
            else if (!hitByMist.Contains(member))
                member.Die(ActionId.PunishingChain, "Brute Bomber's chain needs his Murderous Mist to hit you as well");
        }
        for (var clone = 0; clone < 2; clone++)
            clones[clone]?.TeleportTo(new Placement(-CloneSpot(rolls, clone), 0f).Face(Vector3.Zero));
    }

    private void SecondLariats()
    {
        for (var clone = 0; clone < 2; clone++)
        {
            var right = RightFist(rolls, clone);
            clones[clone]?.Cast(right ? ActionId.FuryCloneLariatSecondRight : ActionId.FuryCloneLariatSecondLeft, animationLock: 1.1f);
            clones[clone]?.CastFromHelper(right ? M3sActions.FuryLariatComboReturnRight : M3sActions.FuryLariatComboReturnLeft, at: SecondLariat(rolls, clone));
        }
    }
}
