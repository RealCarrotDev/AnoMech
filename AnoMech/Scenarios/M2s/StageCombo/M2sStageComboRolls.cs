using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M2s.M2sConstants;
using static AnoMech.Scenarios.M2s.StageCombo.M2sStageComboRolls;

namespace AnoMech.Scenarios.M2s.StageCombo;

public sealed record StageCombo(string Label, uint BossCast, bool DonutFirst) : IRollValue
{
    public static readonly StageCombo Centerstage = new("Centerstage (donut, plus, circle)", ActionId.CenterstageCombo, true);
    public static readonly StageCombo Outerstage = new("Outerstage (circle, plus, donut)", ActionId.OuterstageCombo, false);
}

public sealed class M2sStageComboRolls : RollsDefinition<M2sStageComboRolls>
{
    public static readonly Roll<StageCombo> Combo = Roll.AnyOf<StageCombo>().Ui("Combo");
}

public static class M2sStageComboRollsExtensions
{
    extension(Rolls<M2sStageComboRolls> rolls)
    {
        public StageCombo Combo => rolls.Get(Combo);
    }
}
