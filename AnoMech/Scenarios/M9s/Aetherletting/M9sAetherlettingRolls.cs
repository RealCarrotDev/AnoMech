using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M9s.Aetherletting.M9sAetherlettingRolls;

namespace AnoMech.Scenarios.M9s.Aetherletting;

public sealed class M9sAetherlettingRolls : RollsDefinition<M9sAetherlettingRolls>
{
    public static readonly Roll<Direction> FirstCone = Roll.AnyDirection().Ui("The first pair of cones points this way (and opposite)");

    public static readonly Roll<bool> Clockwise = Roll.Bool().Ui("The cones turn clockwise (else counterclockwise)");

    public static readonly Roll<bool> FirstPlus = Roll.Bool().Ui("The first pair drops plus-shaped crosses (then X and plus alternate; else X first)");
}

public static class M9sAetherlettingRollsExtensions
{
    extension(Rolls<M9sAetherlettingRolls> rolls)
    {
        public int FirstSlice => (int)System.MathF.Round(rolls.Get(FirstCone).RadiansFromNorth / (System.MathF.PI / 4f)) % 4;
        public int Turn => rolls.Get(Clockwise) ? 1 : -1;
        public bool PlusOnSet(int set) => rolls.Get(FirstPlus) == (set % 2 == 0);

        public int WaveOf(int slice) => ((slice - rolls.FirstSlice) * rolls.Turn % 4 + 4) % 4;
    }
}
