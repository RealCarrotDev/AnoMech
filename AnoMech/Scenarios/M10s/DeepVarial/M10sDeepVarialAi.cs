using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M10s.DeepVarial.M10sDeepVarialScenario;

namespace AnoMech.Scenarios.M10s.DeepVarial;

public sealed class M10sDeepVarialAi : IScenarioAi<Rolls<M10sDeepVarialRolls>>
{
    public string Name => "Run to his wall and out to its sides, light party 1 to his left: spread along the wall there, or stack in the middle of it once the cone is gone";

    private static readonly Dictionary<PartyRole, (float Depth, float Lateral)> Spot = new()
    {
        [PartyRole.MainTank] = (2f, -8f), [PartyRole.RegenHealer] = (2f, -14f), [PartyRole.MeleeDpsA] = (2f, -19.5f), [PartyRole.PhysRangedDps] = (8f, -17.5f),
        [PartyRole.OffTank] = (2f, 8f), [PartyRole.ShieldHealer] = (2f, 14f), [PartyRole.MeleeDpsB] = (2f, 19.5f), [PartyRole.CasterDps] = (8f, 17.5f),
    };

    public void Run(Rolls<M10sDeepVarialRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => Scenario.FromWall(rolls.Wall, Spot[role].Depth, Spot[role].Lateral)), jitter: 0.2f, sprint: true);
        if (!rolls.Spread)
            ai.Move(Scenario.VarialLands + 0.1f, () => ByRole(_ => Scenario.FromWall(rolls.Wall, 6f, 0f)), jitter: 0.3f, sprint: true);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
