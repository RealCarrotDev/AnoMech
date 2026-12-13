using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.BloodMana.M12sBloodManaRolls;

namespace AnoMech.Scenarios.M12s.BloodMana;

public sealed class M12sBloodManaRolls : RollsDefinition<M12sBloodManaRolls>
{
    public static readonly Roll<bool> WestFirst = Roll.OneOf(true, false).Ui("The west black hole fires the side cones and donut first (else the east)");
    public static readonly Roll<bool> Near = Roll.OneOf(true, false).Ui("Netherworld Near (else Far)");
    public static readonly Roll<IReadOnlyList<PartyRole>> Order = Roll.Shuffle(PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer,
        PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps);
}

public static class M12sBloodManaRollsExtensions
{
    extension(Rolls<M12sBloodManaRolls> rolls)
    {
        public float First => rolls.Get(WestFirst) ? -1f : 1f;
        public bool Near => rolls.Get(Near);
        public bool IsBeta(PartyRole role) => rolls.Get(Order).Take(4).Contains(role);
    }
}
