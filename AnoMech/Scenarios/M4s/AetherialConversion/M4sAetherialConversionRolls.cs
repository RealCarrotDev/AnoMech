using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.AetherialConversion.M4sAetherialConversionRolls;

namespace AnoMech.Scenarios.M4s.AetherialConversion;

public sealed class M4sAetherialConversionRolls : RollsDefinition<M4sAetherialConversionRolls>
{
    public static readonly Roll<bool> Fire = Roll.Bool().Ui("Tails store fire (else water)");

    public static readonly Roll<bool> WestFirst = Roll.Bool().Ui("West tail goes first");
}

public static class M4sAetherialConversionRollsExtensions
{
    extension(Rolls<M4sAetherialConversionRolls> rolls)
    {
        public bool Fire => rolls.Get(Fire);
        public bool WestFirst => rolls.Get(WestFirst);
        public float FirstSide => rolls.WestFirst ? -1f : 1f;
    }
}
