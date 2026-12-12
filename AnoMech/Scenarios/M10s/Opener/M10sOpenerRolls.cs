using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.Opener.M10sOpenerRolls;

namespace AnoMech.Scenarios.M10s.Opener;

public sealed class M10sOpenerRolls : RollsDefinition<M10sOpenerRolls>
{
    public static readonly Roll<PartyRole> PyrotationTarget = Roll.OneOf(PartyRole.ShieldHealer, PartyRole.RegenHealer).Ui("Pyrotation on");
}

public static class M10sOpenerRollsExtensions
{
    extension(Rolls<M10sOpenerRolls> rolls)
    {
        public PartyRole PyrotationTarget => rolls.Get(PyrotationTarget);
    }
}
