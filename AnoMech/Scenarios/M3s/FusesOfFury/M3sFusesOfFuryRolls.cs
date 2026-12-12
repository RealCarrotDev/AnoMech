using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Scenarios.M3s.Fusedown;
using static AnoMech.Scenarios.M3s.FusesOfFury.M3sFusesOfFuryRolls;

namespace AnoMech.Scenarios.M3s.FusesOfFury;

public sealed class M3sFusesOfFuryRolls : RollsDefinition<M3sFusesOfFuryRolls>
{
    public static readonly Roll<FusePattern> Pattern = Roll.AnyOf<FusePattern>().Ui("Bombs");

    public static readonly Roll<int> FirstCardinal = Roll.OneOf(0, 1, 2, 3).Ui("First clone (N / E / S / W)");

    public static readonly Roll<bool> SecondClockwise = Roll.Bool().Ui("Second clone clockwise of the first");

    public static readonly Roll<bool> FirstRightFist = Roll.Bool().Ui("First clone raises its right fist");

    public static readonly Roll<bool> SecondRightFist = Roll.Bool().Ui("Second clone raises its right fist");

    public static readonly Roll<IReadOnlyList<int>> Chains = Roll.Shuffle(0, 1, 2, 3, 4, 5, 6, 7);
}

public static class M3sFusesOfFuryRollsExtensions
{
    extension(Rolls<M3sFusesOfFuryRolls> rolls)
    {
        public float Flip => rolls.Get(Pattern).NortheastLong ? 1f : -1f;
        public int FirstCardinal => rolls.Get(FirstCardinal);
        public int SecondCardinal => (rolls.FirstCardinal + (rolls.Get(SecondClockwise) ? 1 : 3)) % 4;
        public bool FirstRightFist => rolls.Get(FirstRightFist);
        public bool SecondRightFist => rolls.Get(SecondRightFist);

        public bool ChainedToFirst(PartyRole role) => rolls.Get(Chains).Take(4).Contains((int)role);
    }
}
