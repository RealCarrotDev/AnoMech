using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M6s.Wingmark.M6sWingmarkRolls;

namespace AnoMech.Scenarios.M6s.Wingmark;

public sealed class M6sWingmarkRolls : RollsDefinition<M6sWingmarkRolls>
{
    public static readonly Roll<Direction> SafeCorner = Roll.AnyIntercardinal().Ui("Corner the two summons leave safe");

    public static readonly Roll<int> Summons = Roll.OneOf(0, 1, 2, 3).Ui("Summons: 0 succubus + bomb, 1 morbol + winged bomb, 2 and 3 their mirrors");

    public static readonly Roll<bool> Pairs = Roll.Bool().Ui("Color Clash: four shots, support pairs (else two, healer stacks)");
}

public static class M6sWingmarkRollsExtensions
{
    extension(Rolls<M6sWingmarkRolls> rolls)
    {
        public Direction SafeCorner => rolls.Get(SafeCorner);
        public int Summons => rolls.Get(Summons);
        public bool Pairs => rolls.Get(Pairs);
    }
}
