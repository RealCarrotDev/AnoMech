using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M6s.ColorRiot.M6sColorRiotScenario;

namespace AnoMech.Scenarios.M6s.ColorRiot;

public sealed class M6sColorRiotAi : IScenarioAi<Rolls<M6sColorRiotRolls>>
{
    public string Name => "Close tank inside the hitbox, far tank at the wall, party at max melee; clock spots for Sticky Mousse, then light parties stack on the stuck, or the nearest three when both are in one";

    private const float CloseTank = 1.5f;
    private const float FarTank = 18f;
    private const float MaxMelee = 7f;
    private const float Clock = 8f;

    private static readonly Dictionary<PartyRole, float> ClockBearing = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 90f, [PartyRole.ShieldHealer] = 180f, [PartyRole.RegenHealer] = 270f,
        [PartyRole.MeleeDpsB] = 135f, [PartyRole.MeleeDpsA] = 225f, [PartyRole.CasterDps] = 45f, [PartyRole.PhysRangedDps] = 315f,
    };

    private static readonly PartyRole[] FirstParty = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M6sColorRiotRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => RiotSpot(role, closeTank: PartyRole.MainTank)), jitter: 0.2f);
        ai.Move(Scenario.RiotAt[0] + Scenario.BombsAfter + 0.5f, () => ByRole(role => OnBearing(ClockBearing[role], Clock)), jitter: 0.2f);
        var stacks = Stacks(rolls);
        ai.Move(Scenario.StickyLands + 0.3f, () => ByRole(role => stacks[role]), jitter: 0.2f, sprint: true);
        var secondClose = rolls.IceClose(0) == rolls.IceClose(1) ? PartyRole.OffTank : PartyRole.MainTank;
        ai.Move(Scenario.BurstLands + 0.3f, () => ByRole(role => RiotSpot(role, secondClose)), jitter: 0.2f, sprint: true);
    }

    private static Vector3 RiotSpot(PartyRole role, PartyRole closeTank) => role switch
    {
        _ when role == closeTank => OnBearing(0f, CloseTank),
        PartyRole.MainTank or PartyRole.OffTank => OnBearing(0f, FarTank),
        _ => OnBearing(180f + ((int)role - 4.5f) * 15f, MaxMelee),
    };

    private static Dictionary<PartyRole, Vector3> Stacks(Rolls<M6sColorRiotRolls> rolls)
    {
        var a = rolls.Sticky(0);
        var b = rolls.Sticky(1);
        var spotA = OnBearing(ClockBearing[a], Clock);
        var spotB = OnBearing(ClockBearing[b], Clock);
        var others = Enum.GetValues<PartyRole>().Where(r => r != a && r != b).ToList();
        List<PartyRole> withA;
        if (FirstParty.Contains(a) != FirstParty.Contains(b))
            withA = others.Where(r => FirstParty.Contains(r) == FirstParty.Contains(a)).ToList();
        else
            withA = others.OrderBy(r => Vector3.Distance(OnBearing(ClockBearing[r], Clock), spotA) - Vector3.Distance(OnBearing(ClockBearing[r], Clock), spotB)).Take(3).ToList();
        var spots = new Dictionary<PartyRole, Vector3> { [a] = spotA, [b] = spotB };
        foreach (var r in others) spots[r] = withA.Contains(r) ? spotA : spotB;
        return spots;
    }

    private static Vector3 OnBearing(float degrees, float radius)
    {
        var rad = degrees * MathF.PI / 180f;
        return new Vector3(MathF.Sin(rad) * radius, 0f, -MathF.Cos(rad) * radius);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
