using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M12s.LindwurmII.M12sLindwurmIIScenario;

namespace AnoMech.Scenarios.M12s.LindwurmII;

public sealed class M12sLindwurmIIAi : IScenarioAi<Rolls<M12sLindwurmIIRolls>>
{
    public string Name => "Clock spots round him; once he turns for Snaking Kick, all behind. For Double Sobat tanks in front, party behind; after his turn all to the half he faces away from, then the tanks out to either side";

    private static readonly Dictionary<PartyRole, int> Clock = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsB] = 1, [PartyRole.OffTank] = 2, [PartyRole.CasterDps] = 3,
        [PartyRole.ShieldHealer] = 4, [PartyRole.PhysRangedDps] = 5, [PartyRole.RegenHealer] = 6, [PartyRole.MeleeDpsA] = 7,
    };

    public void Run(Rolls<M12sLindwurmIIRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.3f, () => ByRole(role => AtBearing(Clock[role] * MathF.PI / 4f, 5f)), jitter: 0.2f);
        var kick = Clock[rolls.KickTarget] * MathF.PI / 4f;
        ai.Move(Scenario.KickTurnAt + 0.1f, () => ByRole(_ => AtBearing(kick + MathF.PI, 6f)), jitter: 0.3f, sprint: true);
        ai.Move(Scenario.KickLands + 0.1f, () => ByRole(role => role.IsTank() ? AtBearing(0f, 4f) : AtBearing(MathF.PI, 5f)), jitter: 0.3f);

        var away = rolls.Turn + MathF.PI;
        var behind = AtBearing(away, 6f);
        ai.Move(Scenario.SobatLands + 0.1f, () => ByRole(_ => behind), jitter: 0.3f, sprint: true);
        var side = AtBearing(away + MathF.PI / 2f, 11f);
        ai.Move(Scenario.RepeatLands + 0.1f, () => ByRole(role => role switch
        {
            PartyRole.MainTank => behind - side,
            PartyRole.OffTank => behind + side,
            _ => behind,
        }), jitter: 0.3f, sprint: true);
    }

    private static Vector3 AtBearing(float bearing, float radius) => new Vector3(MathF.Sin(bearing), 0f, -MathF.Cos(bearing)) * radius;

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
