using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.FlameFloater.M10sFlameFloaterRolls;

namespace AnoMech.Scenarios.M10s.FlameFloater;

public sealed class M10sFlameFloaterRolls : RollsDefinition<M10sFlameFloaterRolls>
{
    public static readonly Roll<IReadOnlyList<PartyRole>> Order = Roll.Shuffle(
        PartyRole.MainTank, PartyRole.OffTank, PartyRole.ShieldHealer, PartyRole.RegenHealer,
        PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps);

    // The logged pull jumped east. UNVERIFIED: that any edge is possible.
    public static readonly Roll<int> Edge = Roll.OneOf(0, 1, 2, 3).Ui("Edge (0 east, 1 north, 2 west, 3 south)");
}

public static class M10sFlameFloaterRollsExtensions
{
    extension(Rolls<M10sFlameFloaterRolls> rolls)
    {
        public IReadOnlyList<PartyRole> Targets => rolls.Get(Order).Take(4).ToList();
        public int Edge => rolls.Get(Edge);
    }
}
