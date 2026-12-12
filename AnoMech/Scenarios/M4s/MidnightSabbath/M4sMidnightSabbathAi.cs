using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M4s.MidnightSabbath;

public sealed class M4sMidnightSabbathAi : IScenarioAi<Rolls<M4sMidnightSabbathRolls>>
{
    public string Name => "Partners hold an intercardinal and the cardinal counterclockwise of it; supports left, DPS right";

    private const float SpotRadius = 13f;
    private const float SpreadOffset = 3.5f;

    private static readonly Dictionary<PartyRole, float> Intercardinal = new()
    {
        [PartyRole.MainTank] = 315f, [PartyRole.MeleeDpsA] = 315f,
        [PartyRole.OffTank] = 45f, [PartyRole.MeleeDpsB] = 45f,
        [PartyRole.ShieldHealer] = 135f, [PartyRole.CasterDps] = 135f,
        [PartyRole.RegenHealer] = 225f, [PartyRole.PhysRangedDps] = 225f,
    };

    public void Run(Rolls<M4sMidnightSabbathRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var firstOnIntercardinal = rolls.CardinalsFirst == rolls.FirstSet.Cannon;
        var secondOnIntercardinal = !rolls.CardinalsFirst == rolls.SecondSet.Cannon;
        ai.Move(M4sMidnightSabbathScenario.SecondSetAppears + 0.5f,
            () => ByRole(role => Spot(role, firstOnIntercardinal, rolls.FirstBurst.OnEveryone)), jitter: 0.2f);
        ai.Move(M4sMidnightSabbathScenario.FirstSetFires + 0.2f,
            () => ByRole(role => Spot(role, secondOnIntercardinal, rolls.SecondBurst.OnEveryone)), jitter: 0.2f, sprint: true);
    }

    private static Vector3 Spot(PartyRole role, bool onIntercardinal, bool spread)
    {
        var degrees = Intercardinal[role] - (onIntercardinal ? 0f : 45f);
        var r = degrees * MathF.PI / 180f;
        var outward = new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r));
        var rightFacingCentre = new Vector3(-MathF.Cos(r), 0f, -MathF.Sin(r));
        var offset = spread ? (role.IsDps() ? SpreadOffset : -SpreadOffset) : 0f;
        return outward * SpotRadius + rightFacingCentre * offset;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
