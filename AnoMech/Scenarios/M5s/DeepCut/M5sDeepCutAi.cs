using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M5s.DeepCut;

public sealed class M5sDeepCutAi : IScenarioAi<Rolls<M5sDeepCutRolls>>
{
    public string Name => "Tanks take the front corners, everyone else behind";

    private const float TankAngle = 50f * MathF.PI / 180f;
    private const float Radius = 6f;

    public void Run(Rolls<M5sDeepCutRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var front = rolls.FacingBearing;
        ai.Move(0.5f, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(role =>
        {
            var bearing = role switch
            {
                PartyRole.MainTank => front - TankAngle,
                PartyRole.OffTank => front + TankAngle,
                _ => front + MathF.PI + ((int)role - 4.5f) * 0.25f,
            };
            return (Vector2?)new Vector2(MathF.Sin(bearing) * Radius, -MathF.Cos(bearing) * Radius);
        }).ToArray()).NaturalOrder(), jitter: 0.2f);
    }
}
