using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.InsaneAir.M10sInsaneAirRolls;

namespace AnoMech.Scenarios.M10s.InsaneAir;

// UNVERIFIED: only one board sequence was logged; the others here are it turned and mirrored.
public sealed class M10sInsaneAirRolls : RollsDefinition<M10sInsaneAirRolls>
{
    public static readonly Roll<int> QuarterTurns = Roll.OneOf(0, 1, 2, 3).Ui("Layout quarter turns");
    public static readonly Roll<bool> Mirrored = Roll.OneOf(false, true).Ui("Layout mirrored");
}

public static class M10sInsaneAirRollsExtensions
{
    extension(Rolls<M10sInsaneAirRolls> rolls)
    {
        public int QuarterTurns => rolls.Get(QuarterTurns);
        public bool Mirrored => rolls.Get(Mirrored);
    }
}
