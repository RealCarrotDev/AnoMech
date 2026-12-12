using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.TwilightSabbath.M4sTwilightSabbathRolls;

namespace AnoMech.Scenarios.M4s.TwilightSabbath;

// UNVERIFIED: logs only showed the first pair west and south or east and north.
public sealed class M4sTwilightSabbathRolls : RollsDefinition<M4sTwilightSabbathRolls>
{
    public static readonly Roll<Direction> FirstPair = Roll.AnyIntercardinal().Ui("First replicas flank");

    public static readonly Roll<bool> FirstCounterclockwiseRight = Roll.Bool().Ui("First pair, counterclockwise replica cleaves its right");

    public static readonly Roll<bool> FirstClockwiseRight = Roll.Bool().Ui("First pair, clockwise replica cleaves its right");

    public static readonly Roll<bool> SecondCounterclockwiseRight = Roll.Bool().Ui("Second pair, counterclockwise replica cleaves its right");

    public static readonly Roll<bool> SecondClockwiseRight = Roll.Bool().Ui("Second pair, clockwise replica cleaves its right");

    public static readonly Roll<bool> SidesCleaved = Roll.Bool().Ui("Wicked Special cleaves the sides");
}

public static class M4sTwilightSabbathRollsExtensions
{
    extension(Rolls<M4sTwilightSabbathRolls> rolls)
    {
        public Direction FirstPair => rolls.Get(FirstPair);
        public bool FirstCounterclockwiseRight => rolls.Get(FirstCounterclockwiseRight);
        public bool FirstClockwiseRight => rolls.Get(FirstClockwiseRight);
        public bool SecondCounterclockwiseRight => rolls.Get(SecondCounterclockwiseRight);
        public bool SecondClockwiseRight => rolls.Get(SecondClockwiseRight);
        public bool SidesCleaved => rolls.Get(SidesCleaved);

        public bool CleavesRight(int pair, bool clockwise) => (pair, clockwise) switch
        {
            (0, false) => rolls.FirstCounterclockwiseRight,
            (0, true) => rolls.FirstClockwiseRight,
            (_, false) => rolls.SecondCounterclockwiseRight,
            _ => rolls.SecondClockwiseRight,
        };
    }
}
