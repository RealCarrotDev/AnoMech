using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.WickedBolt;

// M4S Wicked Bolt: a stack on one player that hits five times; the whole party takes it together.
public sealed class M4sWickedBoltScenario : IScenario<M4sWickedBoltRolls>
{
    public string Name => "Wicked Bolt";
    public IPhase Phase => M4sZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sWickedBoltAi()];

    public const float BoltAt = 2.00f;
    public static readonly float[] Hits = [7.03f, 8.05f, 9.03f, 10.06f, 11.04f];

    private SimWorld world = null!;
    private Rolls<M4sWickedBoltRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sWickedBoltRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sWickedBoltRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => witch = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.WickedThunder,
            NameId: BNpcNameId.WickedThunder,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Placement: new Placement(Vector3.Zero, 0f))));
        world.Events.Add(BoltAt, () => witch?.Cast(ActionId.WickedBolt, animationLock: 1.1f));
        foreach (var hit in Hits)
            world.Events.Add(hit, () =>
            {
                if (world.Party.Get(rolls.Target.Holder()) is { } target && target.IsAlive())
                    witch?.CastFromHelper(M4sActions.WickedBoltStack, target, at: target.Placement());
            });
    }
}
