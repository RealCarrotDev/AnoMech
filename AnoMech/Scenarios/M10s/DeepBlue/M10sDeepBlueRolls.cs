using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.DeepBlue.M10sDeepBlueRolls;

namespace AnoMech.Scenarios.M10s.DeepBlue;

public sealed class M10sDeepBlueRolls : RollsDefinition<M10sDeepBlueRolls>
{
    public static readonly Roll<Direction> Wall = Roll.AnyCardinal().Ui("Sick Swell tethers Deep Blue to this wall");

    public static readonly Roll<bool> Spread = Roll.Bool().Ui("Eight orbs: spread (else two orbs: light party stacks)");

    public static readonly Roll<bool> Reverse = Roll.Bool().Ui("Reverse Alley-oop (else Alley-oop Double-dip)");

    public static readonly Roll<Direction> Facing = Roll.AnyCardinal().Ui("Deep Blue faces this way for the Alley-oop");
}

public static class M10sDeepBlueRollsExtensions
{
    extension(Rolls<M10sDeepBlueRolls> rolls)
    {
        public float Wall => rolls.Get(Wall).RadiansFromNorth;
        public bool Spread => rolls.Get(Spread);
        public bool Reverse => rolls.Get(Reverse);
        public float Facing => rolls.Get(Facing).RadiansFromNorth;
    }
}
