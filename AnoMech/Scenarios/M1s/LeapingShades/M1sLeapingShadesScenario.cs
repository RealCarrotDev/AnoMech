using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M1s.M1sConstants;
using Actions = AnoMech.Scenarios.M1s.M1sActions;

namespace AnoMech.Scenarios.M1s.LeapingShades;

// M1S after the first Mouser: Nine Lives keeps Black Cat's Leaping One-two Paw for a Soulshade at A or
// C, then her Leaping Quadruple Crossing for one on the other. Each Soulshade wakes in turn and leaps
// ten yalms to its own left or right before repeating its move: the cleaves come with Tempestuous
// Tear, a line stack through each healer, and the cones with two rounds of Nailchipper spreads.
public sealed class M1sLeapingShadesScenario : IScenario<M1sLeapingShadesRolls>
{
    public string Name => "Leaping Soulshades";
    public IPhase Phase => M1sZone.BlackCat;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M1sLeapingShadesAi()];

    public const float BossPawCastAt = 9.00f;
    public const float BossPawLeapAt = 15.00f;
    public const float BossPawFirstLands = 15.80f;
    public const float BossCrossingCastAt = 30.20f;
    public const float BossCrossingConesAt = 37.00f;
    public const float ConesEvery = 2.90f;
    public const float BossBackToMiddleAt = 52.00f;
    public const float FirstWakeAt = 63.30f;

    public const float BossDraggedAfter = 6.00f;
    public const float PawShadeLeapsAfter = 12.00f;
    public const float PawShadeFirstLandsAfter = 12.80f;
    public const float CrossingShadeConesAfter = 13.90f;
    public const float SecondNailchipperAfter = 22.70f;

    private const float LeapDistance = 10f;
    // UNVERIFIED: that the Soulshades stand exactly on A and C, five yalms out.
    public const float ShadeOffset = 5f;
    private const float LateConesAfter = 4.33f;

    private SimWorld world = null!;
    private Rolls<M1sLeapingShadesRolls> rolls = null!;
    private SimEnemy? blackCat, pawShade, crossingShade;

    public void Run(SimWorld worldParam, Rolls<M1sLeapingShadesRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        world.EnforceArenaBoundary(new SquareArena(Floor.HalfWidth));
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M1sLeapingShadesRolls>>)AiStrats[idx]).Run(rolls, world);

        var paw = rolls.Paw;
        var pawLeap = BossPawLeapSpot(paw.LeapsLeft);
        var crossingFrom = new Placement(pawLeap, 0f).Face(Vector3.Zero);
        var crossingLeap = new Placement(Leap(crossingFrom, rolls.CrossingLeapsLeft), crossingFrom.Rotation);

        world.Events.Add(0.00f, SpawnBlackCat);
        world.Events.Add(4.00f, () => blackCat?.Cast(ActionId.NineLives, animationLock: 1.1f));
        world.Events.Add(BossPawCastAt, () => blackCat?.Cast(paw.BossCast, animationLock: 1.1f));
        world.Events.Add(BossPawLeapAt, () => blackCat?.TeleportTo(new Placement(pawLeap, MathF.PI)));
        world.Events.Add(BossPawLeapAt, () => blackCat?.CastFromHelper(paw.BossFirst, at: new Placement(pawLeap, MathF.PI)));
        world.Events.Add(BossPawLeapAt, () => blackCat?.CastFromHelper(paw.BossSecond, at: new Placement(pawLeap, MathF.PI)));
        world.Events.Add(20.00f, () => blackCat?.Cast(ActionId.Soulshade, animationLock: 1.1f));
        world.Events.Add(23.00f, () => pawShade = SpawnShade(ShadePlacement(rolls.PawShadeNorth)));
        world.Events.Add(25.00f, () => blackCat?.Cast(ActionId.NineLives, animationLock: 1.1f));
        world.Events.Add(26.00f, () => blackCat?.TeleportTo(crossingFrom));
        world.Events.Add(BossCrossingCastAt, () => blackCat?.Cast(
            rolls.CrossingLeapsLeft ? ActionId.LeapingQuadrupleCrossingLeft : ActionId.LeapingQuadrupleCrossingRight, animationLock: 1.1f));
        world.Events.Add(BossCrossingConesAt - 0.8f, () => blackCat?.TeleportTo(crossingLeap));
        world.Events.Add(BossCrossingConesAt, () => Cones(crossingLeap.Position, Actions.LeapingQuadrupleCrossingCone, Actions.LeapingQuadrupleCrossingLateCone));
        world.Events.Add(BossCrossingConesAt + ConesEvery, () => Cones(crossingLeap.Position, Actions.LeapingQuadrupleCrossingCone, Actions.LeapingQuadrupleCrossingLateCone));
        world.Events.Add(47.20f, () => blackCat?.Cast(ActionId.Soulshade, animationLock: 1.1f));
        world.Events.Add(50.20f, () => crossingShade = SpawnShade(ShadePlacement(!rolls.PawShadeNorth)));
        world.Events.Add(BossBackToMiddleAt, () => blackCat?.TeleportTo(new Placement(Vector3.Zero, MathF.PI)));

        var pawWakes = PawShadeWakesAt(rolls.PawShadeFirst);
        var crossingWakes = CrossingShadeWakesAt(rolls.PawShadeFirst);
        SchedulePawReplay(pawWakes);
        ScheduleCrossingReplay(crossingWakes);
    }

    public static float PawShadeWakesAt(bool pawFirst) => pawFirst ? FirstWakeAt : FirstWakeAt + 30.90f;

    public static float CrossingShadeWakesAt(bool pawFirst) => pawFirst ? FirstWakeAt + 24.00f : FirstWakeAt;

    public static Vector3 LeftOf(float rotation) => new(MathF.Sin(rotation + MathF.PI / 2f), 0f, MathF.Cos(rotation + MathF.PI / 2f));

    public static Vector3 Leap(Placement from, bool left) => from.Position + LeftOf(from.Rotation) * (left ? LeapDistance : -LeapDistance);

    // Black Cat is tanked facing north.
    public static Vector3 BossPawLeapSpot(bool left) => Leap(new Placement(Vector3.Zero, MathF.PI), left);

    public static Vector3 BossCrossingSpot(bool pawLeft, bool crossingLeft)
    {
        var pawLeap = BossPawLeapSpot(pawLeft);
        return Leap(new Placement(pawLeap, 0f).Face(Vector3.Zero), crossingLeft);
    }

    // Each Soulshade faces across the middle.
    public static Placement ShadePlacement(bool north)
        => north ? new Placement(new Vector3(0f, 0f, -ShadeOffset), 0f) : new Placement(new Vector3(0f, 0f, ShadeOffset), MathF.PI);

    private void SchedulePawReplay(float wakes)
    {
        var paw = rolls.Paw;
        var shadeAt = ShadePlacement(rolls.PawShadeNorth);
        var landing = new Placement(Leap(shadeAt, paw.LeapsLeft), shadeAt.Rotation);
        world.Events.Add(wakes, () => Wake(pawShade));
        world.Events.Add(wakes + BossDraggedAfter, () => blackCat?.TeleportTo(new Placement(landing.Position, MathF.PI)));
        world.Events.Add(wakes + 7.00f, () => blackCat?.Cast(ActionId.TempestuousTear, animationLock: 1.1f));
        world.Events.Add(wakes + 7.00f, () => pawShade?.Cast(paw.ShadeCast, animationLock: 1.1f));
        world.Events.Add(wakes + PawShadeLeapsAfter, () => pawShade?.TeleportTo(landing));
        world.Events.Add(wakes + PawShadeLeapsAfter, () => pawShade?.CastFromHelper(paw.ShadeFirst, at: landing));
        world.Events.Add(wakes + PawShadeLeapsAfter, () => pawShade?.CastFromHelper(paw.ShadeSecond, at: landing));
        world.Events.Add(wakes + PawShadeFirstLandsAfter, TearLines);
    }

    private void ScheduleCrossingReplay(float wakes)
    {
        var shadeAt = ShadePlacement(!rolls.PawShadeNorth);
        var landing = new Placement(Leap(shadeAt, rolls.CrossingLeapsLeft), shadeAt.Rotation);
        world.Events.Add(wakes, () => Wake(crossingShade));
        world.Events.Add(wakes + 5.10f, () => blackCat?.Cast(ActionId.Nailchipper, animationLock: 1.1f));
        world.Events.Add(wakes + 5.60f, () => Nailchipper(rolls.NailchipperFirst));
        world.Events.Add(wakes + BossDraggedAfter, () => blackCat?.TeleportTo(new Placement(landing.Position, MathF.PI)));
        world.Events.Add(wakes + 8.10f, () => crossingShade?.Cast(
            rolls.CrossingLeapsLeft ? ActionId.ShadeLeapingQuadrupleCrossingLeft : ActionId.ShadeLeapingQuadrupleCrossingRight, animationLock: 1.1f));
        world.Events.Add(wakes + CrossingShadeConesAfter - 0.8f, () => crossingShade?.TeleportTo(landing));
        world.Events.Add(wakes + CrossingShadeConesAfter, () => Cones(landing.Position, Actions.ShadeLeapingQuadrupleCrossingCone, Actions.ShadeLeapingQuadrupleCrossingLateCone));
        world.Events.Add(wakes + CrossingShadeConesAfter + ConesEvery, () => Cones(landing.Position, Actions.ShadeLeapingQuadrupleCrossingCone, Actions.ShadeLeapingQuadrupleCrossingLateCone));
        world.Events.Add(wakes + SecondNailchipperAfter - 8.40f, () => Nailchipper(rolls.NailchipperSecond));
    }

    private void SpawnBlackCat()
    {
        blackCat = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BlackCat,
            NameId: BNpcNameId.BlackCat,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private SimEnemy? SpawnShade(Placement placement)
        => world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Soulshade,
            NameId: BNpcNameId.Soulshade,
            Level: Level,
            EnemyList: EnemyListMode.Never,
            Placement: placement));

    private void Wake(SimEnemy? shade)
    {
        if (shade is null || blackCat is null) return;
        world.Tether(shade, blackCat, TetherId.Soulshade, duration: 3f);
        shade.Cast(ActionId.SoulshadeActivate, animationLock: 1.1f);
    }

    // Each cone set goes off again, telegraphed, a little over four seconds later.
    private void Cones(Vector3 origin, EnemyAction cone, EnemyAction lateCone)
    {
        var from = new Placement(origin, 0f);
        var aims = world.Party.ActiveMembers()
            .Where(m => m.IsAlive())
            .OrderBy(m => Vector3.Distance(m.Position, origin))
            .Take(4)
            .Select(m => from.Face(m.Position))
            .ToList();
        foreach (var aim in aims)
            blackCat?.CastFromHelper(cone, at: aim);
        world.Events.Add(LateConesAfter, () =>
        {
            foreach (var aim in aims)
                blackCat?.CastFromHelper(lateCone, at: aim);
        });
    }

    private void TearLines()
    {
        if (blackCat is null) return;
        foreach (var role in new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer })
            if (world.Party.Get(role) is { } healer && healer.IsAlive())
                blackCat.CastFromHelper(Actions.TempestuousTearLine, healer, at: blackCat.Placement().Face(healer.Position));
    }

    private void Nailchipper(RoleGroup group)
    {
        foreach (var role in group.Roles)
        {
            if (world.Party.Get(role) is not { } target || !target.IsAlive()) continue;
            target.AttachLockonVfx(LockonId.Nailchipper);
            blackCat?.CastFromHelper(Actions.NailchipperSpread, target, at: target.Placement());
        }
    }
}
