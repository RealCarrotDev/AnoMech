using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M4s.WitchHunt;

public sealed class M4sWitchHuntAi : IScenarioAi<Rolls<M4sWitchHuntRolls>>
{
    public string Name => "Tanks then melee bait close, healers then ranged bait far, each pair on opposite sides";

    private static readonly Dictionary<PartyRole, float> ClockSpot = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 180f,
        [PartyRole.ShieldHealer] = 90f, [PartyRole.RegenHealer] = 270f,
        [PartyRole.MeleeDpsA] = 315f, [PartyRole.MeleeDpsB] = 135f,
        [PartyRole.CasterDps] = 45f, [PartyRole.PhysRangedDps] = 225f,
    };

    public void Run(Rolls<M4sWitchHuntRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var steps = M4sWitchHuntScenario.StepLands;
        for (var step = 0; step < steps.Length; step++)
        {
            var s = step;
            var moveAt = s == 0 ? 3f : steps[s - 1] + M4sWitchHuntScenario.BaitAfter + 0.1f;
            var baiters = Baiters(rolls, s);
            ai.Move(moveAt, () => ByRole(role => OnClockSpot(role, Radius(rolls.IsOut(s), rolls.IsClose(s), baiters.Contains(role)))),
                jitter: 0.2f, sprint: true);
        }
    }

    private static PartyRole[] Baiters(Rolls<M4sWitchHuntRolls> rolls, int step)
    {
        var close = rolls.IsClose(step);
        var earlierOfSameKind = Enumerable.Range(0, step).Count(s => rolls.IsClose(s) == close);
        return (close, earlierOfSameKind) switch
        {
            (true, 0) => [PartyRole.MainTank, PartyRole.OffTank],
            (true, _) => [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB],
            (false, 0) => [PartyRole.ShieldHealer, PartyRole.RegenHealer],
            (false, _) => [PartyRole.CasterDps, PartyRole.PhysRangedDps],
        };
    }

    private static float Radius(bool outside, bool close, bool baiting) => (outside, close, baiting) switch
    {
        (true, true, true) => 11f,
        (true, true, false) => 16f,
        (true, false, true) => 18f,
        (true, false, false) => 12f,
        (false, true, true) => 3.5f,
        (false, true, false) => 8f,
        (false, false, true) => 8f,
        (false, false, false) => 3f,
    };

    private static Vector3 OnClockSpot(PartyRole role, float radius)
    {
        var r = ClockSpot[role] * MathF.PI / 180f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
