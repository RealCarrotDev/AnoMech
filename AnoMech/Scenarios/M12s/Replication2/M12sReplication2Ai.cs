using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M12s.Replication2.M12sReplication2Scenario;
using Clone = AnoMech.Scenarios.M12s.Replication2.M12sReplication2Scenario.Clone;

namespace AnoMech.Scenarios.M12s.Replication2;

public sealed class M12sReplication2Ai : IScenarioAi<Rolls<M12sReplication2Rolls>>
{
    public string Name => "Defamations and south to the west, east and south walls; north stands in the middle of the north half and the other four bait cones along the north wall, west to east. Then west half stacks south-west of Lindwurm and east half south-east, cone players at the front facing him. Then behind the kick";

    private static readonly Dictionary<Clone, Vector2> Firefall = new()
    {
        [Clone.N] = new(0f, -12f),
        [Clone.W] = new(-6.3f, -17f), [Clone.NW] = new(-2.4f, -18.6f), [Clone.NE] = new(2.4f, -18.6f), [Clone.E] = new(6.3f, -17f),
        [Clone.SW] = new(-19.3f, 0f), [Clone.SE] = new(19.3f, 0f), [Clone.S] = new(0f, 19.3f),
    };

    private static readonly Dictionary<Clone, Vector2> Stacks = new()
    {
        [Clone.W] = new(-4f, -8f), [Clone.NW] = new(-2.6f, -9.2f), [Clone.SW] = new(-4.5f, -7f), [Clone.S] = new(-3.5f, -7f),
        [Clone.E] = new(4f, -8f), [Clone.NE] = new(2.6f, -9.2f), [Clone.SE] = new(4.5f, -7f), [Clone.N] = new(3.5f, -7f),
    };

    public void Run(Rolls<M12sReplication2Rolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var boss = Firefall[Clone.N];

        ai.Move(0.5f, () => Each(role => Firefall[S.CloneOf(rolls, role)]), jitter: 0.1f, sprint: true);
        ai.Move(S.BurstsAt + 0.1f, () => Each(role => Stacks[S.CloneOf(rolls, role)]), jitter: 0.1f, sprint: true);
        foreach (var clone in new[] { Clone.NW, Clone.NE })
        {
            var spot = Stacks[clone];
            var holder = S.Holder(rolls, clone);
            var facing = MathF.Atan2(boss.X - spot.X, boss.Y - spot.Y);
            ai.Move(S.BurstsAt + 0.2f, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(r => r == holder ? (Vector2?)spot : null).ToArray()).NaturalOrder(),
                jitter: 0.1f, sprint: true, facing: facing);
        }

        var dir = Vector2.Normalize(Stacks[S.CloneOf(rolls, rolls.KickTarget)] - boss);
        var behind = boss - dir * 4.5f;
        ai.Move(S.ProjectionsAt + 0.1f, () => Each(_ => behind), jitter: 0.3f, sprint: true);
    }

    private static IAiMove Each(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(r => (Vector2?)at(r)).ToArray()).NaturalOrder();
}
