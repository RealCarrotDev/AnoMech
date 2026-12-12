using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M3s.BarbarousBarrage.M3sBarbarousBarrageRolls;

namespace AnoMech.Scenarios.M3s.BarbarousBarrage;

// The four-player towers stand north and south or east and west. Brute Bomber lands a few yalms off
// centre and faces an intercardinal for Murderous Mist (UNVERIFIED: both, from one pull).
public sealed class M3sBarbarousBarrageRolls : RollsDefinition<M3sBarbarousBarrageRolls>
{
    public static readonly Roll<bool> NorthSouth = Roll.Bool().Ui("Four-player towers north and south");

    public static readonly Roll<int> LandingBearing = Roll.OneOf(0, 1, 2, 3, 4, 5, 6, 7).Ui("Landing direction (eighths from north)");

    public static readonly Roll<int> MistFacing = Roll.OneOf(0, 1, 2, 3).Ui("Mist faces NE / SE / SW / NW");
}

public static class M3sBarbarousBarrageRollsExtensions
{
    extension(Rolls<M3sBarbarousBarrageRolls> rolls)
    {
        public bool NorthSouth => rolls.Get(NorthSouth);
        public float LandingBearing => rolls.Get(LandingBearing) * System.MathF.PI / 4f;
        public float MistBearing => (2 * rolls.Get(MistFacing) + 1) * System.MathF.PI / 4f;
    }
}
