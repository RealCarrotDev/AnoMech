using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.WateryGrave.M10sWateryGraveRolls;

namespace AnoMech.Scenarios.M10s.WateryGrave;

// UNVERIFIED: which intercardinals the bosses take; the log had them south, the guide says north.
public sealed class M10sWateryGraveRolls : RollsDefinition<M10sWateryGraveRolls>
{
    public static readonly Roll<bool> WaterWest = Roll.OneOf(true, false).Ui("Deep Blue starts west");
    public static readonly Roll<bool> South = Roll.OneOf(true, false).Ui("Bosses start south");
    public static readonly Roll<IReadOnlyList<int>> FirePicks = Roll.Repeat(6, Roll.OneOf(0, 1, 2, 3, 4, 5));
    public static readonly Roll<IReadOnlyList<int>> WaterOffsets = Roll.Repeat(6, Roll.OneOf(1, 2, 3, 4, 5));
}

public static class M10sWateryGraveRollsExtensions
{
    extension(Rolls<M10sWateryGraveRolls> rolls)
    {
        public bool WaterWest => rolls.Get(WaterWest);
        public bool South => rolls.Get(South);
        public IReadOnlyList<int> FirePicks => rolls.Get(FirePicks);
        public IReadOnlyList<int> WaterOffsets => rolls.Get(WaterOffsets);
    }
}
