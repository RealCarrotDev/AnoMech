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
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.TagTeam;

// M3S Tag Team into Chain Deathmatch: two clones on the walls each Lariat Combo across the arena and
// back. Every player is chained to one clone and must be hit by that clone's first Lariat and by
// nothing else; a chain whose clone missed its player kills it.
public sealed class M3sTagTeamScenario : IScenario<M3sTagTeamRolls>
{
    public string Name => "Tag Team: Chain Deathmatch";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sTagTeamAi()];

    public const float TagTeamAt = 2.00f;
    public const float ChainsAt = 8.10f;
    public const float FirstLariatAt = 18.36f;
    public const float FirstLariatCast = 6.1f;
    public const float SecondLariatAt = 25.67f;
    public const float SecondLariatCast = 3.1f;
    public const float CloneEdge = 15f;

    private SimWorld world = null!;
    private Rolls<M3sTagTeamRolls> rolls = null!;
    private SimEnemy? bomber;
    private readonly SimEnemy?[] clones = new SimEnemy?[2];
    private readonly HashSet<SimCharacter> hitByOwnClone = [];

    public void Run(SimWorld worldParam, Rolls<M3sTagTeamRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sTagTeamRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => bomber = Spawn(BNpcBaseId.BruteBomber, BNpcNameId.BruteBomber, new Placement(Vector3.Zero, MathF.PI)));
        world.Events.Add(TagTeamAt, () => bomber?.Cast(ActionId.TagTeam, animationLock: 1.1f));
        world.Events.Add(TagTeamAt + 4.0f, SpawnClones);
        world.Events.Add(ChainsAt, Chain);
        world.Events.Add(ChainsAt + 0.1f, () => bomber?.Cast(ActionId.ChainDeathmatch, animationLock: 1.1f));
        world.Events.Add(FirstLariatAt, FirstLariats);
        world.Events.Add(FirstLariatAt + FirstLariatCast + 1.5f, PunishChains);
        world.Events.Add(SecondLariatAt, SecondLariats);
    }

    public void OnActionResolved(ActionResolved resolved)
    {
        var own = resolved.Action == M3sActions.FirstCloneLariatRight || resolved.Action == M3sActions.FirstCloneLariatLeft
            ? Designations.ChainedToFirstClone
            : resolved.Action == M3sActions.SecondCloneLariatRight || resolved.Action == M3sActions.SecondCloneLariatLeft
                ? Designations.ChainedToSecondClone
                : null;
        if (own == null) return;
        foreach (var hit in resolved.Hits.Where(h => h.IsDesignated(own)))
            hitByOwnClone.Add(hit);
    }

    public static Vector3 CloneSpot(Rolls<M3sTagTeamRolls> rolls, int clone)
        => M3sLariatCombo.Edge(clone == 0 ? rolls.FirstCardinal : rolls.SecondCardinal, CloneEdge);

    public static bool RightFist(Rolls<M3sTagTeamRolls> rolls, int clone) => clone == 0 ? rolls.FirstRightFist : rolls.SecondRightFist;

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: baseId == BNpcBaseId.BruteBomber,
        Placement: at));

    private void SpawnClones()
    {
        for (var clone = 0; clone < 2; clone++)
        {
            var spot = CloneSpot(rolls, clone);
            clones[clone] = Spawn(BNpcBaseId.BruteDistortion, BNpcNameId.BruteDistortion, new Placement(spot, 0f).Face(Vector3.Zero));
        }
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
            }
    }

    private void FirstLariats()
    {
        for (var clone = 0; clone < 2; clone++)
        {
            var right = RightFist(rolls, clone);
            var action = clone == 0
                ? right ? M3sActions.FirstCloneLariatRight : M3sActions.FirstCloneLariatLeft
                : right ? M3sActions.SecondCloneLariatRight : M3sActions.SecondCloneLariatLeft;
            clones[clone]?.Cast(right ? ActionId.CloneLariatFirstRight : ActionId.CloneLariatFirstLeft, animationLock: 1.1f);
            clones[clone]?.CastFromHelper(action, at: M3sLariatCombo.First(CloneSpot(rolls, clone), right));
        }
    }

    private void PunishChains()
    {
        foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive() && !hitByOwnClone.Contains(m)).ToList())
            member.Die(ActionId.PunishingChain, "the clone you are chained to must hit you with its first Lariat");
        for (var clone = 0; clone < 2; clone++)
        {
            var far = -CloneSpot(rolls, clone);
            clones[clone]?.TeleportTo(new Placement(far, 0f).Face(Vector3.Zero));
        }
    }

    private void SecondLariats()
    {
        for (var clone = 0; clone < 2; clone++)
        {
            var right = RightFist(rolls, clone);
            clones[clone]?.Cast(right ? ActionId.CloneLariatSecondRight : ActionId.CloneLariatSecondLeft, animationLock: 1.1f);
            clones[clone]?.CastFromHelper(right ? M3sActions.LariatComboReturnRight : M3sActions.LariatComboReturnLeft,
                at: M3sLariatCombo.Second(CloneSpot(rolls, clone), right));
        }
    }
}
