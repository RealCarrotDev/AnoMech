using System.Collections.Generic;
using AnoMech.Core.Game;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.LightningCage.M4sLightningCageRolls;

namespace AnoMech.Scenarios.M4s.LightningCage;

// In each role group one long debuff is hit once and one twice, one short debuff twice and one three
// times (UNVERIFIED: the guide gives the ranges, not that every count appears). The cage takes one of
// four turns of the same pattern, each time.
public sealed class M4sLightningCageRolls : RollsDefinition<M4sLightningCageRolls>
{
    public static readonly Roll<IReadOnlyList<int>> Supports = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<IReadOnlyList<int>> Dps = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<int> FirstCage = Roll.OneOf(0, 1, 2, 3).Ui("First cage's safe square (N / E / S / W)");

    public static readonly Roll<int> SecondCage = Roll.OneOf(0, 1, 2, 3).Ui("Second cage's safe square (N / E / S / W)");

    public static readonly Roll<Direction> Cleaved = Roll.AnyCardinal().Ui("Sidewise Spark cleaves the");

    public static readonly Roll<bool> EightStar = Roll.Bool().Ui("Eight Star (spread) instead of Four Star (pairs)");
}

public static class M4sLightningCageRollsExtensions
{
    extension(Rolls<M4sLightningCageRolls> rolls)
    {
        public IReadOnlyList<int> SupportOrder => rolls.Get(Supports);
        public IReadOnlyList<int> DpsOrder => rolls.Get(Dps);
        public int FirstCage => rolls.Get(FirstCage);
        public int SecondCage => rolls.Get(SecondCage);
        public float CleavedBearing => rolls.Get(Cleaved).RadiansFromNorth;
        public bool EightStar => rolls.Get(EightStar);
    }
}
