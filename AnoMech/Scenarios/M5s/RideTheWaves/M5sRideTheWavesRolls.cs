using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.RideTheWaves.M5sRideTheWavesRolls;

namespace AnoMech.Scenarios.M5s.RideTheWaves;

public sealed class M5sRideTheWavesRolls : RollsDefinition<M5sRideTheWavesRolls>
{
    public static readonly Roll<bool> StartWest = Roll.Bool().Ui("Waves open on the 2nd and 5th columns (else 4th and 7th)");

    public static readonly Roll<bool> EndWest = Roll.Bool().Ui("Waves close on the 2nd and 5th columns (else 4th and 7th)");

    public static readonly Roll<bool> QuarterFirst = Roll.Bool().Ui("Quarter Beats first (else Eighth)");

    public static readonly Roll<RoleGroup> QuarterTargets = Roll.SupportsOrDps().Ui("Quarter Beats on");
}

public static class M5sRideTheWavesRollsExtensions
{
    extension(Rolls<M5sRideTheWavesRolls> rolls)
    {
        public bool QuarterFirst => rolls.Get(QuarterFirst);
        public RoleGroup QuarterTargets => rolls.Get(QuarterTargets);

        // The western of the two safe columns in the wave row that entered at `index`: 1, 2 or 3,
        // the eastern one three further. A row between two lanes leaves both safe; this gives the new one.
        public int Lane(int index) => index switch
        {
            < 4 => rolls.Get(StartWest) ? 1 : 3,
            < 8 => 2,
            _ => rolls.Get(EndWest) ? 1 : 3,
        };

        public bool Safe(int index, int col)
        {
            var lanes = index switch
            {
                3 => new[] { rolls.Lane(0), 2 },
                7 => new[] { 2, rolls.Lane(8) },
                _ => new[] { rolls.Lane(index) },
            };
            foreach (var lane in lanes)
                if (col == lane || col == lane + 3) return true;
            return false;
        }
    }
}
