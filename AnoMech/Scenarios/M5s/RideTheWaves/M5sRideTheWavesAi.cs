using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M5s.RideTheWaves.M5sRideTheWavesScenario;

namespace AnoMech.Scenarios.M5s.RideTheWaves;

public sealed class M5sRideTheWavesAi : IScenarioAi<Rolls<M5sRideTheWavesRolls>>
{
    public string Name => "Light party 1 in the western lane, 2 in the eastern; colour partners share a tile for Quarter Beats, one per row-and-a-half for Eighth";

    private static readonly PartyRole[] West = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    private static readonly Dictionary<PartyRole, int> StackRow = new()
    {
        [PartyRole.MainTank] = 2, [PartyRole.PhysRangedDps] = 2, [PartyRole.OffTank] = 2, [PartyRole.CasterDps] = 2,
        [PartyRole.RegenHealer] = 6, [PartyRole.MeleeDpsA] = 6, [PartyRole.ShieldHealer] = 6, [PartyRole.MeleeDpsB] = 6,
    };

    private static readonly Dictionary<PartyRole, int> SpreadRow = new()
    {
        [PartyRole.MainTank] = 1, [PartyRole.PhysRangedDps] = 3, [PartyRole.RegenHealer] = 5, [PartyRole.MeleeDpsA] = 7,
        [PartyRole.OffTank] = 1, [PartyRole.CasterDps] = 3, [PartyRole.ShieldHealer] = 5, [PartyRole.MeleeDpsB] = 7,
    };

    public void Run(Rolls<M5sRideTheWavesRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(Scenario.WavesCastAt + 0.5f, () => ByRole(role => Spot(rolls, role, 0)), jitter: 0.2f);
        for (var s = 1; s < Scenario.Waves; s++)
        {
            var step = s;
            ai.Move(Scenario.Wave(s - 1) + 0.15f, () => ByRole(role => Spot(rolls, role, step)), jitter: 0.2f, sprint: true);
        }
    }

    private static Vector3 Spot(Rolls<M5sRideTheWavesRolls> rolls, PartyRole role, int step)
    {
        var firstSet = step <= 3;
        var quarter = rolls.QuarterFirst == firstSet;
        var row = quarter ? StackRow[role] : SpreadRow[role];
        var lane = rolls.Lane(Math.Max(0, step - row));
        var col = West.Contains(role) ? lane : lane + 3;
        return M5sFloor.Centre(col, row);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
