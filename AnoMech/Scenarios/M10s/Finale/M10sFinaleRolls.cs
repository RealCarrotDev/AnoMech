using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.Finale.M10sFinaleRolls;

namespace AnoMech.Scenarios.M10s.Finale;

public sealed class M10sFinaleRolls : RollsDefinition<M10sFinaleRolls>
{
    public static readonly Roll<bool> Reverse = Roll.OneOf(false, true).Ui("Reverse Alley-oop");
    public static readonly Roll<PartyRole> PyrotationTarget = Roll.OneOf(PartyRole.RegenHealer, PartyRole.ShieldHealer).Ui("Pyrotation target");
}

public static class M10sFinaleRollsExtensions
{
    extension(Rolls<M10sFinaleRolls> rolls)
    {
        public bool Reverse => rolls.Get(Reverse);
        public PartyRole PyrotationTarget => rolls.Get(PyrotationTarget);
    }
}
