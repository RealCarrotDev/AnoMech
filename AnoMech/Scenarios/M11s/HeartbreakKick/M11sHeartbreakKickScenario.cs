using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s.HeartbreakKick;

// The enrage sequence: three Heartbreak Kicks, each a tower in the middle hit five, six and then seven
// times two seconds apart, which needs the whole party every hit.
public sealed class M11sHeartbreakKickScenario : IScenario<M11sHeartbreakKickRolls>
{
    public string Name => "Heartbreak Kick";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sHeartbreakKickAi()];

    public static readonly float[] KickCasts = [1.0f, 20.1f, 41.2f];
    public static readonly int[] Hits = [5, 6, 7];
    public const float FirstHit = 5.8f;
    public const float HitInterval = 2.0f;

    private SimEnemy? tyrant;

    public void Run(SimWorld world, Rolls<M11sHeartbreakKickRolls> rolls, int? selectedAi)
    {
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sHeartbreakKickRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        for (var kick = 0; kick < KickCasts.Length; kick++)
        {
            var start = KickCasts[kick];
            world.Events.Add(start, () => tyrant?.Cast(ActionId.HeartbreakKick, animationLock: 1.1f));
            for (var hit = 0; hit < Hits[kick]; hit++)
                world.Events.Add(start + FirstHit + hit * HitInterval, () =>
                    tyrant?.CastFromHelper(M11sActions.HeartbreakKickTower, at: new Placement(Vector3.Zero, 0f)));
        }
    }
}
