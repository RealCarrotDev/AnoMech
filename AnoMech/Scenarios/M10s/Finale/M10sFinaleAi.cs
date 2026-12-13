using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M10s.Finale.M10sFinaleScenario;

namespace AnoMech.Scenarios.M10s.Finale;

public sealed class M10sFinaleAi : IScenarioAi<Rolls<M10sFinaleRolls>>
{
    public string Name => "Clock spots near the wall; for Double-dip rotate clockwise after the first cones, for Reverse stay; then into the middle before the steam. The main tank runs out between the puddles with knockback immunity for Deep Impact, the rest stack Pyrotation in the middle and step round away from him";

    private static readonly Dictionary<PartyRole, int> Clock = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsB] = 1, [PartyRole.OffTank] = 2, [PartyRole.CasterDps] = 3,
        [PartyRole.ShieldHealer] = 4, [PartyRole.PhysRangedDps] = 5, [PartyRole.RegenHealer] = 6, [PartyRole.MeleeDpsA] = 7,
    };

    private const float WallRadius = 16f;
    private const float InnerRadius = 5f;
    private const float TankRadius = 15f;
    private const float StepRadius = 4.62f;
    private const float ClearRadius = 10.5f;

    public void Run(Rolls<M10sFinaleRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var shift = rolls.Reverse ? 0f : 22.5f;
        var tankBearing = rolls.Reverse ? 22.5f : 0f;
        var away = tankBearing + 180f;
        var steps = new[] { At(away, StepRadius), At(away + 120f, StepRadius), At(away + 240f, StepRadius) };

        Move(ai, 0.3f, role => At(Clock[role] * 45f, WallRadius));
        Move(ai, S.ConesLand + 0.1f, role => At(Clock[role] * 45f + shift, WallRadius));
        Move(ai, S.RepeatLands + 0.05f, role => At(Clock[role] * 45f + shift, InnerRadius));
        Move(ai, S.RepeatLands + S.SteamAfter + 0.1f, role => role == PartyRole.MainTank ? At(tankBearing, TankRadius) : Near(steps[0], role));
        ai.Kbi(S.DeepImpactLands - 3f, [PartyRole.MainTank]);
        for (var i = 1; i < steps.Length; i++)
        {
            var step = steps[i];
            Move(ai, S.PyrotationHits[i - 1] + 0.05f, role => role == PartyRole.MainTank ? null : Near(step, role));
        }
        var clear = At(tankBearing + 30f, ClearRadius);
        Move(ai, S.PyrotationHits[^1] + 0.05f, role => role == PartyRole.MainTank ? null : Near(clear, role));
    }

    private static Vector2 At(float bearingDegrees, float radius)
    {
        var b = bearingDegrees * MathF.PI / 180f;
        return new Vector2(MathF.Sin(b), -MathF.Cos(b)) * radius;
    }

    private static Vector2 Near(Vector2 spot, PartyRole role) => spot + At(Clock[role] * 45f, 0.4f);

    private static void Move(AiManager ai, float at, Func<PartyRole, Vector2?> spot) =>
        ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(spot).ToArray()).NaturalOrder(), jitter: 0.1f, sprint: true);
}
