using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M12s.CurtainCall.M12sCurtainCallScenario;

namespace AnoMech.Scenarios.M12s.CurtainCall;

public sealed class M12sCurtainCallAi : IScenarioAi<Rolls<M12sCurtainCallRolls>>
{
    public string Name => "Walk the spotlights from the north-west along the north edge to the middle. Bursting spreads in the arm's side arm, Rotting spreads in the cleave and then moves to the far arm, which breaks every chain. Then each role to its safe corner";

    private static readonly Vector2[] Walk = [new(-9f, -12f), new(-2f, -12f), new(5f, -12f), new(8f, -5f), new(1f, -1f)];
    private static readonly Vector2[] BurstingSpots = [new(11.5f, -3.5f), new(11.5f, 3.5f), new(18.5f, -3.5f), new(18.5f, 3.5f)];
    private static readonly Vector2[] RotSpots = [new(-3f, -8f), new(-3f, 8f), new(-9f, -3.5f), new(-9f, 3.5f)];
    private static readonly Vector2[] RotBreaks = [new(-12f, -3.5f), new(-12f, 3.5f), new(-18.5f, -3.5f), new(-18.5f, 3.5f)];
    private static readonly Vector2 Corner = new(7f, 13f);

    public void Run(Rolls<M12sCurtainCallRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var roles = Enum.GetValues<PartyRole>();
        var side = rolls.Side;

        ai.Move(0.5f, () => Each(roles, _ => Walk[0]), jitter: 0.2f, sprint: true);
        for (var set = 0; set < S.SpotlightLands.Length - 1; set++)
        {
            var next = Walk[set + 1];
            ai.Move(S.SpotlightMarked(set) + 0.1f, () => Each(roles, _ => next), jitter: 0.2f, sprint: true);
        }

        int Rank(PartyRole role) => roles.Where(r => S.Rots(rolls, r) == S.Rots(rolls, role)).ToList().IndexOf(role);
        Vector2 Side(Vector2 p) => new(side * p.X, p.Y);
        float Group(PartyRole role) => S.Rots(rolls, role) ? -side : side;
        Vector2 CornerFor(PartyRole role)
        {
            var g = Group(role);
            var z = (g > 0) != rolls.Mirrored ? Corner.Y : -Corner.Y;
            return new Vector2(g * Corner.X, z);
        }

        ai.Move(S.SpotlightLands[^2] + 0.1f,
            () => Each(roles, role => Side((S.Rots(rolls, role) ? RotSpots : BurstingSpots)[Rank(role)])), jitter: 0.1f, sprint: true);

        ai.Move(S.SpreadsAt + 0.2f,
            () => Each(roles, role => Side((S.Rots(rolls, role) ? RotBreaks : BurstingSpots)[Rank(role)])), jitter: 0.1f, sprint: true);

        ai.Move(S.ChainsAt + 0.3f, () => Each(roles, role => new Vector2(Group(role) * 8f, MathF.Sign(CornerFor(role).Y) * 2f)), jitter: 0.1f, sprint: true);

        ai.Move(S.ChainsAt + 2.0f, () => Each(roles, CornerFor), jitter: 0.2f, sprint: true);
    }

    private static IAiMove Each(PartyRole[] roles, Func<PartyRole, Vector2> at) =>
        AiMove.Create(roles.Select(r => (Vector2?)at(r)).ToArray()).NaturalOrder();
}
