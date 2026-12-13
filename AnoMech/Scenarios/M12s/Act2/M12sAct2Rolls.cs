using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.Act2.M12sAct2Rolls;

namespace AnoMech.Scenarios.M12s.Act2;

// UNVERIFIED: only one layout of the ground towers was logged; the mirror is a guess.
public sealed class M12sAct2Rolls : RollsDefinition<M12sAct2Rolls>
{
    public static readonly Roll<bool> AlphaSupports = Roll.OneOf(true, false).Ui("Bonds of Flesh Alpha on the supports");
    public static readonly Roll<IReadOnlyList<int>> AlphaOrder = Roll.Shuffle(1, 2, 3, 4);
    public static readonly Roll<IReadOnlyList<int>> BetaOrder = Roll.Shuffle(1, 2, 3, 4);
    public static readonly Roll<int> FirstGap = Roll.OneOf(0, 1, 2, 3).Ui("First coil exit (N, W, S, E)");
    public static readonly Roll<bool> Mirrored = Roll.OneOf(false, true).Ui("Ground towers mirrored");
}

public static class M12sAct2RollsExtensions
{
    extension(Rolls<M12sAct2Rolls> rolls)
    {
        public bool AlphaSupports => rolls.Get(AlphaSupports);
        public IReadOnlyList<int> AlphaOrder => rolls.Get(AlphaOrder);
        public IReadOnlyList<int> BetaOrder => rolls.Get(BetaOrder);
        public int FirstGap => rolls.Get(FirstGap);
        public bool Mirrored => rolls.Get(Mirrored);
    }
}
