using AnoMech.Core.EnemyActions;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M8s.M8sConstants;
using static AnoMech.Scenarios.M8s.Reign.M8sReignRolls;

namespace AnoMech.Scenarios.M8s.Reign;

public sealed record ReignKind(string Label, uint BossCast, EnemyAction HeadPuddle, uint Leap, uint Land, EnemyAction Dash,
    EnemyAction Finisher, float LandingRadius, bool Cleave) : IRollValue
{
    public static readonly ReignKind Eminent = new("Eminent (cleave back, stay close)", ActionId.EminentReign,
        M8sActions.EminentHeadPuddle, ActionId.EminentLeap, ActionId.EminentLand, M8sActions.EminentDash,
        M8sActions.EminentCleave, 7.5f, true);

    public static readonly ReignKind Revolutionary = new("Revolutionary (burst, go far)", ActionId.RevolutionaryReign,
        M8sActions.RevolutionaryHeadPuddle, ActionId.RevolutionaryLeap, ActionId.RevolutionaryLand, M8sActions.RevolutionaryDash,
        M8sActions.RevolutionaryBurst, 7f, false);
}

// The three wolf heads form a triangle pointing north or south; one of them glows.
public sealed class M8sReignRolls : RollsDefinition<M8sReignRolls>
{
    public static readonly Roll<ReignKind> Kind = Roll.AnyOf<ReignKind>().Ui("Reign");

    public static readonly Roll<int> HeadDegrees = Roll.OneOf(0, 60, 120, 180, 240, 300).Ui("Glowing head (degrees from north)");
}

public static class M8sReignRollsExtensions
{
    extension(Rolls<M8sReignRolls> rolls)
    {
        public ReignKind Kind => rolls.Get(Kind);
        public float HeadBearing => rolls.Get(HeadDegrees) * System.MathF.PI / 180f;
    }
}
