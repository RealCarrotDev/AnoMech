using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.FlameSlash.M4sFlameSlashRolls;

namespace AnoMech.Scenarios.M4s.FlameSlash;

// Swords are numbered north to south. Each column's order lists the sword spared at each of its
// four Chain Lightning steps.
public sealed class M4sFlameSlashRolls : RollsDefinition<M4sFlameSlashRolls>
{
    public static readonly Roll<bool> WestFirst = Roll.Bool().Ui("Chain Lightning starts in the west column");

    public static readonly Roll<IReadOnlyList<int>> WestSpared = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<IReadOnlyList<int>> EastSpared = Roll.Shuffle(0, 1, 2, 3);
}

public static class M4sFlameSlashRollsExtensions
{
    extension(Rolls<M4sFlameSlashRolls> rolls)
    {
        public bool WestFirst => rolls.Get(WestFirst);
        public IReadOnlyList<int> WestSpared => rolls.Get(WestSpared);
        public IReadOnlyList<int> EastSpared => rolls.Get(EastSpared);

        public bool StepIsWest(int step) => (step % 2 == 0) == rolls.WestFirst;
        public int Spared(int step) => (rolls.StepIsWest(step) ? rolls.WestSpared : rolls.EastSpared)[step / 2];
    }
}
