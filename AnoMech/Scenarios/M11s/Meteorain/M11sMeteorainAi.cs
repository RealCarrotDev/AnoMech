using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M11s.Meteorain;

public sealed class M11sMeteorainAi : IScenarioAi<Rolls<M11sMeteorainRolls>>
{
    public string Name => "Healers, then melee, then ranged bait the meteors; rocks to the corners for the fireballs and down the south line for the shockwaves; tanks hold the tethers";

    private static readonly Vector2 RockA = new(-13f, -13f), RockB = new(0f, 6f), RockC = new(13f, -13f),
        RockD = new(0f, 12f), RockE = new(-13f, 13f), RockF = new(0f, 18f);

    private static readonly Vector2 CloseLeft = new(-1f, 0f), CloseRight = new(1f, 0f);
    private static readonly Vector2 Hide = new(0f, 19.5f);

    public void Run(Rolls<M11sMeteorainRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        Move(ai, 2f, new()
        {
            [PartyRole.ShieldHealer] = CloseLeft, [PartyRole.RegenHealer] = CloseRight,
            [PartyRole.MainTank] = new(0f, -5f), [PartyRole.OffTank] = new(0f, -7f),
            [PartyRole.MeleeDpsA] = new(-0.5f, -14f), [PartyRole.MeleeDpsB] = new(0.5f, -14f),
            [PartyRole.PhysRangedDps] = new(-0.5f, -14.5f), [PartyRole.CasterDps] = new(0.5f, -14.5f),
        });
        Move(ai, 7.4f, new() { [PartyRole.ShieldHealer] = RockA, [PartyRole.RegenHealer] = RockB });
        var r1 = M11sMeteorainScenario.TetherPairs(0, [RockA, RockB]);
        Move(ai, 14.2f, new()
        {
            [PartyRole.MeleeDpsA] = CloseLeft, [PartyRole.MeleeDpsB] = CloseRight,
            [PartyRole.MainTank] = Mid(r1[0]), [PartyRole.OffTank] = Mid(r1[1]),
        });
        var corner2 = new Vector2(-16f, -16f);
        Move(ai, 15.4f, new()
        {
            [PartyRole.ShieldHealer] = corner2, [PartyRole.RegenHealer] = corner2,
            [PartyRole.PhysRangedDps] = corner2, [PartyRole.CasterDps] = corner2,
        });
        Move(ai, 17.4f, new() { [PartyRole.MeleeDpsA] = RockC, [PartyRole.MeleeDpsB] = RockD });

        var corner3 = new Vector2(16f, -16f);
        Move(ai, 24.1f, new()
        {
            [PartyRole.PhysRangedDps] = CloseLeft, [PartyRole.CasterDps] = CloseRight,
            [PartyRole.ShieldHealer] = corner3, [PartyRole.RegenHealer] = corner3,
        });
        var r2 = M11sMeteorainScenario.TetherPairs(1, [RockB, RockC, RockD]);
        Move(ai, 25.4f, new()
        {
            [PartyRole.MeleeDpsA] = corner3, [PartyRole.MeleeDpsB] = corner3,
            [PartyRole.MainTank] = new(0f, 15f), [PartyRole.OffTank] = Mid(r2[1]),
        });
        Move(ai, 27.4f, new() { [PartyRole.PhysRangedDps] = RockE, [PartyRole.CasterDps] = RockF });
        Move(ai, 33.4f, new() { [PartyRole.MainTank] = new(-6f, 16f) });

        var corner4 = new Vector2(-16f, 16f);
        Move(ai, 34.2f, new()
        {
            [PartyRole.ShieldHealer] = corner4, [PartyRole.RegenHealer] = corner4,
            [PartyRole.MeleeDpsA] = corner4, [PartyRole.MeleeDpsB] = corner4,
        });
        var r3 = M11sMeteorainScenario.TetherPairs(2, [RockB, RockD, RockE, RockF]);
        Move(ai, 35.4f, new()
        {
            [PartyRole.PhysRangedDps] = corner4, [PartyRole.CasterDps] = corner4,
            [PartyRole.MainTank] = Mid(r3[0]), [PartyRole.OffTank] = new(0f, -10f),
        });
        Move(ai, 44.2f, Enum.GetValues<PartyRole>().ToDictionary(role => role, _ => Hide));
    }

    private static Vector2 Mid((Vector2 Portal, Vector2 Rock) tether) => (tether.Portal + tether.Rock) / 2f;

    private static void Move(AiManager ai, float at, Dictionary<PartyRole, Vector2> spots) =>
        ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>()
            .Select(role => spots.TryGetValue(role, out var spot) ? (Vector2?)spot : null).ToArray()).NaturalOrder(),
            jitter: 0.2f, sprint: true);
}
