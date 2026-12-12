using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.ElectropeTransplant.M4sElectropeTransplantRolls;

namespace AnoMech.Scenarios.M4s.ElectropeTransplant;

// UNVERIFIED: whether the two rounds can mark different role groups; one log had the same four twice.
public sealed class M4sElectropeTransplantRolls : RollsDefinition<M4sElectropeTransplantRolls>
{
    public static readonly Roll<RoleGroup> FirstConduction = Roll.SupportsOrDps().Ui("First Conduction Point hits");

    public static readonly Roll<RoleGroup> SecondConduction = Roll.SupportsOrDps().Ui("Second Conduction Point hits");
}

public static class M4sElectropeTransplantRollsExtensions
{
    extension(Rolls<M4sElectropeTransplantRolls> rolls)
    {
        public RoleGroup FirstConduction => rolls.Get(FirstConduction);
        public RoleGroup SecondConduction => rolls.Get(SecondConduction);
        public RoleGroup Conduction(int round) => round == 0 ? rolls.FirstConduction : rolls.SecondConduction;
    }
}
