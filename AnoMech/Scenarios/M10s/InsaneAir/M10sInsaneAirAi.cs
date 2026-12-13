using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M10s.InsaneAir.M10sInsaneAirScenario;

namespace AnoMech.Scenarios.M10s.InsaneAir;

public sealed class M10sInsaneAirAi : IScenarioAi<Rolls<M10sInsaneAirRolls>>
{
    public string Name => "Light party 1 takes Deep Blue's boards and light party 2 Red Hot's: fan out or stack on the wall side so the cones point out, the tank hugs the boss for Vertical, and step out of Red Hot's fire";

    private static readonly PartyRole[] Water = [PartyRole.MainTank, PartyRole.ShieldHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];
    private static readonly PartyRole[] Fire = [PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.MeleeDpsB, PartyRole.CasterDps];

    private static Vector2 Fan(Vector2 boss, float centreDegrees, int slot, float radius)
    {
        var a = (centreDegrees - 45f + 30f * slot) * MathF.PI / 180f;
        return boss + new Vector2(MathF.Cos(a), MathF.Sin(a)) * radius;
    }

    private static readonly Dictionary<PartyRole, Vector2>[] Spots =
    [
        new()
        {
            [PartyRole.OffTank] = new(0f, 15.5f), [PartyRole.RegenHealer] = new(-3f, 6f), [PartyRole.MeleeDpsB] = new(0f, 6f), [PartyRole.CasterDps] = new(3f, 6f),
            [PartyRole.MainTank] = Fan(new(0f, -13f), 270f, 0, 5f), [PartyRole.ShieldHealer] = Fan(new(0f, -13f), 270f, 1, 5f),
            [PartyRole.MeleeDpsA] = Fan(new(0f, -13f), 270f, 2, 5f), [PartyRole.PhysRangedDps] = Fan(new(0f, -13f), 270f, 3, 5f),
        },
        new()
        {
            [PartyRole.OffTank] = Fan(new(-13f, 13f), 135f, 0, 4.5f), [PartyRole.RegenHealer] = Fan(new(-13f, 13f), 135f, 1, 4.5f),
            [PartyRole.MeleeDpsB] = Fan(new(-13f, 13f), 135f, 2, 4.5f), [PartyRole.CasterDps] = Fan(new(-13f, 13f), 135f, 3, 4.5f),
            [PartyRole.MainTank] = new(16f, -16f), [PartyRole.ShieldHealer] = new(16f, -16f), [PartyRole.MeleeDpsA] = new(16f, -16f), [PartyRole.PhysRangedDps] = new(16f, -16f),
        },
        new()
        {
            [PartyRole.OffTank] = new(-17f, 0f), [PartyRole.RegenHealer] = new(-17f, 0f), [PartyRole.MeleeDpsB] = new(-17f, 0f), [PartyRole.CasterDps] = new(-17f, 0f),
            [PartyRole.MainTank] = Fan(new(13f, 0f), 0f, 0, 5f), [PartyRole.ShieldHealer] = Fan(new(13f, 0f), 0f, 1, 5f),
            [PartyRole.MeleeDpsA] = Fan(new(13f, 0f), 0f, 2, 5f), [PartyRole.PhysRangedDps] = Fan(new(13f, 0f), 0f, 3, 5f),
        },
        new()
        {
            [PartyRole.OffTank] = Fan(Vector2.Zero, 135f, 0, 4.5f), [PartyRole.RegenHealer] = Fan(Vector2.Zero, 135f, 1, 4.5f),
            [PartyRole.MeleeDpsB] = Fan(Vector2.Zero, 135f, 2, 4.5f), [PartyRole.CasterDps] = Fan(Vector2.Zero, 135f, 3, 4.5f),
            [PartyRole.MainTank] = new(15f, 15f), [PartyRole.ShieldHealer] = new(8f, 6f), [PartyRole.MeleeDpsA] = new(8f, 6f), [PartyRole.PhysRangedDps] = new(8f, 6f),
        },
    ];

    private static readonly Dictionary<PartyRole, Vector2>[] FireExits =
    [
        new() { [PartyRole.OffTank] = new(-7f, 17.5f) },
        new()
        {
            [PartyRole.OffTank] = new(-9f, 17.5f), [PartyRole.RegenHealer] = new(-10f, 17.5f),
            [PartyRole.MeleeDpsB] = new(-17.5f, 10f), [PartyRole.CasterDps] = new(-17.5f, 9f),
        },
        new()
        {
            [PartyRole.OffTank] = new(-13f, -5f), [PartyRole.RegenHealer] = new(-13f, -5f), [PartyRole.MeleeDpsB] = new(-13f, -5f), [PartyRole.CasterDps] = new(-13f, -5f),
        },
        new()
        {
            [PartyRole.OffTank] = new(3f, 3f), [PartyRole.RegenHealer] = new(3f, 3f),
            [PartyRole.MeleeDpsB] = new(-3f, -3f), [PartyRole.CasterDps] = new(-3.5f, -3.5f),
        },
    ];

    public void Run(Rolls<M10sInsaneAirRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        Vector2 P(Vector2 v) => S.Place(v, rolls.QuarterTurns, rolls.Mirrored);
        Move(ai, 2.0f, r => P(Spots[0][r]), 0.15f);
        for (var k = 0; k < S.Resolves.Length; k++)
        {
            var step = k;
            Move(ai, S.Resolves[k] + 0.05f, r => FireExits[step].TryGetValue(r, out var exit) ? P(exit) : null, 0.15f);
            if (k + 1 < S.Resolves.Length)
                Move(ai, S.Resolves[k] + 1.6f, r => P(Spots[step + 1][r]), 0.15f);
        }
    }

    private static void Move(AiManager ai, float at, Func<PartyRole, Vector2?> spot, float jitter) =>
        ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(spot).ToArray()).NaturalOrder(), jitter: jitter, sprint: true);
}
