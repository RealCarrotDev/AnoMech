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
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s.Opener;

// Red Hot's opener: Hot Impact shared by the tanks, Alley-oop Inferno on everyone, then a
// three-hit Pyrotation stack on a healer, each hit leaving fire behind.
public sealed class M10sOpenerScenario : IScenario<M10sOpenerRolls>
{
    public string Name => "Hot Impact, Alley-oop Inferno, Pyrotation";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sOpenerAi()];

    public const float ImpactLands = 7.0f;
    public const float InfernoStarts = 9.0f;
    public const float InfernoLands = 14.0f;
    public const float PyrotationStarts = 16.0f;
    public static readonly float[] PyrotationHits = [21.2f, 23.2f, 25.2f];
    public const float FireAfter = 1.0f;

    private SimWorld world = null!;
    private Rolls<M10sOpenerRolls> rolls = null!;
    private SimEnemy? redHot;

    public void Run(SimWorld worldParam, Rolls<M10sOpenerRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sOpenerRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => redHot = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.RedHot,
            NameId: BNpcNameId.RedHot,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(2.00f, () => OnMainTank(M10sActions.HotImpact));
        world.Events.Add(InfernoStarts, () =>
        {
            redHot?.Cast(ActionId.AlleyOopInfernoCast, animationLock: 1.1f);
            foreach (var member in Alive())
                redHot?.CastFromHelper(M10sActions.AlleyOopInferno, member, at: member.Placement());
        });
        world.Events.Add(PyrotationStarts, () => redHot?.Cast(ActionId.PyrotationCast, animationLock: 1.1f));
        foreach (var hit in PyrotationHits)
            world.Events.Add(hit, PyrotationHit);
    }

    private void PyrotationHit()
    {
        if (world.Party.Get(rolls.PyrotationTarget) is not { } healer || !healer.IsAlive()) return;
        redHot?.CastFromHelper(M10sActions.Pyrotation, healer, at: healer.Placement());
        world.Events.Add(FireAfter, () => redHot?.CastFromHelper(M10sActions.PyrotationFire, at: healer.Placement()));
    }

    private IEnumerable<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();

    private void OnMainTank(EnemyAction action)
    {
        if (world.Party.Get(PartyRole.MainTank) is { } tank && tank.IsAlive())
            redHot?.CastFromHelper(action, tank, at: tank.Placement());
    }
}
