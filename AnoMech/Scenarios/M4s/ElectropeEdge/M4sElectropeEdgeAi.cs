using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.ElectropeEdge.M4sElectropeEdgeScenario;

namespace AnoMech.Scenarios.M4s.ElectropeEdge;

public sealed class M4sElectropeEdgeAi : IScenarioAi<Rolls<M4sElectropeEdgeRolls>>
{
    public string Name => "Wait on a cardinal for the gleams, then into the quarter of a once-hit mine that the cleave misses";

    private static readonly Dictionary<PartyRole, Vector2> Spread = new()
    {
        [PartyRole.MainTank] = new(2f, 2f), [PartyRole.OffTank] = new(8.5f, 2f), [PartyRole.MeleeDpsA] = new(15f, 2f),
        [PartyRole.MeleeDpsB] = new(2f, 8.5f), [PartyRole.ShieldHealer] = new(8.5f, 8.5f), [PartyRole.RegenHealer] = new(15f, 8.5f),
        [PartyRole.PhysRangedDps] = new(2f, 15f), [PartyRole.CasterDps] = new(8.5f, 15f),
    };

    private static readonly Vector2[] PairSpots = [new(3f, 3f), new(15f, 4.5f), new(4.5f, 15f), new(9f, 9f)];

    private static readonly Dictionary<PartyRole, int> Pair = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsA] = 0,
        [PartyRole.OffTank] = 1, [PartyRole.MeleeDpsB] = 1,
        [PartyRole.ShieldHealer] = 2, [PartyRole.PhysRangedDps] = 2,
        [PartyRole.RegenHealer] = 3, [PartyRole.CasterDps] = 3,
    };

    public void Run(Rolls<M4sElectropeEdgeRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var u = Scenario.Once(rolls);
        var v = -Scenario.Cleaved(rolls);
        ai.Move(Scenario.MinesAppear, () => ByRole(_ => u * 8f), jitter: 0.2f);
        ai.Move(Scenario.Volleys[^1] + 0.3f, () => ByRole(role =>
        {
            var spot = rolls.EightStar ? Spread[role] : PairSpots[Pair[role]];
            return v * spot.X + u * spot.Y;
        }), jitter: 0.1f);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
