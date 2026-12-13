using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M7s.SinisterSeeds.M7sSinisterSeedsScenario;

namespace AnoMech.Scenarios.M7s.SinisterSeeds;

public sealed class M7sSinisterSeedsAi : IScenarioAi<Rolls<M7sSinisterSeedsRolls>>
{
    public string Name => "Melee seeds at the intercardinals while ranged walk the walls counterclockwise, stacks east and west then in; ranged seeds at the cardinal walls while melee walk out along the diagonals, stacks inside then out to east and west";

    private const float Hop = 8f;
    private const float WallStart = 6f;
    private const float Wall = 19f;

    private static readonly Dictionary<PartyRole, float> DiagonalBearing = new()
    {
        [PartyRole.MainTank] = 315f, [PartyRole.OffTank] = 45f, [PartyRole.MeleeDpsB] = 135f, [PartyRole.MeleeDpsA] = 225f,
    };

    private static readonly Dictionary<PartyRole, int> WallSide = new()
    {
        [PartyRole.PhysRangedDps] = 0, [PartyRole.RegenHealer] = 1, [PartyRole.ShieldHealer] = 2, [PartyRole.CasterDps] = 3,
    };

    private static readonly PartyRole[] LightPartyOne = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M7sSinisterSeedsRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        if (rolls.SeedsOnMelee) MeleeSeeds(ai);
        else RangedSeeds(ai);
    }

    private static void MeleeSeeds(AiManager ai)
    {
        ai.Move(0.5f, () => ByRole(role => Scenario.Melee.Contains(role) ? OnBearing(DiagonalBearing[role], 8f) : AlongWall(role, 0)), jitter: 0.2f);
        for (var k = 1; k < Scenario.ChaseAt.Length; k++)
        {
            var step = k;
            ai.Move(Scenario.ChaseAt[k - 1] + 0.05f, () => ByRole(role => Scenario.Ranged.Contains(role) ? AlongWall(role, step) : null), jitter: 0.1f);
        }
        ai.Move(Scenario.ChaseAt[^1] + 0.75f, () => ByRole(role => Scenario.Ranged.Contains(role) ? SideStack(role, 16f) : null), jitter: 0.2f, sprint: true);
        ai.Move(Scenario.SeedsLand + 0.1f, () => ByRole(role => Scenario.Melee.Contains(role) ? SideStack(role, 16f) : null), jitter: 0.2f);
        ai.Move(Scenario.TendrilsLand + 0.1f, () => ByRole(role => SideStack(role, 3f)), jitter: 0.2f);
    }

    private static void RangedSeeds(AiManager ai)
    {
        ai.Move(0.5f, () => ByRole(role => Scenario.Melee.Contains(role) ? OnBearing(DiagonalBearing[role], 2f) : OnBearing(WallSide[role] * -90f, Wall)), jitter: 0.2f);
        for (var k = 1; k < Scenario.ChaseAt.Length; k++)
        {
            var radius = 2f + k * Hop;
            ai.Move(Scenario.ChaseAt[k - 1] + 0.05f, () => ByRole(role => Scenario.Melee.Contains(role) ? OnBearing(DiagonalBearing[role], radius) : null), jitter: 0.1f);
        }
        ai.Move(Scenario.ChaseAt[^1] + 0.75f, () => ByRole(role => Scenario.Melee.Contains(role) ? InsideStack(role) : null), jitter: 0.2f, sprint: true);
        ai.Move(Scenario.SeedsLand + 0.1f, () => ByRole(role => Scenario.Ranged.Contains(role) ? InsideStack(role) : null), jitter: 0.2f);
        ai.Move(Scenario.TendrilsLand + 0.1f, () => ByRole(role => SideStack(role, Wall)), jitter: 0.2f);
    }

    private static Vector2 AlongWall(PartyRole role, int step)
    {
        var bearing = WallSide[role] * -90f;
        var along = WallStart - step * Hop;
        var rad = bearing * MathF.PI / 180f;
        var outward = new Vector2(MathF.Sin(rad), -MathF.Cos(rad));
        var ccw = new Vector2(outward.Y, -outward.X);
        return outward * Wall - ccw * along;
    }

    private static Vector2 SideStack(PartyRole role, float distance) => new(LightPartyOne.Contains(role) ? -distance : distance, 0f);

    private static Vector2 InsideStack(PartyRole role) => LightPartyOne.Contains(role) ? new Vector2(-6f, -6f) : new Vector2(6f, 6f);

    private static Vector2 OnBearing(float degrees, float radius)
    {
        var rad = degrees * MathF.PI / 180f;
        return new Vector2(MathF.Sin(rad) * radius, -MathF.Cos(rad) * radius);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(at).ToArray()).NaturalOrder();
}
