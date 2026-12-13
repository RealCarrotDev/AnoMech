using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M7s.M7sConstants;

namespace AnoMech.Scenarios.M7s.Stoneringers;

// M7S final arena, Stoneringer 2: Stoneringers. He holds both weapons and jumps to a wall; the
// glowing one swings (club: half the arena 25 out from him; sword: a donut, safe within about 21).
// That weapon goes, and Lashing Lariat sweeps across from his wall, all but an 8-wide strip on the
// side of the hand that held it. He jumps to the next wall and swings the other weapon, then Glower
// Power fires a 14-wide line out of that wall as Electrogenetic Force hits everyone (6y spread), and
// he slams into the middle: a tower all eight soak.
// UNVERIFIED: which hand the lariat spares (the guide says the used weapon's), its exact lane, and
// that a short tower wipes the party.
public sealed class M7sStoneringersScenario : IScenario<M7sStoneringersRolls>
{
    public string Name => "Stoneringers, Lashing Lariat and Slaminator";
    public IPhase Phase => M7sZone.BruteAbombinator;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M7sStoneringersAi()];

    public const float StoneringersAt = 2.00f;
    public const float FirstJumpAt = 8.30f;
    public const float FirstSwingLands = 15.10f;
    public const float LariatJumpAt = 18.30f;
    public const float LariatLands = 22.30f;
    public const float SecondJumpAt = 23.90f;
    public const float SecondSwingLands = 30.60f;
    public const float GlowerVisualAt = 31.70f;
    public const float SpreadsLand = 33.60f;
    public const float GlowerLands = 33.70f;
    public const float SlaminatorAt = 34.50f;
    public const float SlaminatorLands = 39.60f;

    public const float WallDistance = 19f;
    public const float LariatSpared = 12f;
    public const float TowerRadius = 8f;

    private const float JumpCast = 3f;
    private const float SwingCast = 6.7f;
    private const float LariatCast = 4f;
    private const float GlowerCast = 2f;
    private const float SlaminatorCast = 5f;
    private const float CastShortfall = 0.3f;

    public static Vector3 Outward(float wall) => new(MathF.Sin(wall), 0f, -MathF.Cos(wall));

    // The boss's right hand, facing in from the wall.
    public static Vector3 Right(float wall) => new(Outward(wall).Z, 0f, -Outward(wall).X);

    public static Vector3 FromWall(float wall, float depth, float lateral) => Outward(wall) * (WallDistance - depth) + Right(wall) * lateral;

    private static Placement AtWall(float wall) => new(Outward(wall) * WallDistance, MathF.Atan2(-Outward(wall).X, -Outward(wall).Z));

    private SimWorld world = null!;
    private Rolls<M7sStoneringersRolls> rolls = null!;
    private SimEnemy? brute;

    public void Run(SimWorld worldParam, Rolls<M7sStoneringersRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M7sStoneringersRolls>>)AiStrats[idx]).Run(rolls, world);

        var first = AtWall(rolls.FirstWall);
        var second = AtWall(rolls.SecondWall);
        var lariatFrom = new Placement(Outward(rolls.FirstWall) * 20f - Right(rolls.FirstWall) * rolls.SafeSide * (20f - LariatSpared) / 2f, first.Rotation);

        world.Events.Add(0.00f, () => brute = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteAbombinator,
            NameId: BNpcNameId.BruteAbombinator,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(StoneringersAt, () => brute?.Cast(rolls.ClubGlows ? ActionId.StoneringersClub : ActionId.StoneringersSword, animationLock: 1.1f));
        world.Events.Add(FirstJumpAt, () => brute?.Cast(ActionId.P3SwingJump, animationLock: 1.1f));
        world.Events.Add(FirstSwingLands - SwingCast + CastShortfall, () => brute?.CastFromHelper(rolls.ClubGlows ? M7sActions.P3SwingOut : M7sActions.P3SwingIn, at: first));
        world.Events.Add(FirstJumpAt + JumpCast, () => brute?.TeleportTo(first));
        world.Events.Add(LariatJumpAt, () => brute?.Cast(rolls.SafeSide > 0f ? ActionId.LariatJumpRight : ActionId.LariatJumpLeft, animationLock: 1.1f));
        world.Events.Add(LariatLands - LariatCast + CastShortfall, () => brute?.CastFromHelper(rolls.SafeSide > 0f ? M7sActions.LariatRight : M7sActions.LariatLeft, at: lariatFrom));
        world.Events.Add(LariatLands, () => brute?.TeleportTo(AtWall(rolls.FirstWall + MathF.PI)));
        world.Events.Add(SecondJumpAt, () => brute?.Cast(ActionId.P3SwingJumpAgain, animationLock: 1.1f));
        world.Events.Add(SecondSwingLands - SwingCast + CastShortfall, () => brute?.CastFromHelper(rolls.ClubGlows ? M7sActions.P3SwingIn : M7sActions.P3SwingOut, at: second));
        world.Events.Add(SecondJumpAt + JumpCast, () => brute?.TeleportTo(second));
        world.Events.Add(GlowerVisualAt, () => brute?.Cast(ActionId.P3GlowerPowerVisual, animationLock: 1.1f));
        world.Events.Add(GlowerLands - GlowerCast + CastShortfall, () => brute?.CastFromHelper(M7sActions.GlowerPower, at: second));
        world.Events.Add(SpreadsLand, () =>
        {
            foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()))
                brute?.CastFromHelper(M7sActions.ElectrogeneticForce, member);
        });
        world.Events.Add(SlaminatorAt, () => brute?.Cast(ActionId.SlaminatorVisual, animationLock: 1.1f));
        world.Events.Add(SlaminatorLands - SlaminatorCast + CastShortfall, () => brute?.CastFromHelper(M7sActions.Slaminator, at: new Placement(Vector3.Zero, 0f)));
        world.Events.Add(SlaminatorLands, () =>
        {
            brute?.TeleportTo(new Placement(Vector3.Zero, MathF.PI));
            var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
            if (living.Count(m => new Vector2(m.Position.X, m.Position.Z).Length() <= TowerRadius) >= living.Count) return;
            foreach (var member in living)
                member.Die(ActionId.Slaminator, "Slaminator: a tower left short of the whole party wipes it");
        });
    }
}
