using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M2s.StageCombo;

public sealed class M2sStageComboAi : IScenarioAi<Rolls<M2sStageComboRolls>>
{
    public string Name => "Two per spot: intercardinal hitbox for the donut, out for the plus, cardinal for the circle";

    private const float HitboxRadius = 3f;
    private const float PlusSafeRadius = 12f;
    private const float CircleSafeRadius = 10f;

    private static readonly Dictionary<PartyRole, float> Intercardinal = new()
    {
        [PartyRole.MainTank] = 315f, [PartyRole.MeleeDpsA] = 315f,
        [PartyRole.OffTank] = 45f, [PartyRole.MeleeDpsB] = 45f,
        [PartyRole.ShieldHealer] = 135f, [PartyRole.CasterDps] = 135f,
        [PartyRole.RegenHealer] = 225f, [PartyRole.PhysRangedDps] = 225f,
    };

    public void Run(Rolls<M2sStageComboRolls> rolls, SimWorld world)
        => Dodge(new AiManager(world), rolls.Combo, M2sStageComboScenario.CastAt);

    public static void Dodge(AiManager ai, StageCombo combo, float castAt)
    {
        var donutFirst = combo.DonutFirst;
        ai.Move(castAt + 1f, () => ByRole(donutFirst ? InsideDonut : OutsideCircle), jitter: 0.2f);
        ai.Move(castAt + M2sStageComboScenario.FirstHitAfter + 0.1f, () => ByRole(OutsidePlus), jitter: 0.2f, sprint: true);
        ai.Move(castAt + M2sStageComboScenario.PlusHitAfter + 0.1f, () => ByRole(donutFirst ? OutsideCircle : InsideDonut), jitter: 0.2f, sprint: true);
    }

    private static Vector3 InsideDonut(PartyRole role) => OnBearing(Intercardinal[role], HitboxRadius);

    private static Vector3 OutsidePlus(PartyRole role) => OnBearing(Intercardinal[role], PlusSafeRadius);

    private static Vector3 OutsideCircle(PartyRole role)
        => OnBearing(Intercardinal[role] + (role.IsDps() ? 45f : -45f), CircleSafeRadius);

    private static Vector3 OnBearing(float degrees, float radius)
    {
        var r = degrees * MathF.PI / 180f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
