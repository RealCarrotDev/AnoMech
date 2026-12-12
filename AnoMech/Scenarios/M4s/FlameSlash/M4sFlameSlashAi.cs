using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.FlameSlash.M4sFlameSlashScenario;

namespace AnoMech.Scenarios.M4s.FlameSlash;

public sealed class M4sFlameSlashAi : IScenarioAi<Rolls<M4sFlameSlashRolls>>
{
    public string Name => "Light parties west and east; towers tank, melee, healer, ranged north to south; then stack on each spared sword";

    private static readonly Dictionary<PartyRole, (bool West, int Tower)> Seat = new()
    {
        [PartyRole.MainTank] = (true, 0), [PartyRole.MeleeDpsA] = (true, 1), [PartyRole.RegenHealer] = (true, 2), [PartyRole.PhysRangedDps] = (true, 3),
        [PartyRole.OffTank] = (false, 0), [PartyRole.MeleeDpsB] = (false, 1), [PartyRole.ShieldHealer] = (false, 2), [PartyRole.CasterDps] = (false, 3),
    };

    public void Run(Rolls<M4sFlameSlashRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(Scenario.FlameSlashAt + 1f, () => ByRole(role => Scenario.SwordAt(Seat[role].West, Seat[role].Tower)), jitter: 0.1f);
        for (var k = 0; k < Scenario.Steps; k++)
        {
            var step = k;
            var west = rolls.StepIsWest(step);
            var at = step < 2 ? Scenario.TowersLand + 1f : Scenario.FirstStep + (step - 2) * Scenario.StepInterval + 0.2f;
            var spot = Scenario.SwordAt(west, rolls.Spared(step));
            ai.Move(at, () => ByRole(role => Seat[role].West == west ? spot : null), jitter: 0.05f);
        }
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? (Vector2?)new Vector2(p.X, p.Z) : null).ToArray()).NaturalOrder();
}
