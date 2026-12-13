using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M7s.SinisterSeeds.M7sSinisterSeedsRolls;

namespace AnoMech.Scenarios.M7s.SinisterSeeds;

public sealed class M7sSinisterSeedsRolls : RollsDefinition<M7sSinisterSeedsRolls>
{
    public static readonly Roll<bool> SeedsOnMelee = Roll.Bool().Ui("Seeds on tanks and melee (else healers and ranged)");
}

public static class M7sSinisterSeedsRollsExtensions
{
    extension(Rolls<M7sSinisterSeedsRolls> rolls)
    {
        public bool SeedsOnMelee => rolls.Get(SeedsOnMelee);
    }
}
