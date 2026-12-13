using System;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M9s.M9sConstants;

namespace AnoMech.Scenarios.M9s;

public static class M9sActions
{
    public static readonly EnemyAction HalfMoonLeftFirstA = HalfMoon(ActionId.HalfMoonLeftFirstA);
    public static readonly EnemyAction HalfMoonLeftFirstB = HalfMoon(ActionId.HalfMoonLeftFirstB);
    public static readonly EnemyAction HalfMoonRightFirstA = HalfMoon(ActionId.HalfMoonRightFirstA);
    public static readonly EnemyAction HalfMoonRightFirstB = HalfMoon(ActionId.HalfMoonRightFirstB);

    public static readonly EnemyAction AetherlettingCone = new(ActionId.AetherlettingCone)
    {
        Area = new() { Size = MathF.PI / 8f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Aetherletting's cones fire in opposite pairs, turning 45° each time: stand in a slice that has already fired",
    };

    public static readonly EnemyAction AetherlettingSpread = new(ActionId.AetherlettingSpread)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Aetherletting marks two players at a time: drop the puddle away from everyone else",
    };

    public static readonly EnemyAction AetherlettingPlus = new(ActionId.AetherlettingCross)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Each Aetherletting puddle bursts into a cross 10 wide: drop it clear of the middle's lines, then stand in the exact middle",
    };

    public static readonly EnemyAction AetherlettingX = AetherlettingPlus with { Area = new() { Rotation = MathF.PI / 4f } };

    private static EnemyAction HalfMoon(uint id) => new(id)
    {
        Area = new() { Size = MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Half Moon cleaves one half of the arena, then the other: start on the side hit second, then cross",
    };
}
