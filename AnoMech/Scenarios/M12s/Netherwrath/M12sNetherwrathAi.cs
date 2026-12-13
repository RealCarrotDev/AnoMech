using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M12s.Netherwrath;

public sealed class M12sNetherwrathAi : IScenarioAi<Rolls<M12sNetherwrathRolls>>
{
    public string Name => "Light party 1 west, light party 2 east, each tank leading: closest to him for Near, furthest out for Far";

    public void Run(Rolls<M12sNetherwrathRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => Spot(role, rolls.Near)), jitter: 0.2f, sprint: true);
    }

    private static Vector2 Spot(PartyRole role, bool near)
    {
        var side = role is PartyRole.MainTank or PartyRole.RegenHealer or PartyRole.MeleeDpsA or PartyRole.PhysRangedDps ? -1f : 1f;
        var lead = role.IsTank();
        var distance = near ? (lead ? 4f : 6f) : (lead ? 17f : 15f);
        return new Vector2(side * distance, 0f);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
