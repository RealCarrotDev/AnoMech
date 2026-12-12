using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M5s.SnapTwist;

public sealed class M5sSnapTwistAi : IScenarioAi<Rolls<M5sSnapTwistRolls>>
{
    public string Name => "Wait behind the centre line, cross after the last snap into the stack spots";

    private const float WaitBehind = 2f;
    private const float RoleStackRadius = 5f;
    private const float LineStackRadius = 6f;

    private static readonly Dictionary<Snaps, float> LastSnapLands = new()
    {
        [Snaps.Two] = 1.5f, [Snaps.Three] = 1.9f, [Snaps.Four] = 2.0f,
    };

    private static readonly PartyRole[] FirstLightParty =
        [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M5sSnapTwistRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var facing = rolls.SnapBearing;
        var roles = rolls.Record.Roles;
        ai.Move(M5sSnapTwistScenario.TwistAt + 0.5f, () => ByRole(role => BehindCentreLine(StackSpot(role, roles, facing), facing)), jitter: 0.2f);
        ai.Move(M5sSnapTwistScenario.SweepsStart + LastSnapLands[rolls.SnapCount] + 0.1f,
            () => ByRole(role => StackSpot(role, roles, facing)), jitter: 0.2f, sprint: true);
    }

    private static Vector3 StackSpot(PartyRole role, bool roleStacks, float facing)
    {
        if (roleStacks)
        {
            var offset = role.IsTank() ? -70f : role.IsDps() ? 70f : 0f;
            return OnBearing(facing + offset * MathF.PI / 180f, RoleStackRadius);
        }
        var side = FirstLightParty.Contains(role) ? -45f : 45f;
        return OnBearing(facing + side * MathF.PI / 180f, LineStackRadius);
    }

    private static Vector3 BehindCentreLine(Vector3 spot, float facing)
    {
        var forward = new Vector3(MathF.Sin(facing), 0f, -MathF.Cos(facing));
        return spot - forward * (Vector3.Dot(spot, forward) + WaitBehind);
    }

    private static Vector3 OnBearing(float radians, float radius)
        => new Vector3(MathF.Sin(radians), 0f, -MathF.Cos(radians)) * radius;

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
