using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Scenarios.M10s.InsaneAir;
using static AnoMech.Scenarios.M10s.InsaneAir2.M10sInsaneAir2Rolls;

namespace AnoMech.Scenarios.M10s.InsaneAir2;

// UNVERIFIED: only one board sequence was logged (stack, spread, buster, spread); here the buster
// round and the other boards are rolled, and the layout turned and mirrored.
public sealed class M10sInsaneAir2Rolls : RollsDefinition<M10sInsaneAir2Rolls>
{
    public static readonly Roll<int> QuarterTurns = Roll.OneOf(0, 1, 2, 3).Ui("Layout quarter turns");
    public static readonly Roll<bool> Mirrored = Roll.OneOf(false, true).Ui("Layout mirrored");
    public static readonly Roll<bool> Closest = Roll.OneOf(true, false).Ui("Debuffs on each boss's closest four");
    public static readonly Roll<int> BusterRound = Roll.OneOf(0, 1, 2, 3).Ui("Vertical round");
    public static readonly Roll<IReadOnlyList<Board>> Others = Roll.Repeat(3, Roll.OneOf(Board.Spread, Board.Stack));
}

public static class M10sInsaneAir2RollsExtensions
{
    extension(Rolls<M10sInsaneAir2Rolls> rolls)
    {
        public int QuarterTurns => rolls.Get(QuarterTurns);
        public bool Mirrored => rolls.Get(Mirrored);
        public bool Closest => rolls.Get(Closest);
        public int BusterRound => rolls.Get(BusterRound);
        public IReadOnlyList<Board> Others => rolls.Get(Others);
    }
}
