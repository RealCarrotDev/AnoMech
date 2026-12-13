using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M9s.Coffinmaker.M9sCoffinmakerRolls;

namespace AnoMech.Scenarios.M9s.Coffinmaker;

public sealed record CoffinColumn(string Label, int Index) : IRollValue
{
    public static readonly CoffinColumn West = new("West column", 0);
    public static readonly CoffinColumn InnerWest = new("Inner west column", 1);
    public static readonly CoffinColumn InnerEast = new("Inner east column", 2);
    public static readonly CoffinColumn East = new("East column", 3);
}

public sealed class M9sCoffinmakerRolls : RollsDefinition<M9sCoffinmakerRolls>
{
    public static readonly Roll<bool> BossEast = Roll.Bool().Ui("Vamp Fatale casts Half Moon from the east wall (else west)");

    public static readonly Roll<CoffinColumn> Safe1 = Roll.AnyOf<CoffinColumn>().Ui("First Coffinfiller: the column that never glows");
    public static readonly Roll<bool> LeftFirst1 = Roll.Bool().Ui("First Half Moon: her left first (else right)");
    public static readonly Roll<CoffinColumn> Safe2 = Roll.AnyOf<CoffinColumn>().Ui("Second Coffinfiller: the column that never glows");
    public static readonly Roll<bool> LeftFirst2 = Roll.Bool().Ui("Second Half Moon: her left first (else right)");
    public static readonly Roll<CoffinColumn> Safe3 = Roll.AnyOf<CoffinColumn>().Ui("Third Coffinfiller: the column that never glows");
    public static readonly Roll<bool> LeftFirst3 = Roll.Bool().Ui("Third Half Moon: her left first (else right)");
    public static readonly Roll<CoffinColumn> Safe4 = Roll.AnyOf<CoffinColumn>().Ui("Last Coffinfiller, Half Moon from the rear: the column safe from the first pair");
}

public static class M9sCoffinmakerRollsExtensions
{
    extension(Rolls<M9sCoffinmakerRolls> rolls)
    {
        public bool BossEast => rolls.Get(BossEast);

        public int SafeColumn(int cycle) => rolls.Get(cycle switch { 0 => Safe1, 1 => Safe2, 2 => Safe3, _ => Safe4 }).Index;

        public bool LeftFirst(int cycle) => cycle switch
        {
            0 => rolls.Get(LeftFirst1),
            1 => rolls.Get(LeftFirst2),
            2 => rolls.Get(LeftFirst3),
            _ => rolls.SafeColumn(3) >= 2,
        };

        public int[] FirstPair(int cycle)
        {
            var safe = rolls.SafeColumn(cycle);
            return cycle < 3 ? [(safe + 1) % 4, (safe + 3) % 4] : [safe ^ 1, 3 - safe];
        }

        public int Third(int cycle) => cycle < 3 ? (rolls.SafeColumn(cycle) + 2) % 4 : rolls.SafeColumn(cycle);

        public int SecondSafeColumn(int cycle) => cycle < 3 ? rolls.SafeColumn(cycle) : 3 - (rolls.SafeColumn(cycle) ^ 1);
    }
}
