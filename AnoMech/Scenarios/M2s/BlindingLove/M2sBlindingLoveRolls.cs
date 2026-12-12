using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M2s.BlindingLove.M2sBlindingLoveRolls;

namespace AnoMech.Scenarios.M2s.BlindingLove;

// Sixteen groupbees come in at the edge, one every 1.2 seconds, each lining up on a player where they
// stand when it appears (UNVERIFIED: that the spots are spread round the edge and each player is
// picked twice).
public sealed class M2sBlindingLoveRolls : RollsDefinition<M2sBlindingLoveRolls>
{
    public static readonly Roll<bool> KillerSting = Roll.Bool().Ui("Tank buster is Killer Sting (shared)");

    public static readonly Roll<IReadOnlyList<int>> BeeSpots = Roll.Shuffle(0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15);

    public static readonly Roll<IReadOnlyList<int>> BeeTargets = Roll.Shuffle(0, 1, 2, 3, 4, 5, 6, 7, 0, 1, 2, 3, 4, 5, 6, 7);
}

public static class M2sBlindingLoveRollsExtensions
{
    extension(Rolls<M2sBlindingLoveRolls> rolls)
    {
        public bool KillerSting => rolls.Get(KillerSting);
        public IReadOnlyList<int> BeeSpots => rolls.Get(BeeSpots);
        public IReadOnlyList<int> BeeTargets => rolls.Get(BeeTargets);
    }
}
