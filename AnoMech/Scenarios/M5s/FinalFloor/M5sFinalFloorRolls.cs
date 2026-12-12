using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.FinalFloor.M5sFinalFloorRolls;

namespace AnoMech.Scenarios.M5s.FinalFloor;

public sealed class M5sFinalFloorRolls : RollsDefinition<M5sFinalFloorRolls>
{
    public static readonly Roll<bool> FirstEven = Roll.Bool().Ui("First flash lights the north-west corner's colour");

    public static readonly Roll<bool> QuarterFirst = Roll.Bool().Ui("Quarter Beats first (else Eighth)");

    public static readonly Roll<RoleGroup> QuarterTargets = Roll.SupportsOrDps().Ui("Quarter Beats on");

    public static readonly Roll<bool> InsideOut = Roll.Bool().Ui("Inside Out (else Outside In)");
}

public static class M5sFinalFloorRollsExtensions
{
    extension(Rolls<M5sFinalFloorRolls> rolls)
    {
        public bool FirstEven => rolls.Get(FirstEven);
        public bool QuarterFirst => rolls.Get(QuarterFirst);
        public RoleGroup QuarterTargets => rolls.Get(QuarterTargets);
        public bool InsideOut => rolls.Get(InsideOut);
        public bool LitEven(int flash) => rolls.FirstEven ^ (flash % 2 == 1);
    }
}
