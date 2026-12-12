using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M1s.M1sConstants;

namespace AnoMech.Scenarios.M1s.Soulshade;

// M1S Nine Lives into Soulshade: Black Cat's One-two Paw swipes one half of the room then the other,
// Nine Lives keeps it, and the two Soulshades repeat it each along its own facing while Black Cat
// adds Quadruple Swipe (pair stacks) or Double Swipe (light-party stacks on the healers).
public sealed class M1sSoulshadeScenario : IScenario<M1sSoulshadeRolls>
{
    public string Name => "Soulshade";
    public IPhase Phase => M1sZone.BlackCat;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M1sSoulshadeAi()];

    public const float BossPawAt = 7.04f;
    public const float ShadePawAt = 31.42f;
    public const float SwipeAt = 38.47f;
    // UNVERIFIED: where the Soulshades stand; one cardinal, the other on a corner of the middle tiles.
    public const float CardinalShadeRadius = 10f;
    public const float IntercardinalShadeRadius = 14.14f;

    private SimWorld world = null!;
    private Rolls<M1sSoulshadeRolls> rolls = null!;
    private SimEnemy? blackCat, cardinalShade, intercardinalShade;

    public void Run(SimWorld worldParam, Rolls<M1sSoulshadeRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        world.EnforceArenaBoundary(new SquareArena(Floor.HalfWidth));
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M1sSoulshadeRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnBlackCat);
        world.Events.Add(2.00f, () => blackCat?.Cast(ActionId.NineLives, animationLock: 1.1f));
        world.Events.Add(BossPawAt, () => blackCat?.Cast(rolls.Paw.BossCast, animationLock: 1.1f));
        world.Events.Add(BossPawAt, () => blackCat?.CastFromHelper(rolls.Paw.BossFirst));
        world.Events.Add(BossPawAt, () => blackCat?.CastFromHelper(rolls.Paw.BossSecond));
        world.Events.Add(17.08f, () => blackCat?.Cast(ActionId.Soulshade, animationLock: 1.1f));
        world.Events.Add(20.10f, SpawnSoulshades);
        world.Events.Add(ShadePawAt, () => blackCat?.Cast(ActionId.NineLives, animationLock: 1.1f));
        world.Events.Add(ShadePawAt, () => ShadeSwipes(cardinalShade));
        world.Events.Add(ShadePawAt, () => ShadeSwipes(intercardinalShade));
        world.Events.Add(SwipeAt, () => blackCat?.Cast(rolls.SwipeKind.BossCast, animationLock: 1.1f));
        world.Events.Add(SwipeAt, SwipeStacks);
    }

    public static Placement ShadePlacement(float bearing, float radius, float facingBearing)
        => new(new Vector3(MathF.Sin(bearing), 0f, -MathF.Cos(bearing)) * radius, MathF.PI - facingBearing);

    private void SpawnBlackCat()
    {
        blackCat = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BlackCat,
            NameId: BNpcNameId.BlackCat,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, 0f)));
    }

    // UNVERIFIED: the Soulshade's BNpcBase; Copy Cat's shares Black Cat's model.
    private void SpawnSoulshades()
    {
        cardinalShade = SpawnShade(ShadePlacement(rolls.CardinalShadeBearing, CardinalShadeRadius, rolls.CardinalShadeFacingBearing));
        intercardinalShade = SpawnShade(ShadePlacement(rolls.IntercardinalShadeBearing, IntercardinalShadeRadius, rolls.IntercardinalShadeFacingBearing));
    }

    private SimEnemy? SpawnShade(Placement placement)
        => world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.CopyCat,
            NameId: BNpcNameId.Soulshade,
            Level: Level,
            EnemyList: EnemyListMode.Never,
            Placement: placement));

    private void ShadeSwipes(SimEnemy? shade)
    {
        if (shade is null) return;
        shade.Cast(rolls.Paw.CloneCast, animationLock: 1.1f);
        shade.CastFromHelper(rolls.Paw.CloneFirst, at: shade.Placement());
        shade.CastFromHelper(rolls.Paw.CloneSecond, at: shade.Placement());
    }

    private void SwipeStacks()
    {
        foreach (var role in rolls.SwipeTargets)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                blackCat?.CastFromHelper(rolls.SwipeKind.Stack, target, at: target.Placement());
    }
}
