using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.ArenaSplit.M10sArenaSplitRolls;

namespace AnoMech.Scenarios.M10s.ArenaSplit;

// UNVERIFIED: the take-off lanes (the log had the south one) and which roles Freaky Pyrotation picks.
public sealed class M10sArenaSplitRolls : RollsDefinition<M10sArenaSplitRolls>
{
    public static readonly Roll<bool> BlueEast = Roll.OneOf(true, false).Ui("Deep Blue jumps east");
    public static readonly Roll<bool> SwellEast = Roll.OneOf(true, false).Ui("Sick Swell from the east wall");
    public static readonly Roll<bool> Reverse = Roll.OneOf(false, true).Ui("Reverse Alley-oop");
    public static readonly Roll<float> Lane = Roll.OneOf(15f, -15f).Ui("Sickest Take-off lane");
    public static readonly Roll<bool> FreakyOnDps = Roll.OneOf(true, false).Ui("Freaky Pyrotation on the DPS");
}

public static class M10sArenaSplitRollsExtensions
{
    extension(Rolls<M10sArenaSplitRolls> rolls)
    {
        public bool BlueEast => rolls.Get(BlueEast);
        public bool SwellEast => rolls.Get(SwellEast);
        public bool Reverse => rolls.Get(Reverse);
        public float Lane => rolls.Get(Lane);
        public bool FreakyOnDps => rolls.Get(FreakyOnDps);
    }
}
