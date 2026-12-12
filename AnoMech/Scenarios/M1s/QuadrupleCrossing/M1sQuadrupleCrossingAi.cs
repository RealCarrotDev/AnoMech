using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M1s.QuadrupleCrossing;

public sealed class M1sQuadrupleCrossingAi : IScenarioAi<Rolls<M1sQuadrupleCrossingRolls>>
{
    public string Name => "Supports bait intercardinals first, DPS second, dodge on cardinals";

    private const float BaitRadius = 2.5f;
    private const float WaitRadius = 12f;
    private const float DodgeRadius = 6f;

    public void Run(Rolls<M1sQuadrupleCrossingRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => role.IsDps() ? Cardinal(role, WaitRadius) : Intercardinal(role, BaitRadius)));
        ai.Move(M1sQuadrupleCrossingScenario.FirstConesAt + 0.2f, () => ByRole(role => role.IsDps() ? Intercardinal(role, BaitRadius) : Cardinal(role, WaitRadius)));
        ai.Move(M1sQuadrupleCrossingScenario.SecondConesAt + 0.2f, () => ByRole(role => role.IsDps() ? Cardinal(role, DodgeRadius) : null));
    }

    private static int Slot(PartyRole role) => (int)role % 4;

    private static Vector3 Cardinal(PartyRole role, float radius) => AtBearing(Slot(role) * 90f, radius);

    private static Vector3 Intercardinal(PartyRole role, float radius) => AtBearing(45f + Slot(role) * 90f, radius);

    private static Vector3 AtBearing(float degrees, float radius)
    {
        var theta = degrees * MathF.PI / 180f;
        return new Vector3(MathF.Sin(theta), 0f, -MathF.Cos(theta)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
