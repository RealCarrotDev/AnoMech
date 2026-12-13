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

    public static readonly EnemyAction BloodyBondageParty = new(ActionId.BloodyBondageParty)
    {
        Effects = [Damage(split: Exactly(4))],
        DeathExplanation = "Undead Deathmatch's towers each take exactly four: light party 1 north, light party 2 south",
    };

    public static readonly EnemyAction SanguineScratchFirst = new(ActionId.SanguineScratchFirst)
    {
        Area = new() { Size = MathF.PI / 12f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Sanguine Scratch's cones repeat 22.5° over every 2.5 s: step into the slice just hit, the way the bat travels",
    };

    public static readonly EnemyAction SanguineScratchRepeat = SanguineScratchFirst with { ActionId = ActionId.SanguineScratchRepeat };

    public static readonly EnemyAction BreakdownDrop = new(ActionId.BreakdownDrop)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Breakdown Drop is a circle on the bat: leave it for the boss's hitbox",
    };

    public static readonly EnemyAction BreakwingBeat = new(ActionId.BreakwingBeat)
    {
        Area = new() { Size = 4f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Breakwing Beat is a donut around the bat: stand right on it",
    };

    public static readonly EnemyAction DeadWake = new(ActionId.DeadWake)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Dead Wake: the Coffinmaker rolls forward a row, crushing whoever is still in it",
    };

    public static readonly EnemyAction CoffinfillerLong = Coffinfiller(ActionId.CoffinfillerLong);
    public static readonly EnemyAction CoffinfillerMedium = Coffinfiller(ActionId.CoffinfillerMedium);
    public static readonly EnemyAction CoffinfillerShort = Coffinfiller(ActionId.CoffinfillerShort);

    private static EnemyAction Coffinfiller(uint id) => new(id)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Coffinfiller: two of the Coffinmaker's columns fire, then a third: stand in the column that never glows",
    };

    private static EnemyAction HalfMoon(uint id) => new(id)
    {
        Area = new() { Size = MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Half Moon cleaves one half of the arena, then the other: start on the side hit second, then cross",
    };
}
