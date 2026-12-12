using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M1s.RainingCats;

public sealed class M1sRainingCatsAi : IScenarioAi<Rolls<M1sRainingCatsRolls>>
{
    public string Name => "Tethers north in TMRH order, east light party stacks in, west stacks out";

    private const float TakeRadius = 2f;
    private const float HoldRadius = 5f;
    private const float CloseStackRadius = 1f;
    private const float FarStackRadius = 9f;
    private const float WaypointRadius = 5f;

    private static readonly PartyRole[] EastLightParty =
        [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M1sRainingCatsRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.1f, () => ByRole(role => TetherTurn(role) == 0 ? TetherSpot(role, HoldRadius) : StackSpot(role)), sprint: true);
        var hits = M1sRainingCatsScenario.HitsAt;
        for (var set = 0; set < hits.Length - 1; set++)
        {
            var (holders, takers, at) = (set, set + 1, hits[set]);
            ai.Move(at + 0.2f, () => ByRole(role => TetherTurn(role) == takers ? TetherSpot(role, TakeRadius) : null), sprint: true);
            ai.Move(at + 2.0f, () => ByRole(role => TetherTurn(role) == holders ? Waypoint(role) : null), sprint: true);
            ai.Move(at + 2.8f, () => ByRole(role =>
                TetherTurn(role) == holders ? StackSpot(role) : TetherTurn(role) == takers ? TetherSpot(role, HoldRadius) : null), sprint: true);
        }
    }

    private static int TetherTurn(PartyRole role) => role switch
    {
        PartyRole.MainTank or PartyRole.OffTank => 0,
        PartyRole.MeleeDpsA or PartyRole.MeleeDpsB => 1,
        PartyRole.PhysRangedDps or PartyRole.CasterDps => 2,
        _ => 3,
    };

    private static float EastSign(PartyRole role) => EastLightParty.Contains(role) ? 1f : -1f;

    private static Vector3 TetherSpot(PartyRole role, float radius)
        => new Vector3(EastSign(role), 0f, -1f) * (radius / MathF.Sqrt(2f));

    private static Vector3 StackSpot(PartyRole role)
    {
        var radius = EastLightParty.Contains(role) ? CloseStackRadius : FarStackRadius;
        return new Vector3(EastSign(role), 0f, 1f) * (radius / MathF.Sqrt(2f));
    }

    private static Vector3 Waypoint(PartyRole role) => new(EastSign(role) * WaypointRadius, 0f, 0f);

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
