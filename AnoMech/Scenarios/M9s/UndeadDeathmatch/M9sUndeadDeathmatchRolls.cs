using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M9s.UndeadDeathmatch.M9sUndeadDeathmatchRolls;

namespace AnoMech.Scenarios.M9s.UndeadDeathmatch;

public sealed class M9sUndeadDeathmatchRolls : RollsDefinition<M9sUndeadDeathmatchRolls>
{
    public static readonly Roll<bool> Clockwise = Roll.Bool().Ui("The bats travel clockwise (else counterclockwise)");

    public static readonly Roll<bool> Donut = Roll.Bool().Ui("The bats end with Breakwing Beat, a donut (else Breakdown Drop, a circle)");
}

public static class M9sUndeadDeathmatchRollsExtensions
{
    extension(Rolls<M9sUndeadDeathmatchRolls> rolls)
    {
        public float Turn => rolls.Get(Clockwise) ? 1f : -1f;
        public bool Donut => rolls.Get(Donut);
    }
}
