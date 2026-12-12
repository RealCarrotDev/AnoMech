using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.BarbarousBarrage;

// Barbarous Barrage: two four-player towers on opposite cardinals, then two-player towers in the four
// corners, then one eight-player tower in the middle. Each throws its soakers away from its centre,
// 23, 19 and 15 yalms, and goes off for everyone if short of soakers. The towers draw nothing in the sim.
public static class M3sBarrage
{
    public const float FourAfterCast = 15.10f;
    public const float TwoAfterCast = 18.09f;
    public const float EightAfterCast = 21.12f;
    public const float TowerOffset = 11f;

    public static IReadOnlyList<Vector3> FourTowers(bool northSouth) => northSouth
        ? [new(0f, 0f, -TowerOffset), new(0f, 0f, TowerOffset)]
        : [new(TowerOffset, 0f, 0f), new(-TowerOffset, 0f, 0f)];

    public static IReadOnlyList<Vector3> Corners =>
    [
        new(-TowerOffset, 0f, -TowerOffset), new(TowerOffset, 0f, -TowerOffset),
        new(TowerOffset, 0f, TowerOffset), new(-TowerOffset, 0f, TowerOffset),
    ];

    public static void Schedule(SimWorld world, Func<SimEnemy?> bomber, float castAt, bool northSouth)
    {
        world.Events.Add(castAt, () => bomber()?.Cast(ActionId.BarbarousBarrage, animationLock: 1.1f));
        foreach (var tower in FourTowers(northSouth))
            world.Events.Add(castAt + FourAfterCast, () => bomber()?.CastFromHelper(M3sActions.BarrageFourTower, at: new Placement(tower, 0f)));
        foreach (var corner in Corners)
            world.Events.Add(castAt + TwoAfterCast, () => bomber()?.CastFromHelper(M3sActions.BarrageTwoTower, at: new Placement(corner, 0f)));
        world.Events.Add(castAt + EightAfterCast, () => bomber()?.CastFromHelper(M3sActions.BarrageEightTower, at: new Placement(Vector3.Zero, 0f)));
    }

    public static void Resolve(SimWorld world, ActionResolved resolved)
    {
        Towers.ResolveTower(world, resolved, ActionId.BarrageFourTower, M3sActions.BarrageUnmitigated, minSoakers: 4);
        Towers.ResolveTower(world, resolved, ActionId.BarrageTwoTower, M3sActions.BarrageUnmitigated, minSoakers: 2);
        Towers.ResolveTower(world, resolved, ActionId.BarrageEightTower, M3sActions.BarrageUnmitigated, minSoakers: 8);
    }
}
