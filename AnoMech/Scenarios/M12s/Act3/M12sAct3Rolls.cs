using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.Act3.M12sAct3Rolls;

namespace AnoMech.Scenarios.M12s.Act3;

public sealed class M12sAct3Rolls : RollsDefinition<M12sAct3Rolls>
{
    public static readonly Roll<bool> Cardinal = Roll.OneOf(true, false).Ui("Bring Down the House leaves the cardinal platforms (else the intercardinal ones)");
    public static readonly Roll<IReadOnlyList<int>> SupportCells = Roll.Shuffle(0, 1, 2, 3);
    public static readonly Roll<IReadOnlyList<int>> DpsCells = Roll.Shuffle(0, 1, 2, 3);
}

public static class M12sAct3RollsExtensions
{
    extension(Rolls<M12sAct3Rolls> rolls)
    {
        public bool Cardinal => rolls.Get(Cardinal);
        public IReadOnlyList<int> SupportCells => rolls.Get(SupportCells);
        public IReadOnlyList<int> DpsCells => rolls.Get(DpsCells);
    }
}
