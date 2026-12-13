using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.Replication1.M12sReplication1Rolls;

namespace AnoMech.Scenarios.M12s.Replication1;

public sealed class M12sReplication1Rolls : RollsDefinition<M12sReplication1Rolls>
{
    public static readonly Roll<int> Turn = Roll.OneOf(0, 1, 2, 3).Ui("Quarter turns of the clone layout (0: Winged Scourge clones north and south)");
    public static readonly Roll<bool> Mirrored = Roll.OneOf(false, true).Ui("Layout mirrored (0 turns: Top-tier Slam west, the clones split clockwise; mirrored: east, anticlockwise)");
    public static readonly Roll<PartyRole> KickTarget = Roll.OneOf(PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer,
        PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps).Ui("Snaking Kick turns to");
}

public static class M12sReplication1RollsExtensions
{
    extension(Rolls<M12sReplication1Rolls> rolls)
    {
        public int Turn => rolls.Get(Turn);
        public bool Mirrored => rolls.Get(Mirrored);
        public PartyRole KickTarget => rolls.Get(KickTarget);
    }
}
