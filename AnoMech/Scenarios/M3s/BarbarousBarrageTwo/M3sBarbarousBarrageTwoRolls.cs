using AnoMech.Core.Game;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M3s.BarbarousBarrageTwo.M3sBarbarousBarrageTwoRolls;

namespace AnoMech.Scenarios.M3s.BarbarousBarrageTwo;

// UNVERIFIED: that the wall is independent of the towers; one log had north and south towers and a
// charge from the east.
public sealed class M3sBarbarousBarrageTwoRolls : RollsDefinition<M3sBarbarousBarrageTwoRolls>
{
    public static readonly Roll<bool> NorthSouth = Roll.Bool().Ui("Four-player towers north and south");

    public static readonly Roll<Direction> Wall = Roll.AnyCardinal().Ui("Brute Bomber charges from");

    public static readonly Roll<bool> FirstRightFist = Roll.Bool().Ui("First charge with the right fist");

    public static readonly Roll<bool> SecondRightFist = Roll.Bool().Ui("Charge back with the right fist");
}

public static class M3sBarbarousBarrageTwoRollsExtensions
{
    extension(Rolls<M3sBarbarousBarrageTwoRolls> rolls)
    {
        public bool NorthSouth => rolls.Get(NorthSouth);
        public float WallBearing => rolls.Get(Wall).RadiansFromNorth;
        public bool FirstRightFist => rolls.Get(FirstRightFist);
        public bool SecondRightFist => rolls.Get(SecondRightFist);
    }
}
