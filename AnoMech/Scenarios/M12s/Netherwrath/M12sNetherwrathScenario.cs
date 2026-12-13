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
using static AnoMech.Scenarios.M12s.M12sConstants;

namespace AnoMech.Scenarios.M12s.Netherwrath;

// Lindwurm II, Netherwrath Near or Far: 1.2 s after the cast, Timeless Spite stacks on the two
// players nearest to Lindwurm (Near) or furthest from him (Far). Timings from cactbot r12s.
// UNVERIFIED: that four share each stack.
public sealed class M12sNetherwrathScenario : IScenario<M12sNetherwrathRolls>
{
    public string Name => "Lindwurm II: Netherwrath Near and Far";
    public IPhase Phase => M12sZone.LindwurmII;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sNetherwrathAi()];

    public const float CastAt = 1.0f;
    public const float StacksLand = 7.2f;

    private SimWorld world = null!;
    private Rolls<M12sNetherwrathRolls> rolls = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sNetherwrathRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sNetherwrathRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LindwurmII,
            NameId: BNpcNameId.LindwurmII,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(CastAt, () => lindwurm?.Cast(rolls.Near ? ActionId.NetherwrathNear : ActionId.NetherwrathFar, animationLock: 1.1f));
        world.Events.Add(StacksLand, () =>
        {
            var living = Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
            var byDistance = living.OrderBy(m => new Vector2(m.Position.X, m.Position.Z).Length()).ToList();
            var targets = rolls.Near ? byDistance.Take(2) : byDistance.AsEnumerable().Reverse().Take(2);
            foreach (var target in targets.ToList())
                lindwurm?.CastFromHelper(M12sActions.TimelessSpite, target);
        });
    }
}
