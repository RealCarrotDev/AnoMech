using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M9s.M9sConstants;
using Scenario = AnoMech.Scenarios.M9s.Coffinmaker.M9sCoffinmakerScenario;

namespace AnoMech.Scenarios.M9s.Coffinmaker;

public sealed class M9sCoffinmakerAi : IScenarioAi<Rolls<M9sCoffinmakerRolls>>
{
    public string Name => "Everyone in the column that does not glow, in the half Half Moon hits second; once the first cleave lands, cross into the half it hit";

    public void Run(Rolls<M9sCoffinmakerRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => Everyone(Spot(rolls, 0, false)), jitter: 0.3f, sprint: true);
        for (var cycle = 0; cycle < Scenario.VolleyLands.Length; cycle++)
        {
            var c = cycle;
            var lands = Scenario.VolleyLands[c];
            ai.Move(lands + 0.1f, () => Everyone(Spot(rolls, c, true)), jitter: 0.3f, sprint: true);
            if (c + 1 < Scenario.VolleyLands.Length)
                ai.Move(lands + Scenario.ThirdColumnDelay + 0.1f, () => Everyone(Spot(rolls, c + 1, false)), jitter: 0.3f, sprint: true);
        }
    }

    private static Vector3 Spot(Rolls<M9sCoffinmakerRolls> rolls, int cycle, bool afterFirst)
    {
        var firstHalf = Scenario.FirstHalf(rolls, cycle);
        var x = Scenario.ColumnX(afterFirst ? rolls.SecondSafeColumn(cycle) : rolls.SafeColumn(cycle));
        if (cycle >= 3)
            return new Vector3(x, 0f, Scenario.Middle(cycle));
        var depth = (ArenaHalfWidth - Scenario.Front(cycle)) / 4f;
        return new Vector3(x, 0f, Scenario.Middle(cycle) + (afterFirst ? firstHalf : -firstHalf) * depth);
    }

    private static IAiMove Everyone(Vector3 at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)new Vector2(at.X, at.Z)).ToArray()).NaturalOrder();
}
