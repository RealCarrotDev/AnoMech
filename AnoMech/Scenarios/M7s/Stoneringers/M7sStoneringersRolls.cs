using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M7s.Stoneringers.M7sStoneringersRolls;

namespace AnoMech.Scenarios.M7s.Stoneringers;

public sealed class M7sStoneringersRolls : RollsDefinition<M7sStoneringersRolls>
{
    public static readonly Roll<Direction> FirstWall = Roll.AnyCardinal().Ui("First Brutish Swing from this wall");

    public static readonly Roll<bool> ClubGlows = Roll.Bool().Ui("The club glows first (else the sword)");

    public static readonly Roll<bool> GlowsInRightHand = Roll.Bool().Ui("The glowing weapon is in his right hand (else left)");

    public static readonly Roll<bool> SecondClockwise = Roll.Bool().Ui("Second Brutish Swing from the next wall clockwise (else counterclockwise)");
}

public static class M7sStoneringersRollsExtensions
{
    extension(Rolls<M7sStoneringersRolls> rolls)
    {
        public float FirstWall => rolls.Get(FirstWall).RadiansFromNorth;
        public float SecondWall => rolls.Get(FirstWall).RadiansFromNorth + (rolls.Get(SecondClockwise) ? 1f : -1f) * System.MathF.PI / 2f;
        public bool ClubGlows => rolls.Get(ClubGlows);
        public float SafeSide => rolls.Get(GlowsInRightHand) ? 1f : -1f;
    }
}
