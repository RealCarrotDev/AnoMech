using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M5s.FinalFloor.M5sFinalFloorScenario;

namespace AnoMech.Scenarios.M5s.FinalFloor;

public sealed class M5sFinalFloorAi : IScenarioAi<Rolls<M5sFinalFloorRolls>>
{
    public string Name => "Colour partners share a tile for Quarter Beats and split diagonally for Eighth; everyone steps a column east or back every flash";

    private static readonly Dictionary<PartyRole, (int Col, int Row)> StackTile = new()
    {
        [PartyRole.MainTank] = (2, 2), [PartyRole.PhysRangedDps] = (2, 2),
        [PartyRole.OffTank] = (4, 2), [PartyRole.CasterDps] = (4, 2),
        [PartyRole.RegenHealer] = (2, 4), [PartyRole.MeleeDpsA] = (2, 4),
        [PartyRole.ShieldHealer] = (4, 4), [PartyRole.MeleeDpsB] = (4, 4),
    };

    private static readonly PartyRole[] West = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M5sFinalFloorRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.3f, () => ByRole(role => Spot(rolls, role, 0)), jitter: 0.2f, sprint: true);
        for (var k = 1; k < Scenario.Flashes; k++)
        {
            var flash = k;
            ai.Move(Scenario.Flash(k - 1) + 0.15f, () => ByRole(role => Spot(rolls, role, flash)), jitter: 0.2f, sprint: true);
        }
    }

    private static Vector3 Spot(Rolls<M5sFinalFloorRolls> rolls, PartyRole role, int flash)
    {
        var safeEven = !rolls.LitEven(flash);
        var shift = safeEven ? 0 : 1;
        if (flash is 4 or 5)
        {
            var outside = (flash == 4) == rolls.InsideOut;
            var west = West.Contains(role);
            var (col, row) = outside ? (west ? (1, 3) : (6, 4)) : (west ? (3, 3) : (4, 4));
            return M5sFloor.Centre(col, west ? row + shift : row - shift);
        }
        var quarter = rolls.QuarterFirst == (flash < 4);
        var (c, r) = StackTile[role];
        if (!quarter && role.IsDps()) (c, r) = (c + 1, r + 1);
        return M5sFloor.Centre(c + shift, r);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
