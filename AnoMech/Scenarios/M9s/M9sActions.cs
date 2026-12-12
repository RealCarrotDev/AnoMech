using System;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Scenarios.M9s.M9sConstants;

namespace AnoMech.Scenarios.M9s;

public static class M9sActions
{
    public static readonly EnemyAction HalfMoonLeftFirstA = HalfMoon(ActionId.HalfMoonLeftFirstA);
    public static readonly EnemyAction HalfMoonLeftFirstB = HalfMoon(ActionId.HalfMoonLeftFirstB);
    public static readonly EnemyAction HalfMoonRightFirstA = HalfMoon(ActionId.HalfMoonRightFirstA);
    public static readonly EnemyAction HalfMoonRightFirstB = HalfMoon(ActionId.HalfMoonRightFirstB);

    private static EnemyAction HalfMoon(uint id) => new(id)
    {
        Area = new() { Size = MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Half Moon cleaves one half of the arena, then the other: start on the side hit second, then cross",
    };
}
