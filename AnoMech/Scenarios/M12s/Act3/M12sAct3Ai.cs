using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M12s.Act3.M12sAct3Scenario;

namespace AnoMech.Scenarios.M12s.Act3;

public sealed class M12sAct3Ai : IScenarioAi<Rolls<M12sAct3Rolls>>
{
    public string Name => "Stand on the platform opposite your cell, or clockwise from it if it falls: support in the bottom-left corner and DPS top-right (top-left and bottom-right on north and south). Then tanks bait the heads, everyone else spreads on their side, and the tanks come in";

    private const float Corner = 4.3f;
    private static readonly PartyRole[] West = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];
    private static readonly Vector2[] PlusSpread = [new(8f, 12f), new(3f, 7f), new(8f, 4f)];
    private static readonly Vector2[] XSpread = [new(12f, -10f), new(18f, -13f), new(17f, 12f)];
    private static readonly Vector2 PlusTank = new(16f, -4f);
    private static readonly Vector2 XTank = new(11f, 7f);
    private static readonly Vector2 TankIn = new(1f, 0f);
    private static readonly Vector2 Middle = new(1.5f, 0f);
    private static readonly Vector2 InnerCorner = new(7f, 6f);

    public void Run(Rolls<M12sAct3Rolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var roles = Enum.GetValues<PartyRole>();

        ai.Move(S.CellsAt + 0.2f, () => Each(roles, role =>
        {
            var opposite = (S.Cell(rolls, role) + 2) % 4;
            return S.Directions[opposite] * 5f + (IsSupport(role) ? new Vector2(-1.5f, 1.5f) : new Vector2(1.5f, -1.5f));
        }), jitter: 0.1f, sprint: true);

        ai.Move(S.EntranceAt + 0.2f, () => Each(roles, role => PlatformSpot(rolls, role)), jitter: 0.1f, sprint: true);

        ai.Move(S.FloorReturns + 0.1f, () => Each(roles, role =>
        {
            var spot = PlatformSpot(rolls, role);
            return rolls.Cardinal ? spot : new Vector2(MathF.Sign(spot.X) * InnerCorner.X, MathF.Sign(spot.Y) * InnerCorner.Y);
        }), jitter: 0.1f, sprint: true);

        ai.Move(S.FloorReturns + 2.0f, () => Each(roles, role => Mirror(role, Middle)), jitter: 0.1f, sprint: true);

        ai.Move(S.FloorReturns + 3.3f, () => Each(roles, role =>
        {
            if (IsTank(role)) return Mirror(role, rolls.Cardinal ? PlusTank : XTank);
            var group = roles.Where(r => !IsTank(r) && West.Contains(r) == West.Contains(role)).ToList();
            return Mirror(role, (rolls.Cardinal ? PlusSpread : XSpread)[group.IndexOf(role)]);
        }), jitter: 0.1f, sprint: true);

        ai.Move(S.SplitAt + 0.15f, () => AiMove.Create(roles.Select(r => IsTank(r) ? (Vector2?)Mirror(r, TankIn) : null).ToArray()).NaturalOrder(), jitter: 0.1f, sprint: true);
    }

    private static Vector2 PlatformSpot(Rolls<M12sAct3Rolls> rolls, PartyRole role)
    {
        var opposite = (S.Cell(rolls, role) + 2) % 4;
        var platform = S.Platforms(rolls.Cardinal)[opposite];
        var support = IsSupport(role);
        var flipped = rolls.Cardinal && opposite % 2 == 0;
        var corner = support ? new Vector2(-Corner, flipped ? -Corner : Corner) : new Vector2(Corner, flipped ? Corner : -Corner);
        return platform + corner;
    }

    private static Vector2 Mirror(PartyRole role, Vector2 east) => West.Contains(role) ? -east : east;

    private static bool IsSupport(PartyRole role) => S.Supports.Contains(role);

    private static bool IsTank(PartyRole role) => role is PartyRole.MainTank or PartyRole.OffTank;

    private static IAiMove Each(PartyRole[] roles, Func<PartyRole, Vector2> at) =>
        AiMove.Create(roles.Select(r => (Vector2?)at(r)).ToArray()).NaturalOrder();
}
