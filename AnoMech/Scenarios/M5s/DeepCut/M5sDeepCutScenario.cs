using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s.DeepCut;

// M5S Deep Cut: a cone tank buster at each of the top two in enmity, leaving a bleed.
public sealed class M5sDeepCutScenario : IScenario<M5sDeepCutRolls>
{
    public string Name => "Deep Cut";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sDeepCutAi()];

    public const float CastAt = 2.00f;
    public const float ConesLand = 7.67f;

    private SimWorld world = null!;
    private SimEnemy? dancer;

    public void Run(SimWorld worldParam, Rolls<M5sDeepCutRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sDeepCutRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => dancer = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.DancingGreen,
            NameId: BNpcNameId.DancingGreen,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Placement: new Placement(Vector3.Zero, MathF.PI - rolls.FacingBearing))));
        world.Events.Add(CastAt, () => dancer?.Cast(ActionId.DeepCutVisual, animationLock: 1.1f));
        world.Events.Add(ConesLand, () =>
        {
            foreach (var role in new[] { PartyRole.MainTank, PartyRole.OffTank })
                if (world.Party.Get(role) is { } tank && tank.IsAlive())
                    dancer?.CastFromHelper(M5sActions.DeepCut, tank, at: new Placement(Vector3.Zero, MathF.Atan2(tank.Position.X, tank.Position.Z)));
        });
    }
}
