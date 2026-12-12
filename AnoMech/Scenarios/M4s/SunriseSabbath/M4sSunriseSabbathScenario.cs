using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.SunriseSabbath;

// M4S Sunrise Sabbath, on the round platform: Ion Cluster gives everyone a short or long Positron or
// Negatron. Four cannon replicas on the intercardinals each fire a stream at whoever is nearest,
// which must be a player of the other charge whose debuff is due, and cleanses them; two winged
// replicas mark two towers for two players each. Wicked Special comes between the two sets, and the
// short and long players swap jobs for the second.
public sealed class M4sSunriseSabbathScenario : IScenario<M4sSunriseSabbathRolls>
{
    public string Name => "Sunrise Sabbath";
    public IPhase Phase => M4sSecondZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sSunriseSabbathAi()];

    public const float ArenaRadius = 15f;
    public const float IonClusterAt = 2.00f;
    public const float ChargesAt = 5.79f;
    public const float SunriseAt = 8.15f;
    public const float ReplicasAppear = 14.33f;
    public const float CannonsMarked = 17.43f;
    public static readonly float[] TowersLand = [24.44f, 41.10f];
    public static readonly float[] StreamsFire = [24.98f, 41.64f];
    public const float WickedSpecialAt = 26.31f;
    public const float SpecialLands = 32.28f;
    // UNVERIFIED: when the cannons show their second charges.
    public const float CannonsRemarked = 34.00f;
    public const float TowerRadius = 3f;

    // UNVERIFIED: an uncleansed charge running out is lethal.
    private const float ChargeOverrun = 0.5f;
    private const float CastShortfall = 0.3f;
    private const float TowerCast = 3f;
    private const float SpecialLineCast = 6f;
    private const float WingedRadius = 15f;

    private static readonly float Diagonal = ArenaRadius / MathF.Sqrt(2f);
    public static readonly Vector3[] Cannons =
    [
        new(-Diagonal, 0f, -Diagonal), new(Diagonal, 0f, -Diagonal), new(Diagonal, 0f, Diagonal), new(-Diagonal, 0f, Diagonal),
    ];

    private SimWorld world = null!;
    private Rolls<M4sSunriseSabbathRolls> rolls = null!;
    private SimEnemy? witch;
    private readonly SimEnemy?[] cannons = new SimEnemy?[4];
    private readonly SimEnemy?[] winged = new SimEnemy?[2];

    public void Run(SimWorld worldParam, Rolls<M4sSunriseSabbathRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sSunriseSabbathRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            world.EnforceArenaBoundary(new CircleArena(ArenaRadius));
            witch = Spawn(BNpcBaseId.WickedThunderSecond, BNpcNameId.WickedThunderSecond, new Placement(new Vector3(0f, 0f, -ArenaRadius), 0f));
        });
        world.Events.Add(IonClusterAt, () => witch?.Cast(ActionId.SunriseIonCluster, animationLock: 1.1f));
        world.Events.Add(ChargesAt, GiveCharges);
        world.Events.Add(SunriseAt, () => witch?.Cast(ActionId.SunriseSabbath, animationLock: 1.1f));
        world.Events.Add(ReplicasAppear, () =>
        {
            for (var i = 0; i < cannons.Length; i++)
                cannons[i] = Spawn(BNpcBaseId.WickedReplica, BNpcNameId.WickedReplica, new Placement(Cannons[i], 0f).Face(Vector3.Zero));
            for (var i = 0; i < winged.Length; i++)
                winged[i] = Spawn(BNpcBaseId.WickedReplica, BNpcNameId.WickedReplica, WingedPlacement(0, i));
        });
        world.Events.Add(CannonsMarked, () => MarkCannons(0));
        for (var r = 0; r < 2; r++)
        {
            var round = r;
            world.Events.Add(TowersLand[r] - TowerCast + CastShortfall, () =>
            {
                foreach (var tower in TowerSpots(rolls, round))
                    witch?.CastFromHelper(round == 0 ? M4sActions.SoaringSoulpress : M4sActions.SoaringSoulpressSecond, at: new Placement(tower, 0f));
            });
            world.Events.Add(StreamsFire[r], () => Fire(round));
            world.Events.Add(StreamsFire[r] + ChargeOverrun, () => Overrun(shortCharges: round == 0));
        }
        world.Events.Add(WickedSpecialAt, () => witch?.Cast(rolls.SidesCleaved ? ActionId.WickedSpecialSides : ActionId.WickedSpecialCenter, animationLock: 1.1f));
        world.Events.Add(SpecialLands - SpecialLineCast + CastShortfall, () =>
        {
            if (rolls.SidesCleaved)
                foreach (var x in new[] { -12.5f, 12.5f })
                    witch?.CastFromHelper(M4sActions.WickedSpecialSidesLine, at: new Placement(new Vector3(x, 0f, -20f), 0f));
            else
                witch?.CastFromHelper(M4sActions.WickedSpecialCenterLine, at: new Placement(new Vector3(0f, 0f, -20f), 0f));
        });
        world.Events.Add(SpecialLands + 0.2f, () =>
        {
            for (var i = 0; i < winged.Length; i++)
                winged[i]?.SetRotation(WingedPlacement(1, i).Rotation);
        });
        world.Events.Add(CannonsRemarked, () => MarkCannons(1));
    }

    public static Vector3[] TowerSpots(Rolls<M4sSunriseSabbathRolls> rolls, int round) => rolls.TowersAcross(round)
        ? [new(-ArenaRadius, 0f, 0f), new(ArenaRadius, 0f, 0f)]
        : [new(0f, 0f, -ArenaRadius), new(0f, 0f, ArenaRadius)];

    // A winged replica faces the tower it marks: straight across for east and west, diagonally for north and south.
    private Placement WingedPlacement(int round, int i)
    {
        var at = new Vector3(i == 0 ? WingedRadius : -WingedRadius, 0f, 0f);
        var tower = TowerSpots(rolls, round)[i];
        return new Placement(at, 0f).Face(tower);
    }

    public void OnActionResolved(ActionResolved resolved)
    {
        Towers.ResolveTower(world, resolved, ActionId.SoaringSoulpress, M4sActions.SoaringSoulpressUnsoaked, minSoakers: 2);
        Towers.ResolveTower(world, resolved, ActionId.SoaringSoulpressSecond, M4sActions.SoaringSoulpressUnsoaked, minSoakers: 2);
        var positron = resolved.Action == M4sActions.SunrisePositronStream || resolved.Action == M4sActions.SunrisePositronStreamSecond;
        if (!positron && resolved.Action != M4sActions.SunriseNegatronStream && resolved.Action != M4sActions.SunriseNegatronStreamSecond) return;
        if (resolved.Caster is not { } cannon) return;
        var bait = world.Party.ActiveMembers().Where(m => m.IsAlive()).OrderBy(m => Vector3.Distance(m.Position, cannon.Position)).FirstOrDefault();
        var same = positron ? StatusId.Positron : StatusId.Negatron;
        var other = positron ? StatusId.Negatron : StatusId.Positron;
        foreach (var hit in resolved.Hits.Where(h => h.IsAlive()))
        {
            if (hit != bait)
                hit.Die(resolved.Action.ActionId, "a cannon's stream hit someone other than its bait: stay out of the lines");
            else if (hit.HasStatus(same) || !hit.HasStatus(other))
                hit.Die(resolved.Action.ActionId, "a cannon's stream must be baited by a player holding the other charge");
            else
                hit.RemoveStatus(other);
        }
    }

    private void GiveCharges()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (rolls.Charges.TryGet(role, out var charge) && world.Party.Get(role) is { } member)
                member.AddStatus(charge.Positron ? StatusId.Positron : StatusId.Negatron, (charge.Short ? StreamsFire[0] : StreamsFire[1]) + ChargeOverrun + 0.5f - ChargesAt);
    }

    private void MarkCannons(int round)
    {
        for (var i = 0; i < cannons.Length; i++)
        {
            cannons[i]?.RemoveStatus(StatusId.Marker);
            cannons[i]?.AddStatus(StatusId.Marker, statusParam: rolls.CannonPositron(round, i) ? StatusId.PositronCannon : StatusId.NegatronCannon);
        }
    }

    private void Fire(int round)
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        for (var i = 0; i < cannons.Length; i++)
        {
            if (cannons[i] is not { } cannon || living.Count == 0) continue;
            var target = living.OrderBy(m => Vector3.Distance(m.Position, cannon.Position)).First();
            cannon.SetRotation(new Placement(cannon.Position, 0f).Face(target.Position).Rotation);
            var positron = rolls.CannonPositron(round, i);
            cannon.Cast(round == 0
                ? (positron ? M4sActions.SunrisePositronStream : M4sActions.SunriseNegatronStream)
                : (positron ? M4sActions.SunrisePositronStreamSecond : M4sActions.SunriseNegatronStreamSecond));
        }
    }

    private void Overrun(bool shortCharges)
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (rolls.Charges.TryGet(role, out var charge) && charge.Short == shortCharges
                && world.Party.Get(role) is { } member && member.IsAlive()
                && (member.HasStatus(StatusId.Positron) || member.HasStatus(StatusId.Negatron)))
                member.Die(ActionId.SunriseSabbath, "a Positron or Negatron ran out uncleansed: bait the cannon of the other charge on your turn");
    }

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: baseId == BNpcBaseId.WickedThunderSecond,
        EnemyList: baseId == BNpcBaseId.WickedThunderSecond ? EnemyListMode.Always : EnemyListMode.Never,
        Placement: at));
}
