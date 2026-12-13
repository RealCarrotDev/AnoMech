using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M6s.River.M6sRiverRolls;

namespace AnoMech.Scenarios.M6s.River;

public sealed class M6sRiverRolls : RollsDefinition<M6sRiverRolls>
{
    public static readonly Roll<bool> Fire = Roll.Bool().Ui("Double Style: Taste of Fire (else Taste of Thunder)");
}

public static class M6sRiverRollsExtensions
{
    extension(Rolls<M6sRiverRolls> rolls)
    {
        public bool Fire => rolls.Get(Fire);
    }
}
