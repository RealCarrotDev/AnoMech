using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.Slaughtershed.M12sSlaughtershedRolls;

namespace AnoMech.Scenarios.M12s.Slaughtershed;

// UNVERIFIED: only one Burst layout was logged (twice); the mirror is a guess.
public sealed class M12sSlaughtershedRolls : RollsDefinition<M12sSlaughtershedRolls>
{
    public static readonly Roll<bool> SupportsSpread = Roll.OneOf(true, false).Ui("The supports are marked to spread and a DPS gets the stack (else the reverse)");
    public static readonly Roll<int> StackOn = Roll.OneOf(0, 1, 2, 3).Ui("Stack on that role's player number");
    public static readonly Roll<bool> Mirrored = Roll.OneOf(false, true).Ui("Burst puddles mirrored east-west (the open corner is north-west)");
    public static readonly Roll<bool> Knuckles = Roll.OneOf(true, false).Ui("Arms: Raptor Knuckles knockbacks (else heads: Serpentine Scourge half-room cleaves)");
    public static readonly Roll<bool> WestFirst = Roll.OneOf(true, false).Ui("The west arm comes first");
}

public static class M12sSlaughtershedRollsExtensions
{
    extension(Rolls<M12sSlaughtershedRolls> rolls)
    {
        public bool SupportsSpread => rolls.Get(SupportsSpread);
        public int StackOn => rolls.Get(StackOn);
        public bool Mirrored => rolls.Get(Mirrored);
        public bool Knuckles => rolls.Get(Knuckles);
        public float First => rolls.Get(WestFirst) ? -1f : 1f;
    }
}
