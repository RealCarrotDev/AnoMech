using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Layout = AnoMech.Scenarios.M6s.Wingmark.M6sWingmarkLayout;
using Scenario = AnoMech.Scenarios.M6s.Quicksand.M6sQuicksandScenario;

namespace AnoMech.Scenarios.M6s.Quicksand;

public sealed class M6sQuicksandAi : IScenarioAi<Rolls<M6sQuicksandRolls>>
{
    public string Name => "Party opposite the cut corner, healers beside it (light party 1 left); Pudding Graf in two rows of RMMR, light party 1 on the right facing the quicksand, the winged row outside, the other inside then out";

    public void Run(Rolls<M6sQuicksandRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var cut = rolls.CutCorner;
        ai.Move(0.5f, () => ByRole(_ => Vector3.Zero), jitter: 1f);
        ai.Move(Scenario.CornerSandAppears + 0.1f, () => ByRole(role =>
        {
            var corner = role switch { PartyRole.RegenHealer => 1, PartyRole.ShieldHealer => 2, _ => 0 };
            return Scenario.CornerSpot(rolls.CactusClockwise(corner), Scenario.CornerOf(corner, cut));
        }), jitter: 0.3f, sprint: true);
        ai.Move(Scenario.CornerSandCloses + 4.3f, () => ByRole(_ => Vector3.Zero), jitter: 1f);

        var edge = rolls.QuicksandEdge;
        var facing = MathF.PI - edge;
        ai.Move(Scenario.HalfSandAppears + 0.1f, () => ByRole(role => Layout.Rotate(GrafSpot(role, rolls.HasWinged(role)), edge)),
            jitter: 0.2f, sprint: true, facing: facing);
        ai.Move(Scenario.GrafLands + 0.15f, () => ByRole(role => rolls.HasWinged(role) ? null : Layout.Rotate(GrafSpot(role, false) + new Vector3(0f, 0f, 6f), edge)),
            jitter: 0.2f, sprint: true);
    }

    private static Vector3 GrafSpot(PartyRole role, bool winged)
    {
        var outer = role is PartyRole.RegenHealer or PartyRole.ShieldHealer or PartyRole.PhysRangedDps or PartyRole.CasterDps;
        var east = role is PartyRole.MainTank or PartyRole.RegenHealer or PartyRole.MeleeDpsA or PartyRole.PhysRangedDps;
        var x = (outer ? 15f : 5f) * (east ? 1f : -1f);
        var z = winged ? (outer ? 8f : 10f) : (outer ? -6f : 0f);
        return new Vector3(x, 0f, z);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
