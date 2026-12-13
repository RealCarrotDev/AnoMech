using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.Netherwrath.M12sNetherwrathRolls;

namespace AnoMech.Scenarios.M12s.Netherwrath;

public sealed class M12sNetherwrathRolls : RollsDefinition<M12sNetherwrathRolls>
{
    public static readonly Roll<bool> Near = Roll.Bool().Ui("Netherwrath Near (else Far)");
}

public static class M12sNetherwrathRollsExtensions
{
    extension(Rolls<M12sNetherwrathRolls> rolls)
    {
        public bool Near => rolls.Get(Near);
    }
}
