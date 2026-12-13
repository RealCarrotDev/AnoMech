using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M12s.Replication1.M12sReplication1Scenario;

namespace AnoMech.Scenarios.M12s.Replication1;

public sealed class M12sReplication1Ai : IScenarioAi<Rolls<M12sReplication1Rolls>>
{
    public string Name => "Four pairs: one stacks by the fire clone, one splits by the dark clone, two wait clear. All behind the kick. Then the dark pair stacks for the near fire clone, a waiting pair for the far one; the fire pair baits the near dark clone and the other waiting pair the far one";

    private static readonly Dictionary<PartyRole, (int Group, int Index)> Groups = new()
    {
        [PartyRole.MainTank] = (0, 0), [PartyRole.MeleeDpsA] = (0, 1),
        [PartyRole.RegenHealer] = (1, 0), [PartyRole.PhysRangedDps] = (1, 1),
        [PartyRole.OffTank] = (2, 0), [PartyRole.MeleeDpsB] = (2, 1),
        [PartyRole.ShieldHealer] = (3, 0), [PartyRole.CasterDps] = (3, 1),
    };

    private static readonly Vector2[][] First =
    [
        [new(-9.5f, 0f), new(-9.5f, 0f)],
        [new(9.5f, -3.5f), new(9.5f, 3.5f)],
        [new(-10f, -11f), new(-10f, -11f)],
        [new(10f, 11f), new(10f, 11f)],
    ];

    private static readonly Vector2[][] Second =
    [
        [new(-2f, 9f), new(1f, 2f)],
        [new(2f, -5f), new(2f, -5f)],
        [new(15f, 2f), new(15f, 2f)],
        [new(-17f, -7f), new(-15f, 0f)],
    ];

    public void Run(Rolls<M12sReplication1Rolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        Vector2 Spot(Vector2[][] layout, PartyRole role) => S.Place(rolls, layout[Groups[role].Group][Groups[role].Index]);

        ai.Move(0.5f, () => Each(role => Spot(First, role)), jitter: 0.1f, sprint: true);

        var target = Spot(First, rolls.KickTarget);
        var behind = -Vector2.Normalize(target) * 6f;
        ai.Move(S.FirstDarkLands + 0.1f, () => Each(_ => behind), jitter: 0.3f, sprint: true);

        ai.Move(S.KickLands + 0.2f, () => Each(role => Spot(Second, role)), jitter: 0.1f, sprint: true);
    }

    private static IAiMove Each(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(r => (Vector2?)at(r)).ToArray()).NaturalOrder();
}
