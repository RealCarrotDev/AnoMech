using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.M4sConstants;
using static AnoMech.Scenarios.M4s.SwordQuiver.M4sSwordQuiverRolls;

namespace AnoMech.Scenarios.M4s.SwordQuiver;

public sealed record SwordRow(string Label, float Z, uint BossCast) : IRollValue
{
    public static readonly SwordRow North = new("North", -10f, ActionId.SwordQuiverNorth);
    public static readonly SwordRow Centre = new("Centre", 0f, ActionId.SwordQuiverCentre);
    public static readonly SwordRow South = new("South", 10f, ActionId.SwordQuiverSouth);
}

// UNVERIFIED: which role group each Laceration takes.
public sealed class M4sSwordQuiverRolls : RollsDefinition<M4sSwordQuiverRolls>
{
    public static readonly Roll<SwordRow> FirstRow = Roll.AnyOf<SwordRow>().Ui("First Sword Quiver's cross line");
    public static readonly Roll<SwordRow> SecondRow = Roll.AnyOf<SwordRow>().Ui("Second Sword Quiver's cross line");
    public static readonly Roll<SwordRow> ThirdRow = Roll.AnyOf<SwordRow>().Ui("Third Sword Quiver's cross line");

    public static readonly Roll<RoleGroup> FirstLaceration = Roll.SupportsOrDps().Ui("First Laceration hits");
    public static readonly Roll<RoleGroup> SecondLaceration = Roll.SupportsOrDps().Ui("Second Laceration hits");
    public static readonly Roll<RoleGroup> ThirdLaceration = Roll.SupportsOrDps().Ui("Third Laceration hits");
}

public static class M4sSwordQuiverRollsExtensions
{
    extension(Rolls<M4sSwordQuiverRolls> rolls)
    {
        public SwordRow FirstRow => rolls.Get(FirstRow);
        public SwordRow SecondRow => rolls.Get(SecondRow);
        public SwordRow ThirdRow => rolls.Get(ThirdRow);
        public RoleGroup FirstLaceration => rolls.Get(FirstLaceration);
        public RoleGroup SecondLaceration => rolls.Get(SecondLaceration);
        public RoleGroup ThirdLaceration => rolls.Get(ThirdLaceration);

        public SwordRow Row(int quiver) => quiver switch { 0 => rolls.FirstRow, 1 => rolls.SecondRow, _ => rolls.ThirdRow };
        public RoleGroup Laceration(int quiver) => quiver switch { 0 => rolls.FirstLaceration, 1 => rolls.SecondLaceration, _ => rolls.ThirdLaceration };
    }
}
