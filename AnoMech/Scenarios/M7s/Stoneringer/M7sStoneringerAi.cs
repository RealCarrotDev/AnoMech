using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M7s.Stoneringer;

public sealed class M7sStoneringerAi : IScenarioAi<Rolls<M7sStoneringerRolls>>
{
    public string Name => "Tanks pair up north, nearer or further than the party in the south";

    public void Run(Rolls<M7sStoneringerRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var (tanks, party) = Radii(rolls.WeaponKind.GetIn, rolls.SmashKind.Nearest);
        ai.Move(3f, () => ByRole(role => role.IsTank() ? new Vector3(0f, 0f, -tanks) : new Vector3(0f, 0f, party)), jitter: 0.2f);
    }

    private static (float Tanks, float Party) Radii(bool getIn, bool nearest) => (getIn, nearest) switch
    {
        (true, true) => (1f, 6f),
        (true, false) => (8f, 2f),
        (false, true) => (13f, 17f),
        (false, false) => (18f, 14f),
    };

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
