using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.RawSteel.M11sRawSteelRolls;

namespace AnoMech.Scenarios.M11s.RawSteel;

public sealed class M11sRawSteelRolls : RollsDefinition<M11sRawSteelRolls>
{
    public static readonly Roll<bool> Axe = Roll.Bool().Ui("He draws the axe (else the scythe)");

    public static readonly Roll<PartyRole> ScytheThird = Roll.OneOf(
        PartyRole.RegenHealer, PartyRole.ShieldHealer, PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps)
        .Ui("Scythe: the third cone goes to");
}

public static class M11sRawSteelRollsExtensions
{
    extension(Rolls<M11sRawSteelRolls> rolls)
    {
        public bool Axe => rolls.Get(Axe);
        public PartyRole ScytheThird => rolls.Get(ScytheThird);
    }
}
