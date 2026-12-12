using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.MustardBomb;

// M4S Mustard Bomb: two players are tethered to Wicked Thunder; the tethers can be taken by stepping
// into them and go off as tank busters, leaving the holders a Mustard Bomb. At the same moment
// Kindling Cauldron hits four of the rest. A holder passes Mustard Bomb by touch, and is then
// Mustard Bombproof; it goes off round whoever holds it when it runs out.
public sealed class M4sMustardBombScenario : IScenario<M4sMustardBombRolls>
{
    public string Name => "Mustard Bomb";
    public IPhase Phase => M4sSecondZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sMustardBombAi()];

    public const float BombAt = 2.00f;
    public const float FirstHit = 10.80f;
    public const float SecondHit = 20.53f;
    public const int Kindlings = 4;
    public static readonly Vector3 BossAt = new(0f, 0f, -15f);

    // UNVERIFIED: how close two players must come for Mustard Bomb to pass.
    private const float Contact = 1f;
    private const float ContactCheck = 0.1f;

    private SimWorld world = null!;
    private Rolls<M4sMustardBombRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sMustardBombRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sMustardBombRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            world.EnforceArenaBoundary(new RectArena(-20f, 20f, -15f, 15f));
            witch = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.WickedThunderSecond,
                NameId: BNpcNameId.WickedThunderSecond,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(BossAt, 0f)));
        });
        world.Events.Add(BombAt, () =>
        {
            witch?.Cast(ActionId.MustardBomb, animationLock: 1.1f);
            foreach (var role in rolls.Tethered.Holders())
                world.Tether(End.Passable(world.Party.Get(role)), witch, TetherId.MustardBomb, duration: FirstHit + 0.2f - BombAt);
        });
        world.Events.Add(FirstHit, Explode);
        for (var t = FirstHit + ContactCheck; t < SecondHit - ContactCheck; t += ContactCheck)
            world.Events.Add(t, PassOnContact);
        world.Events.Add(SecondHit, () =>
        {
            foreach (var holder in world.Party.ActiveMembers().Where(m => m.IsAlive() && m.HasStatus(StatusId.MustardBomb)).ToList())
                witch?.CastFromHelper(M4sActions.MustardBombSecond, holder, at: holder.Placement());
        });
    }

    private void Explode()
    {
        var tethered = world.Children.OfType<SimTether>()
            .Where(t => t.IsActive && t.TetherId == TetherId.MustardBomb && t.A is { } a && a.IsAlive())
            .Select(t => t.A!).Distinct().ToList();
        foreach (var holder in tethered)
            witch?.CastFromHelper(M4sActions.MustardBombFirst, holder, at: holder.Placement());
        var rest = world.Party.ActiveMembers().Where(m => m.IsAlive() && !tethered.Contains(m)).ToList();
        foreach (var target in rest.OrderBy(_ => world.Rng.Next(int.MaxValue)).Take(Kindlings).ToList())
            witch?.CastFromHelper(M4sActions.KindlingCauldron, target, at: target.Placement());
    }

    private void PassOnContact()
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        foreach (var holder in living.Where(m => m.HasStatus(StatusId.MustardBomb) && !m.HasStatus(StatusId.MustardBombproof)).ToList())
        {
            var taker = living.FirstOrDefault(m => m != holder && !m.HasStatus(StatusId.MustardBomb) && !m.HasStatus(StatusId.MustardBombproof)
                && Vector3.Distance(m.Position, holder.Position) <= Contact);
            if (taker is null) continue;
            var left = SecondHit - world.Events.Elapsed;
            holder.RemoveStatus(StatusId.MustardBomb);
            holder.AddStatus(StatusId.MustardBombproof, left + 1f);
            taker.AddStatus(StatusId.MustardBomb, left + 0.2f);
        }
    }
}
