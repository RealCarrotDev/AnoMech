using System.Collections.Generic;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M6s.ColorRiot.M6sColorRiotRolls;

namespace AnoMech.Scenarios.M6s.ColorRiot;

public sealed class M6sColorRiotRolls : RollsDefinition<M6sColorRiotRolls>
{
    public static readonly Roll<bool> FirstIceClose = Roll.Bool().Ui("First Color Riot: ice gun raised (hits the nearest)");

    public static readonly Roll<bool> SecondIceClose = Roll.Bool().Ui("Second Color Riot: ice gun raised (hits the nearest)");

    public static readonly Roll<IReadOnlyList<PartyRole>> StickyOrder = Roll.Shuffle(
        PartyRole.RegenHealer, PartyRole.ShieldHealer, PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps);
}

public static class M6sColorRiotRollsExtensions
{
    extension(Rolls<M6sColorRiotRolls> rolls)
    {
        public bool IceClose(int riot) => rolls.Get(riot == 0 ? FirstIceClose : SecondIceClose);

        // The first two in the shuffle are stuck.
        public PartyRole Sticky(int i) => rolls.Get(StickyOrder)[i];
    }
}
