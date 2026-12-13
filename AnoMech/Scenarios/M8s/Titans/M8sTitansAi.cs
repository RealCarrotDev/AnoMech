using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M8s.Titans.M8sTitansScenario;

namespace AnoMech.Scenarios.M8s.Titans;

public sealed class M8sTitansAi : IScenarioAi<Rolls<M8sTitansRolls>>
{
    public string Name => "Tanks share Great Divide north, party south; then everyone to the corner beside the X-shaped bit";

    public void Run(Rolls<M8sTitansRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.3f, () => ByRole(role => role is PartyRole.MainTank or PartyRole.OffTank ? new Vector3(0f, 0f, -6f) : new Vector3(0f, 0f, 7f)), jitter: 0.3f);
        var corner = Scenario.Place(Scenario.SafeCorner, rolls.Turn, rolls.Mirrored);
        ai.Move(Scenario.PursuitLands + 0.5f, () => ByRole(_ => corner), jitter: 0.6f);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
