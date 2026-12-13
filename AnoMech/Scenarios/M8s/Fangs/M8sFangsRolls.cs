using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M8s.Fangs.M8sFangsRolls;

namespace AnoMech.Scenarios.M8s.Fangs;

public sealed class M8sFangsRolls : RollsDefinition<M8sFangsRolls>
{
    public static readonly Roll<bool> Windfang = Roll.Bool().Ui("Windfang: donut and pairs (else Stonefang: circle and spread)");

    public static readonly Roll<bool> CrossOnCardinals = Roll.Bool().Ui("Cross on the cardinals (else the intercardinals)");

    public static readonly Roll<PartyRole> TremorsOn = Roll.OneOf(
        PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer,
        PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps).Ui("Tracking Tremors on");
}

public static class M8sFangsRollsExtensions
{
    extension(Rolls<M8sFangsRolls> rolls)
    {
        public bool Windfang => rolls.Get(Windfang);
        public bool CrossOnCardinals => rolls.Get(CrossOnCardinals);
        public PartyRole TremorsOn => rolls.Get(TremorsOn);
    }
}
