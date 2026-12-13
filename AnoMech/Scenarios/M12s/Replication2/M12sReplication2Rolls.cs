using System.Collections.Generic;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.Replication2.M12sReplication2Rolls;

namespace AnoMech.Scenarios.M12s.Replication2;

public sealed class M12sReplication2Rolls : RollsDefinition<M12sReplication2Rolls>
{
    public static readonly Roll<IReadOnlyList<PartyRole>> Clones = Roll.Shuffle(PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer,
        PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps);
    public static readonly Roll<PartyRole> KickTarget = Roll.OneOf(PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer,
        PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps).Ui("Snaking Kick turns to");
}

public static class M12sReplication2RollsExtensions
{
    extension(Rolls<M12sReplication2Rolls> rolls)
    {
        public IReadOnlyList<PartyRole> Clones => rolls.Get(Clones);
        public PartyRole KickTarget => rolls.Get(KickTarget);
    }
}
