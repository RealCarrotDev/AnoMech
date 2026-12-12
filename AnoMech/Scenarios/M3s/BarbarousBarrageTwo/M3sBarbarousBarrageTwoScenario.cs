using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M3s.BarbarousBarrage;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.BarbarousBarrageTwo;

// M3S's second Barbarous Barrage: the same towers, but Brute Bomber jumps to a wall and charges across
// with Lariat Combo, covering his path and his raised fist's side, then charges back. The middle
// tower's throw has to land the party on the other side, in a corner; the charge back has its own fist,
// so it may or may not cover where the party landed.
public sealed class M3sBarbarousBarrageTwoScenario : IScenario<M3sBarbarousBarrageTwoRolls>
{
    public string Name => "Barbarous Barrage into Lariat Combo";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sBarbarousBarrageTwoAi()];

    public const float BarrageAt = 2.00f;
    public const float JumpAt = 17.65f;
    public const float ChargeAt = 20.27f;
    public const float FirstLands = 26.34f;
    public const float ChargeBackAt = 27.62f;
    public const float SecondLands = 30.70f;

    private const float CastShortfall = 0.3f;

    private SimWorld world = null!;
    private Rolls<M3sBarbarousBarrageTwoRolls> rolls = null!;
    private SimEnemy? bomber;

    public void Run(SimWorld worldParam, Rolls<M3sBarbarousBarrageTwoRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sBarbarousBarrageTwoRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => bomber = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteBomber,
            NameId: BNpcNameId.BruteBomber,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        M3sBarrage.Schedule(world, () => bomber, BarrageAt, rolls.NorthSouth);
        world.Events.Add(JumpAt, () => bomber?.TeleportTo(new Placement(Wall(rolls), 0f).Face(Vector3.Zero)));
        world.Events.Add(ChargeAt, () => bomber?.Cast(FirstCast(), animationLock: 1.1f));
        world.Events.Add(FirstLands - 6.1f + CastShortfall, () => bomber?.CastFromHelper(
            M3sActions.BarrageLariatFirst[rolls.FirstRightFist ? 0 : 1], at: First(rolls)));
        world.Events.Add(ChargeAt + 4.9f, () => bomber?.TeleportTo(new Placement(-Wall(rolls), 0f).Face(Vector3.Zero)));
        world.Events.Add(ChargeBackAt, () => bomber?.Cast(rolls.SecondRightFist ? ActionId.BarrageLariatSecondRight : ActionId.BarrageLariatSecondLeft, animationLock: 1.1f));
        world.Events.Add(SecondLands - 3.1f + CastShortfall, () => bomber?.CastFromHelper(
            M3sActions.BarrageLariatSecond[rolls.SecondRightFist ? 0 : 1], at: Second(rolls)));
        world.Events.Add(SecondLands, () => bomber?.TeleportTo(new Placement(Wall(rolls), 0f).Face(Vector3.Zero)));
    }

    public void OnActionResolved(ActionResolved resolved) => M3sBarrage.Resolve(world, resolved);

    public static Vector3 Wall(Rolls<M3sBarbarousBarrageTwoRolls> rolls)
    {
        var b = rolls.WallBearing;
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b)) * ArenaHalfWidth;
    }

    public static Placement First(Rolls<M3sBarbarousBarrageTwoRolls> rolls) => M3sLariatCombo.First(Wall(rolls), rolls.FirstRightFist);

    public static Placement Second(Rolls<M3sBarbarousBarrageTwoRolls> rolls) => M3sLariatCombo.Second(Wall(rolls), rolls.SecondRightFist);

    private uint FirstCast() => (rolls.FirstRightFist, rolls.SecondRightFist) switch
    {
        (true, true) => ActionId.BarrageLariatFirstRightRight,
        (true, false) => ActionId.BarrageLariatFirstRightLeft,
        (false, false) => ActionId.BarrageLariatFirstLeftLeft,
        _ => ActionId.BarrageLariatFirstLeftRight,
    };
}
