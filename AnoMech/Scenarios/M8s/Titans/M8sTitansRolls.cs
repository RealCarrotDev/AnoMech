using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M8s.Titans.M8sTitansRolls;

namespace AnoMech.Scenarios.M8s.Titans;

public sealed class M8sTitansRolls : RollsDefinition<M8sTitansRolls>
{
    public static readonly Roll<Direction> Turn = Roll.AnyCardinal().Ui("Layout turned so the first pillar is at this cardinal");

    public static readonly Roll<bool> Mirrored = Roll.Bool().Ui("Layout mirrored");
}

public static class M8sTitansRollsExtensions
{
    extension(Rolls<M8sTitansRolls> rolls)
    {
        public float Turn => rolls.Get(Turn).RadiansFromNorth;
        public bool Mirrored => rolls.Get(Mirrored);
    }
}
