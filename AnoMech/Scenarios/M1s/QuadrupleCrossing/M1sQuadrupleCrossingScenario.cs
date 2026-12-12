using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M1s.M1sConstants;
using Actions = AnoMech.Scenarios.M1s.M1sActions;

namespace AnoMech.Scenarios.M1s.QuadrupleCrossing;

// Nothing in the opener is random.
public sealed class M1sQuadrupleCrossingRolls : RollsDefinition<M1sQuadrupleCrossingRolls>;

// M1S opener: Quadruple Crossing's cones at the four players nearest Black Cat, then at the four
// nearest again, then both sets once more, telegraphed, where they first went off.
public sealed class M1sQuadrupleCrossingScenario : IScenario<M1sQuadrupleCrossingRolls>
{
    public string Name => "Quadruple Crossing";
    public IPhase Phase => M1sZone.BlackCat;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M1sQuadrupleCrossingAi()];

    public const float FirstConesAt = 7.69f;
    public const float SecondConesAt = 10.72f;
    private const float LateConesAfter = 4.33f;

    private SimWorld world = null!;
    private SimEnemy? blackCat;

    public void Run(SimWorld worldParam, Rolls<M1sQuadrupleCrossingRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        world.EnforceArenaBoundary(new SquareArena(Floor.HalfWidth));
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M1sQuadrupleCrossingRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnBlackCat);
        world.Events.Add(2.00f, () => blackCat?.Cast(ActionId.QuadrupleCrossing, animationLock: 1.1f));
        world.Events.Add(FirstConesAt, ConesAtTheNearestFour);
        world.Events.Add(9.00f, () => blackCat?.Cast(ActionId.QuadrupleCrossingSecond, animationLock: 1.1f));
        world.Events.Add(SecondConesAt, ConesAtTheNearestFour);
        world.Events.Add(11.98f, () => blackCat?.Cast(ActionId.QuadrupleCrossingSecond, animationLock: 1.1f));
        world.Events.Add(14.97f, () => blackCat?.Cast(ActionId.QuadrupleCrossingThird, animationLock: 1.1f));
    }

    private void SpawnBlackCat()
    {
        blackCat = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BlackCat,
            NameId: BNpcNameId.BlackCat,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, 0f)));
    }

    // Each cone set goes off again, telegraphed, a little over four seconds later.
    private void ConesAtTheNearestFour()
    {
        var centre = new Placement(Vector3.Zero, 0f);
        var aims = world.Party.ActiveMembers()
            .Where(m => m.IsAlive())
            .OrderBy(m => m.Position.Length())
            .Take(4)
            .Select(m => centre.Face(m.Position))
            .ToList();
        foreach (var aim in aims)
            blackCat?.CastFromHelper(Actions.QuadrupleCrossingCone, at: aim);
        world.Events.Add(LateConesAfter, () =>
        {
            foreach (var aim in aims)
                blackCat?.CastFromHelper(Actions.QuadrupleCrossingLateCone, at: aim);
        });
    }
}
