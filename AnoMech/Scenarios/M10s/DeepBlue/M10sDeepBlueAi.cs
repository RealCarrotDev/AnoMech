using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M10s.DeepBlue.M10sDeepBlueScenario;

namespace AnoMech.Scenarios.M10s.DeepBlue;

public sealed class M10sDeepBlueAi : IScenarioAi<Rolls<M10sDeepBlueRolls>>
{
    public string Name => "Facing his wall, light party 1 takes the left lane and light party 2 the right, near the wall: a line of tank, healer, melee, ranged for spreads, together for stacks. Then clock spots around him; for Double-dip step half way to the next spot. Main tank baits Deep Impact, everyone else behind him";

    private static readonly Dictionary<PartyRole, int> Clock = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsB] = 1, [PartyRole.OffTank] = 2, [PartyRole.CasterDps] = 3,
        [PartyRole.ShieldHealer] = 4, [PartyRole.PhysRangedDps] = 5, [PartyRole.RegenHealer] = 6, [PartyRole.MeleeDpsA] = 7,
    };

    private static readonly Dictionary<PartyRole, (bool Left, int Rank)> Lane = new()
    {
        [PartyRole.MainTank] = (true, 0), [PartyRole.RegenHealer] = (true, 1), [PartyRole.MeleeDpsA] = (true, 2), [PartyRole.PhysRangedDps] = (true, 3),
        [PartyRole.OffTank] = (false, 0), [PartyRole.ShieldHealer] = (false, 1), [PartyRole.MeleeDpsB] = (false, 2), [PartyRole.CasterDps] = (false, 3),
    };

    private const float LaneLateral = 14f;
    private const float ClockRadius = 12f;

    public void Run(Rolls<M10sDeepBlueRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var wall = rolls.Wall;
        ai.Move(0.5f, () => ByRole(role => LaneSpot(role, wall, rolls.Spread)), jitter: 0.2f, sprint: true);
        ai.Move(Scenario.OrbsLand + 0.2f, () => ByRole(role => ClockSpot(role, rolls.Facing, 0f)), jitter: 0.2f, sprint: true);
        if (!rolls.Reverse)
            ai.Move(Scenario.ConesLand + 0.1f, () => ByRole(role => ClockSpot(role, rolls.Facing, MathF.PI / 8f)), jitter: 0.2f, sprint: true);
        ai.Move(Scenario.RepeatLands + 0.1f, () => ByRole(role => ImpactSpot(role, rolls.Facing)), jitter: 0.3f, sprint: true);
    }

    private static Vector3 LaneSpot(PartyRole role, float wall, bool spread)
    {
        var (left, rank) = Lane[role];
        var depth = spread ? 2f + rank * 6.5f : 5f;
        return Scenario.FromWall(wall, depth, left ? LaneLateral : -LaneLateral);
    }

    private static Vector3 ClockSpot(PartyRole role, float facing, float shift)
    {
        var bearing = facing + Clock[role] * MathF.PI / 4f + shift;
        return new Vector3(MathF.Sin(bearing), 0f, -MathF.Cos(bearing)) * ClockRadius;
    }

    private static Vector3 ImpactSpot(PartyRole role, float facing)
    {
        var front = new Vector3(MathF.Sin(facing), 0f, -MathF.Cos(facing));
        return role == PartyRole.MainTank ? front * 8f : -front * 3f;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
