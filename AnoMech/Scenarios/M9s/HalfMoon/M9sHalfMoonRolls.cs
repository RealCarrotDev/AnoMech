using AnoMech.Core.EnemyActions;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M9s.M9sConstants;
using static AnoMech.Scenarios.M9s.HalfMoon.M9sHalfMoonRolls;

namespace AnoMech.Scenarios.M9s.HalfMoon;

public sealed record MoonSide(string Label, uint BossCast, EnemyAction First, EnemyAction Second, bool StartsLeft) : IRollValue
{
    public static readonly MoonSide LeftFirst = new("Her left first", ActionId.HalfMoonLeftFirst,
        M9sActions.HalfMoonLeftFirstA, M9sActions.HalfMoonLeftFirstB, true);

    public static readonly MoonSide RightFirst = new("Her right first", ActionId.HalfMoonRightFirst,
        M9sActions.HalfMoonRightFirstA, M9sActions.HalfMoonRightFirstB, false);
}

public sealed class M9sHalfMoonRolls : RollsDefinition<M9sHalfMoonRolls>
{
    public static readonly Roll<MoonSide> Side = Roll.AnyOf<MoonSide>().Ui("Half Moon");

    public static readonly Roll<Direction> BossAt = Roll.AnyCardinal().Ui("Vamp Fatale's edge");
}

public static class M9sHalfMoonRollsExtensions
{
    extension(Rolls<M9sHalfMoonRolls> rolls)
    {
        public MoonSide Side => rolls.Get(Side);
        public float BossBearing => rolls.Get(BossAt).RadiansFromNorth;
    }
}
