using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.Hustle.M5sHustleRolls;

namespace AnoMech.Scenarios.M5s.Hustle;

public sealed class M5sHustleRolls : RollsDefinition<M5sHustleRolls>
{
    public static readonly Roll<Direction> FirstSafe = Roll.AnyCardinal().Ui("First frogs leave safe");

    public static readonly Roll<Direction> SecondSafe = Roll.AnyCardinal().Ui("Second frogs leave safe");

    public static readonly Roll<Direction> BossFaces = Roll.AnyCardinal().Ui("Dancing Green then sweeps");

    public static readonly Roll<bool> Rows = Roll.Bool().Ui("Moonwalk bands run east-west (else north-south)");

    public static readonly Roll<bool> MiddleFirst = Roll.Bool().Ui("Moonwalk burns the middle first (else the outside)");

    public static readonly Roll<Direction> FinalSafe = Roll.AnyCardinal().Ui("Last frogs leave safe");

    public static readonly Roll<bool> FinalClockwise = Roll.Bool().Ui("Dancing Green's last sweep is clockwise of that");
}

public static class M5sHustleRollsExtensions
{
    extension(Rolls<M5sHustleRolls> rolls)
    {
        public float FirstSafe => rolls.Get(FirstSafe).RadiansFromNorth;
        public float SecondSafe => rolls.Get(SecondSafe).RadiansFromNorth;
        public float BossFaces => rolls.Get(BossFaces).RadiansFromNorth;
        public bool Rows => rolls.Get(Rows);
        public bool MiddleBurned(int floor) => rolls.Get(MiddleFirst) == (floor == 0);
        public float FinalSafe => rolls.Get(FinalSafe).RadiansFromNorth;
        public float FinalBossFaces => rolls.FinalSafe + (rolls.Get(FinalClockwise) ? 1f : -1f) * System.MathF.PI / 2f;
    }
}
