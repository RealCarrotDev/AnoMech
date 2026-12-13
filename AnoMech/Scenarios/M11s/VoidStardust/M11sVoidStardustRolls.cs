using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.VoidStardust.M11sVoidStardustRolls;

namespace AnoMech.Scenarios.M11s.VoidStardust;

public sealed class M11sVoidStardustRolls : RollsDefinition<M11sVoidStardustRolls>
{
    public static readonly Roll<bool> Spread = Roll.Bool().Ui("Comet: spread (else Crushing Comet: stack)");

    public static readonly Roll<PartyRole> StackOn = Roll.OneOf(PartyRole.RegenHealer, PartyRole.ShieldHealer).Ui("Crushing Comet on");
}

public static class M11sVoidStardustRollsExtensions
{
    extension(Rolls<M11sVoidStardustRolls> rolls)
    {
        public bool Spread => rolls.Get(Spread);
        public PartyRole StackOn => rolls.Get(StackOn);
    }
}
