using AnoMech.Core.Game;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.ElectropeEdge.M4sElectropeEdgeRolls;

namespace AnoMech.Scenarios.M4s.ElectropeEdge;

// The two electromines hit only once share a side of the arena (one pull: the southern two), and
// Sidewise Spark cleaves one of the halves that splits them.
public sealed class M4sElectropeEdgeRolls : RollsDefinition<M4sElectropeEdgeRolls>
{
    public static readonly Roll<Direction> OnceSide = Roll.AnyCardinal().Ui("Electromines hit once on the");

    public static readonly Roll<bool> CleaveClockwise = Roll.Bool().Ui("Sidewise Spark cleaves the half clockwise of that side");

    public static readonly Roll<bool> EightStar = Roll.Bool().Ui("Eight Star (spread) instead of Four Star (pairs)");
}

public static class M4sElectropeEdgeRollsExtensions
{
    extension(Rolls<M4sElectropeEdgeRolls> rolls)
    {
        public float OnceBearing => rolls.Get(OnceSide).RadiansFromNorth;
        public bool CleaveClockwise => rolls.Get(CleaveClockwise);
        public bool EightStar => rolls.Get(EightStar);
    }
}
