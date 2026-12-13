using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M8s.Fangs.M8sFangsScenario;

namespace AnoMech.Scenarios.M8s.Fangs;

public sealed class M8sFangsAi : IScenarioAi<Rolls<M8sFangsRolls>>
{
    public string Name => "Between the cross arms: Windfang pairs close in (MT+M1, OT+M2, H1+R1, H2+R2), Stonefang supports and DPS split either side out at 12; then everyone stacks for Tracking Tremors";

    private static readonly Dictionary<PartyRole, (int Gap, bool Support)> Slots = new()
    {
        [PartyRole.MainTank] = (0, true), [PartyRole.MeleeDpsA] = (0, false),
        [PartyRole.OffTank] = (1, true), [PartyRole.MeleeDpsB] = (1, false),
        [PartyRole.RegenHealer] = (3, true), [PartyRole.PhysRangedDps] = (3, false),
        [PartyRole.ShieldHealer] = (2, true), [PartyRole.CasterDps] = (2, false),
    };

    public void Run(Rolls<M8sFangsRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var offset = rolls.CrossOnCardinals ? 45f : 0f;
        ai.Move(0.5f, () => ByRole(role =>
        {
            var (gap, support) = Slots[role];
            var degrees = offset + gap * 90f;
            return rolls.Windfang ? OnBearing(degrees, 6f) : OnBearing(degrees + (support ? -16f : 16f), 12f);
        }), jitter: 0.2f);
        ai.Move(Scenario.ProteansLand + 0.2f, () => ByRole(_ => new Vector2(0f, 6f)), jitter: 0.3f);
    }

    private static Vector2 OnBearing(float degrees, float radius)
    {
        var rad = degrees * MathF.PI / 180f;
        return new Vector2(MathF.Sin(rad) * radius, -MathF.Cos(rad) * radius);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
