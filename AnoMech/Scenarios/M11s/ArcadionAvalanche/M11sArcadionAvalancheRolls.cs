using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.ArcadionAvalanche.M11sArcadionAvalancheRolls;

namespace AnoMech.Scenarios.M11s.ArcadionAvalanche;

public sealed class M11sArcadionAvalancheRolls : RollsDefinition<M11sArcadionAvalancheRolls>
{
    public static readonly Roll<int> WestStack = Roll.OneOf(0, 1, 2, 3).Ui("West stack target (light party 1 member)");
    public static readonly Roll<int> EastStack = Roll.OneOf(0, 1, 2, 3).Ui("East stack target (light party 2 member)");
    public static readonly Roll<bool> GrabsEast = Roll.OneOf(true, false).Ui("Grabs the east platform");
    public static readonly Roll<bool> SwingsFromNorth = Roll.OneOf(true, false).Ui("Swings from the north");
}

public static class M11sArcadionAvalancheRollsExtensions
{
    extension(Rolls<M11sArcadionAvalancheRolls> rolls)
    {
        public int WestStack => rolls.Get(WestStack);
        public int EastStack => rolls.Get(EastStack);
        public float GrabbedSide => rolls.Get(GrabsEast) ? 1f : -1f;
        public float SwingSide => rolls.Get(SwingsFromNorth) ? -1f : 1f;
    }
}
