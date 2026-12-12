using System.Collections.Generic;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M2s.RottenHeart.M2sRottenHeartRolls;

namespace AnoMech.Scenarios.M2s.RottenHeart;

// Rotten Heart pairs the party up at random, one Beeloved Venom: α and one β in each pair, the pairs'
// debuffs running 12, 28, 44 and 60 seconds.
public sealed class M2sRottenHeartRolls : RollsDefinition<M2sRottenHeartRolls>
{
    public static readonly Roll<bool> KillerSting = Roll.Bool().Ui("Tank buster is Killer Sting (shared)");

    public static readonly Roll<IReadOnlyList<int>> Order = Roll.Shuffle(0, 1, 2, 3, 4, 5, 6, 7);
}

public static class M2sRottenHeartRollsExtensions
{
    extension(Rolls<M2sRottenHeartRolls> rolls)
    {
        public bool KillerSting => rolls.Get(KillerSting);

        public (PartyRole Alpha, PartyRole Beta) Pair(int pair)
            => ((PartyRole)rolls.Get(Order)[2 * pair], (PartyRole)rolls.Get(Order)[2 * pair + 1]);
    }
}
