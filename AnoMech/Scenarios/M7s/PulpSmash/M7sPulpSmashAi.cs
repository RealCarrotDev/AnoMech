using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M7s.PulpSmash.M7sPulpSmashScenario;

namespace AnoMech.Scenarios.M7s.PulpSmash;

public sealed class M7sPulpSmashAi : IScenarioAi<Rolls<M7sPulpSmashRolls>>
{
    public string Name => "Wait opposite the first two blasts, slip round ahead of the third; stack south on the healer, then out to true-north clock spots round where the boss lands";

    private static readonly Dictionary<PartyRole, float> ClockDegrees = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 90f, [PartyRole.ShieldHealer] = 180f, [PartyRole.RegenHealer] = 270f,
        [PartyRole.MeleeDpsB] = 135f, [PartyRole.MeleeDpsA] = 225f, [PartyRole.CasterDps] = 45f, [PartyRole.PhysRangedDps] = 315f,
    };

    private static readonly Vector3 StackSpot = new(0f, 0f, 8f);

    public void Run(Rolls<M7sPulpSmashRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var first = rolls.FirstExplosion;
        var turn = rolls.Turn;
        ai.Move(0.5f, () => Everyone(Scenario.OnBearing(first + turn * 225f * MathF.PI / 180f, 10f)), jitter: 0.5f);
        ai.Move(Scenario.ExplosionsLand[1] + 0.05f, () => Everyone(Scenario.OnBearing(first + turn * 300f * MathF.PI / 180f, 10f)), jitter: 0.5f);
        ai.Move(Scenario.ExplosionsLand[2] + 0.1f, () => Everyone(StackSpot), jitter: 0.3f);
        ai.Move(Scenario.PulpLands + 0.05f, () => ByRole(role => StackSpot + Scenario.OnBearing(ClockDegrees[role] * MathF.PI / 180f, 8f)), jitter: 0.2f);
    }

    private static IAiMove Everyone(Vector3 at) => ByRole(_ => at);

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
