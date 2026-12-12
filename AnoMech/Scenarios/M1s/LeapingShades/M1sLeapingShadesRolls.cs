using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M1s.M1sConstants;
using static AnoMech.Scenarios.M1s.LeapingShades.M1sLeapingShadesRolls;

namespace AnoMech.Scenarios.M1s.LeapingShades;

public sealed record LeapingPaw(string Label, bool LeapsLeft, bool CleavesLeftFirst,
    uint BossCast, EnemyAction BossFirst, EnemyAction BossSecond,
    uint ShadeCast, EnemyAction ShadeFirst, EnemyAction ShadeSecond) : IRollValue
{
    public static readonly LeapingPaw LeftThenRightFirst = new("Leap left, right cleave first", true, false,
        ActionId.LeapingOneTwoPawLeftRight, M1sActions.LeapingOneTwoPawRightFirst, M1sActions.LeapingOneTwoPawLeftSecond,
        ActionId.ShadeLeapingOneTwoPawLeftRight, M1sActions.ShadeLeapingOneTwoPawRightFirst, M1sActions.ShadeLeapingOneTwoPawLeftSecond);

    public static readonly LeapingPaw LeftThenLeftFirst = new("Leap left, left cleave first", true, true,
        ActionId.LeapingOneTwoPawLeftLeft, M1sActions.LeapingOneTwoPawLeftFirst, M1sActions.LeapingOneTwoPawRightSecond,
        ActionId.ShadeLeapingOneTwoPawLeftLeft, M1sActions.ShadeLeapingOneTwoPawLeftFirst, M1sActions.ShadeLeapingOneTwoPawRightSecond);

    public static readonly LeapingPaw RightThenRightFirst = new("Leap right, right cleave first", false, false,
        ActionId.LeapingOneTwoPawRightRight, M1sActions.LeapingOneTwoPawRightFirst, M1sActions.LeapingOneTwoPawLeftSecond,
        ActionId.ShadeLeapingOneTwoPawRightRight, M1sActions.ShadeLeapingOneTwoPawRightFirst, M1sActions.ShadeLeapingOneTwoPawLeftSecond);

    public static readonly LeapingPaw RightThenLeftFirst = new("Leap right, left cleave first", false, true,
        ActionId.LeapingOneTwoPawRightLeft, M1sActions.LeapingOneTwoPawLeftFirst, M1sActions.LeapingOneTwoPawRightSecond,
        ActionId.ShadeLeapingOneTwoPawRightLeft, M1sActions.ShadeLeapingOneTwoPawLeftFirst, M1sActions.ShadeLeapingOneTwoPawRightSecond);
}

// Black Cat's Leaping One-two Paw and Leaping Quadruple Crossing each go to a Soulshade, one at A and
// one at C; they wake in either order. Nailchipper marks one role group, then the other.
public sealed class M1sLeapingShadesRolls : RollsDefinition<M1sLeapingShadesRolls>
{
    public static readonly Roll<LeapingPaw> Paw = Roll.AnyOf<LeapingPaw>().Ui("Leaping One-two Paw");

    public static readonly Roll<bool> CrossingLeapsLeft = Roll.Bool().Ui("Leaping Quadruple Crossing to the left");

    public static readonly Roll<bool> PawShadeNorth = Roll.Bool().Ui("One-two Paw Soulshade at A");

    public static readonly Roll<bool> PawShadeFirst = Roll.Bool().Ui("One-two Paw Soulshade wakes first");

    public static readonly Roll<RoleGroup> NailchipperFirst = Roll.SupportsOrDps().Ui("First Nailchipper on");
}

public static class M1sLeapingShadesRollsExtensions
{
    extension(Rolls<M1sLeapingShadesRolls> rolls)
    {
        public LeapingPaw Paw => rolls.Get(Paw);
        public bool CrossingLeapsLeft => rolls.Get(CrossingLeapsLeft);
        public bool PawShadeNorth => rolls.Get(PawShadeNorth);
        public bool PawShadeFirst => rolls.Get(PawShadeFirst);
        public RoleGroup NailchipperFirst => rolls.Get(NailchipperFirst);

        public RoleGroup NailchipperSecond
            => rolls.NailchipperFirst == RoleGroup.Supports ? RoleGroup.Dps : RoleGroup.Supports;
    }
}
