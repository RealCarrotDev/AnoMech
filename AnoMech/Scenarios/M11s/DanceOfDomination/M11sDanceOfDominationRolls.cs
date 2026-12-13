using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.DanceOfDomination.M11sDanceOfDominationRolls;

namespace AnoMech.Scenarios.M11s.DanceOfDomination;

// The logged pull had three east-west lines, a north-south line in the west and both diagonals.
// UNVERIFIED: the other layouts are that one turned by quarter turns.
public sealed class M11sDanceOfDominationRolls : RollsDefinition<M11sDanceOfDominationRolls>
{
    public static readonly Roll<int> QuarterTurns = Roll.OneOf(0, 1, 2, 3).Ui("Layout quarter turns clockwise");

    // UNVERIFIED: which four players get the partner stacks.
    public static readonly Roll<bool> StacksOnSupports = Roll.OneOf(true, false).Ui("Stacks on supports");
}

public static class M11sDanceOfDominationRollsExtensions
{
    extension(Rolls<M11sDanceOfDominationRolls> rolls)
    {
        public int QuarterTurns => rolls.Get(QuarterTurns);
        public bool StacksOnSupports => rolls.Get(StacksOnSupports);
    }
}
