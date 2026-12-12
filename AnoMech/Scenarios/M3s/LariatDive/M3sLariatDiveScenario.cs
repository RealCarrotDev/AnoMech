using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.LariatDive;

// Octuple / Quadruple Lariat: a late circle round Brute Bomber (a donut while he burns) and a narrow
// cone at everyone, or a shared one at each of one role group. Then Octoboom / Quadroboom Dive: he
// leaps onto a wall with proximity damage, and drops a circle on everyone or on one role group.
public sealed class M3sLariatDiveScenario : IScenario<M3sLariatDiveRolls>
{
    public string Name => "Lariat into Dive";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sLariatDiveAi()];

    public const float LariatAt = 3.00f;
    public const float LariatLands = 9.95f;
    public const float DiveAt = 12.85f;
    public const float DiveLands = 20.84f;
    public const float DiveboomAt = 24.13f;

    private SimWorld world = null!;
    private Rolls<M3sLariatDiveRolls> rolls = null!;
    private SimEnemy? bomber;

    public void Run(SimWorld worldParam, Rolls<M3sLariatDiveRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sLariatDiveRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnBomber);
        world.Events.Add(LariatAt, StartLariat);
        world.Events.Add(LariatLands, () => AtTargets(rolls.LariatKind.OnEveryone, rolls.LariatGroup, AimCone));
        world.Events.Add(DiveAt, StartDive);
        world.Events.Add(20.04f, () => bomber?.TeleportTo(WallLanding(rolls.DiveWallBearing)));
        world.Events.Add(DiveboomAt, () => AtTargets(rolls.DiveKind.OnEveryone, rolls.DiveGroup,
            target => bomber?.CastFromHelper(rolls.DiveKind.Boom, target, at: target.Placement())));
    }

    public static Placement WallLanding(float bearing)
        => new(new Vector3(MathF.Sin(bearing), 0f, -MathF.Cos(bearing)) * ArenaHalfWidth, -bearing);

    private void SpawnBomber()
    {
        bomber = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteBomber,
            NameId: BNpcNameId.BruteBomber,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private void StartLariat()
    {
        var lariat = rolls.LariatKind;
        bomber?.Cast(rolls.Burning ? lariat.InCast : lariat.OutCast, animationLock: 1.1f);
        bomber?.CastFromHelper(rolls.Burning ? lariat.Donut : lariat.Circle, at: new Placement(Vector3.Zero, MathF.PI));
    }

    private void AimCone(SimCharacter target)
    {
        var p = target.Position;
        bomber?.CastFromHelper(rolls.LariatKind.Cone, target, at: new Placement(Vector3.Zero, MathF.Atan2(p.X, p.Z)));
    }

    private void StartDive()
    {
        var bearing = rolls.DiveWallBearing;
        bomber?.SetRotation(MathF.PI - bearing);
        bomber?.Cast(rolls.DiveKind.BossCast, animationLock: 1.1f);
        bomber?.CastFromHelper(rolls.DiveKind.Landing, at: WallLanding(bearing));
    }

    private void AtTargets(bool everyone, RoleGroup group, Action<SimCharacter> cast)
    {
        var roles = everyone ? Enum.GetValues<PartyRole>() : group.Roles;
        foreach (var role in roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                cast(target);
    }
}
