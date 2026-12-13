using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.Flatliner.M11sFlatlinerRolls;

namespace AnoMech.Scenarios.M11s.Flatliner;

public sealed class M11sFlatlinerRolls : RollsDefinition<M11sFlatlinerRolls>
{
    // UNVERIFIED: one tether in each tower pair.
    public static readonly Roll<bool> NorthWestFirstTethered = Roll.OneOf(true, false).Ui("North-west pair: tank/ranged tethered first");
    public static readonly Roll<bool> SouthWestFirstTethered = Roll.OneOf(true, false).Ui("South-west pair: healer tethered first");
    public static readonly Roll<bool> NorthEastFirstTethered = Roll.OneOf(true, false).Ui("North-east pair: tank tethered first");
    public static readonly Roll<bool> SouthEastFirstTethered = Roll.OneOf(true, false).Ui("South-east pair: healer tethered first");

    // UNVERIFIED: the same half on both platforms.
    public static readonly Roll<bool> MeteorainOnOuterHalf = Roll.OneOf(true, false).Ui("Meteorain lines on the outer halves");
}

public static class M11sFlatlinerRollsExtensions
{
    extension(Rolls<M11sFlatlinerRolls> rolls)
    {
        public bool MeteorainOnOuterHalf => rolls.Get(MeteorainOnOuterHalf);

        public bool FirstTethered(int pair) => pair switch
        {
            0 => rolls.Get(NorthWestFirstTethered),
            1 => rolls.Get(SouthWestFirstTethered),
            2 => rolls.Get(NorthEastFirstTethered),
            _ => rolls.Get(SouthEastFirstTethered),
        };
    }
}
