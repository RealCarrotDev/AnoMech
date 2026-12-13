using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M11s.DanceOfDomination;

public sealed class M11sDanceOfDominationAi : IScenarioAi<Rolls<M11sDanceOfDominationRolls>>
{
    public string Name => "Partner pairs in the two middle gaps and the two outer gaps opposite the side line";

    private static readonly Dictionary<PartyRole, int> Pair = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsA] = 0,
        [PartyRole.OffTank] = 1, [PartyRole.MeleeDpsB] = 1,
        [PartyRole.ShieldHealer] = 2, [PartyRole.PhysRangedDps] = 2,
        [PartyRole.RegenHealer] = 3, [PartyRole.CasterDps] = 3,
    };

    private static readonly Vector2[] LoggedSpots = [new(0f, -8.5f), new(0f, 8.5f), new(17.5f, -7.5f), new(17.5f, 7.5f)];

    public void Run(Rolls<M11sDanceOfDominationRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(3f, () => ByRole(_ => Vector2.Zero), jitter: 0.5f);
        ai.Move(14.5f, () => ByRole(role => M11sDanceOfDominationScenario.Turn(LoggedSpots[Pair[role]], rolls.QuarterTurns)), jitter: 0.2f);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
