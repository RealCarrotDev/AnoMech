using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.DeepCut.M5sDeepCutRolls;

namespace AnoMech.Scenarios.M5s.DeepCut;

public sealed class M5sDeepCutRolls : RollsDefinition<M5sDeepCutRolls>
{
    public static readonly Roll<Direction> Facing = Roll.AnyCardinal().Ui("Dancing Green faces");
}

public static class M5sDeepCutRollsExtensions
{
    extension(Rolls<M5sDeepCutRolls> rolls)
    {
        public float FacingBearing => rolls.Get(Facing).RadiansFromNorth;
    }
}
