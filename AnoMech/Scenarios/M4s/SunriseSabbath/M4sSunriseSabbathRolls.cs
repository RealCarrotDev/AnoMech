using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.SunriseSabbath.M4sSunriseSabbathRolls;
using static AnoMech.Scenarios.M4s.SunriseSabbath.SunriseCharge;

namespace AnoMech.Scenarios.M4s.SunriseSabbath;

public sealed record SunriseCharge(string Label, bool Positron, bool Short) : IRollValue
{
    public static readonly SunriseCharge ShortPositron = new("Short Positron", true, true);
    public static readonly SunriseCharge ShortNegatron = new("Short Negatron", false, true);
    public static readonly SunriseCharge LongPositron = new("Long Positron", true, false);
    public static readonly SunriseCharge LongNegatron = new("Long Negatron", false, false);
}

// Opposite cannons fire the same charge and all four swap for the second set.
// UNVERIFIED: towers north and south; logs only showed them east and west.
public sealed class M4sSunriseSabbathRolls : RollsDefinition<M4sSunriseSabbathRolls>
{
    public static readonly Assignment<SunriseCharge> Charges = Roll
        .Assign(ShortPositron, ShortPositron, ShortNegatron, ShortNegatron, LongPositron, LongPositron, LongNegatron, LongNegatron)
        .Ui("Charge");

    public static readonly Roll<bool> NorthwestPositronFirst = Roll.Bool().Ui("North-west cannon fires Positron first");

    public static readonly Roll<bool> FirstTowersAcross = Roll.Bool().Ui("First towers east and west");

    public static readonly Roll<bool> SecondTowersAcross = Roll.Bool().Ui("Second towers east and west");

    public static readonly Roll<bool> SidesCleaved = Roll.Bool().Ui("Wicked Special cleaves the sides");
}

public static class M4sSunriseSabbathRollsExtensions
{
    extension(Rolls<M4sSunriseSabbathRolls> rolls)
    {
        public Assigned<SunriseCharge> Charges => rolls.Get(Charges);
        public bool NorthwestPositronFirst => rolls.Get(NorthwestPositronFirst);
        public bool FirstTowersAcross => rolls.Get(FirstTowersAcross);
        public bool SecondTowersAcross => rolls.Get(SecondTowersAcross);
        public bool SidesCleaved => rolls.Get(SidesCleaved);

        public bool TowersAcross(int round) => round == 0 ? rolls.FirstTowersAcross : rolls.SecondTowersAcross;

        // Cannons are numbered clockwise from north-west.
        public bool CannonPositron(int round, int cannon) => rolls.NorthwestPositronFirst ^ (round == 1) ^ (cannon % 2 == 1);
    }
}
