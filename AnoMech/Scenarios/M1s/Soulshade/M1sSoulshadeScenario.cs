using System;
using System.Collections.Generic;
using System.Linq;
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
// adds Quadruple Swipe (pair stacks) or Double Swipe (light-party stacks on the healers). Black Cat
// then hands that Swipe to a new Soulshade and leaps ten yalms aside into Quadruple Crossing; the
// Swipe goes off again as the last cones land.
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
    public const float LeapAt = 57.30f;
    public const float LeapingConesAt = 58.10f;
    public const float LeapingConesEvery = 2.90f;
    public const float StoredSwipeAt = 61.90f;
    private const float LateConesAfter = 4.33f;
    private const float LeapDistance = 10f;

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
        world.Events.Add(46.20f, () => blackCat?.Cast(ActionId.Soulshade, animationLock: 1.1f));
        world.Events.Add(51.20f, () => blackCat?.Cast(rolls.LeapsLeft ? ActionId.LeapingQuadrupleCrossingLeft : ActionId.LeapingQuadrupleCrossingRight, animationLock: 1.1f));
        world.Events.Add(LeapAt, () => blackCat?.TeleportTo(new Placement(LeapSpot(rolls.LeapsLeft), 0f)));
        world.Events.Add(LeapingConesAt, LeapingConesAtTheNearestFour);
        world.Events.Add(LeapingConesAt + 1.31f, () => blackCat?.Cast(ActionId.LeapingQuadrupleCrossingSecond, animationLock: 1.1f));
        world.Events.Add(LeapingConesAt + LeapingConesEvery, LeapingConesAtTheNearestFour);
        world.Events.Add(LeapingConesAt + 4.29f, () => blackCat?.Cast(ActionId.LeapingQuadrupleCrossingSecond, animationLock: 1.1f));
        world.Events.Add(LeapingConesAt + 7.28f, () => blackCat?.Cast(ActionId.LeapingQuadrupleCrossingThird, animationLock: 1.1f));
        world.Events.Add(StoredSwipeAt, StoredSwipeStacks);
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

    private void SpawnSoulshades()
    {
        cardinalShade = SpawnShade(ShadePlacement(rolls.CardinalShadeBearing, CardinalShadeRadius, rolls.CardinalShadeFacingBearing));
        intercardinalShade = SpawnShade(ShadePlacement(rolls.IntercardinalShadeBearing, IntercardinalShadeRadius, rolls.IntercardinalShadeFacingBearing));
    }

    private SimEnemy? SpawnShade(Placement placement)
        => world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Soulshade,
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

    // Black Cat faces south here, so her left is east.
    public static Vector3 LeapSpot(bool left) => new(left ? LeapDistance : -LeapDistance, 0f, 0f);

    // Each cone set goes off again, telegraphed, a little over four seconds later.
    private void LeapingConesAtTheNearestFour()
    {
        var origin = new Placement(LeapSpot(rolls.LeapsLeft), 0f);
        var aims = world.Party.ActiveMembers()
            .Where(m => m.IsAlive())
            .OrderBy(m => Vector3.Distance(m.Position, origin.Position))
            .Take(4)
            .Select(m => origin.Face(m.Position))
            .ToList();
        foreach (var aim in aims)
            blackCat?.CastFromHelper(M1sActions.LeapingQuadrupleCrossingCone, at: aim);
        world.Events.Add(LateConesAfter, () =>
        {
            foreach (var aim in aims)
                blackCat?.CastFromHelper(M1sActions.LeapingQuadrupleCrossingLateCone, at: aim);
        });
    }

    // The Soulshade Black Cat made keeps the Swipe and lets it go as the last cones land.
    private void StoredSwipeStacks()
    {
        foreach (var role in rolls.SwipeTargets)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                blackCat?.CastFromHelper(rolls.SwipeKind.ShadeStack, target, at: target.Placement());
    }
}
