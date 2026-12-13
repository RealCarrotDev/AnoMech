using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.Snaking.M10sSnakingRolls;

namespace AnoMech.Scenarios.M10s.Snaking;

public sealed class M10sSnakingRolls : RollsDefinition<M10sSnakingRolls>
{
    public static readonly Roll<bool> Closest = Roll.OneOf(true, false).Ui("Debuffs on each boss's closest four");
    public static readonly Roll<bool> Reverse = Roll.OneOf(false, true).Ui("Reverse Alley-oop");
}

public static class M10sSnakingRollsExtensions
{
    extension(Rolls<M10sSnakingRolls> rolls)
    {
        public bool Closest => rolls.Get(Closest);
        public bool Reverse => rolls.Get(Reverse);
    }
}
