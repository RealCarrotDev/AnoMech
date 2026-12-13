using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.OrbitalOmen.M11sOrbitalOmenRolls;

namespace AnoMech.Scenarios.M11s.OrbitalOmen;

public sealed class M11sOrbitalOmenRolls : RollsDefinition<M11sOrbitalOmenRolls>
{
    public static readonly Roll<IReadOnlyList<int>> RowOrder = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<IReadOnlyList<int>> ColumnOrder = Roll.Shuffle(0, 1, 2, 3);
}

public static class M11sOrbitalOmenRollsExtensions
{
    extension(Rolls<M11sOrbitalOmenRolls> rolls)
    {
        public float RowZ(int set) => -15f + 10f * rolls.Get(RowOrder)[set];
        public float ColumnX(int set) => -15f + 10f * rolls.Get(ColumnOrder)[set];
    }
}
