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
using static AnoMech.Scenarios.M1s.M1sConstants;
using Actions = AnoMech.Scenarios.M1s.M1sActions;

namespace AnoMech.Scenarios.M1s.RainingCats;

// Nothing in Raining Cats is random beyond who first holds the tethers.
public sealed class M1sRainingCatsRolls : RollsDefinition<M1sRainingCatsRolls>;

// M1S Raining Cats: two passable tethers from Black Cat each end in a cone at whoever holds them, and a
// stack lands on the nearest and the furthest player, four times six seconds apart.
public sealed class M1sRainingCatsScenario : IScenario<M1sRainingCatsRolls>
{
    public string Name => "Raining Cats";
    public IPhase Phase => M1sZone.BlackCat;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M1sRainingCatsAi()];

    public static readonly float[] HitsAt = [8.75f, 14.75f, 20.75f, 26.75f];
    private const float FirstCastAt = 2.00f;

    private SimWorld world = null!;
    private SimEnemy? blackCat;
    private readonly List<SimTether> tethers = [];

    public void Run(SimWorld worldParam, Rolls<M1sRainingCatsRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        tethers.Clear();
        world.EnforceArenaBoundary(new SquareArena(Floor.HalfWidth));
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M1sRainingCatsRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnBlackCat);
        world.Events.Add(FirstCastAt, () => blackCat?.Cast(ActionId.RainingCatsFirst, animationLock: 1.1f));
        world.Events.Add(FirstCastAt, AttachTethers);
        for (var i = 0; i < HitsAt.Length; i++)
        {
            if (i > 0)
            {
                var cast = i == HitsAt.Length - 1 ? ActionId.RainingCatsLast : ActionId.RainingCatsMiddle;
                world.Events.Add(HitsAt[i - 1] + 0.26f, () => blackCat?.Cast(cast, animationLock: 1.1f));
            }
            world.Events.Add(HitsAt[i], ConesAndStacks);
        }
        world.Events.Add(HitsAt[^1] + 0.5f, () => tethers.ForEach(t => t.Despawn()));
    }

    private void SpawnBlackCat()
    {
        blackCat = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BlackCat,
            NameId: BNpcNameId.BlackCat,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, System.MathF.PI)));
    }

    // UNVERIFIED: who holds the tethers when they appear.
    private void AttachTethers()
    {
        if (blackCat is null) return;
        foreach (var role in new[] { PartyRole.MainTank, PartyRole.OffTank })
            tethers.Add(world.Tether(End.Passable(world.Party.Get(role)), blackCat, TetherId.RainingCats));
    }

    private void ConesAndStacks()
    {
        if (blackCat is null) return;
        var from = blackCat.Placement();
        foreach (var tether in tethers)
            if (tether.A is { } holder && holder.IsAlive())
                blackCat.CastFromHelper(Actions.RainingCatsCone, at: from.Face(holder.Position));
        var alive = world.Party.ActiveMembers().Where(m => m.IsAlive()).OrderBy(m => Vector3.Distance(m.Position, from.Position)).ToList();
        if (alive.Count == 0) return;
        foreach (var target in new[] { alive[0], alive[^1] }.Distinct())
            blackCat.CastFromHelper(Actions.RainingCatsStack, target, at: target.Placement());
    }
}
