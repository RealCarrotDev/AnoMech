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

namespace AnoMech.Scenarios.M3s.FuseOrFoe;

// M3S Fuse or Foe: one role group's fuses go off early and the other's late, as six-yalm spreads.
// Meanwhile Infernal Spin turns a 60-degree cone round Brute Bomber eight times, and Explosive Rain
// drops a circle then two rings from two opposite points off the middle, the second pair a quarter
// turn on from the first. Then an Octuple or Quadruple Lariat.
public sealed class M3sFuseOrFoeScenario : IScenario<M3sFuseOrFoeRolls>
{
    public string Name => "Fuse or Foe";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sFuseOrFoeAi()];

    public const float FuseOrFoeAt = 2.00f;
    public const float SpinAt = 9.53f;
    public const float FirstSpin = 15.51f;
    public const float SpinInterval = 0.98f;
    public const int Spins = 8;
    public const float FirstRainAt = 15.51f;
    public const float SecondRainAt = 23.09f;
    public const float RainInterval = 4.0f;
    public const float RainOffset = 7f;
    public const float ShortGoesOff = 26.70f;
    public const float LongGoesOff = 31.69f;
    public const float LariatAt = 30.26f;
    public const float LariatLands = 37.22f;
    public const float BossSpinLands = SpinAt + 5.2f;

    private const float CastShortfall = 0.3f;

    private SimWorld world = null!;
    private Rolls<M3sFuseOrFoeRolls> rolls = null!;
    private SimEnemy? bomber;

    public void Run(SimWorld worldParam, Rolls<M3sFuseOrFoeRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sFuseOrFoeRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => bomber = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteBomber,
            NameId: BNpcNameId.BruteBomber,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(FuseOrFoeAt, () => bomber?.Cast(ActionId.FuseOrFoe, animationLock: 1.1f));
        world.Events.Add(SpinAt - 0.5f, () => bomber?.SetRotation(SpinRotation(rolls, 0)));
        world.Events.Add(SpinAt, StartSpin);
        world.Events.Add(FirstRainAt - 6f + CastShortfall, () => Rain(RainCentres(rolls, 0), M3sActions.ExplosiveRainOne));
        world.Events.Add(SecondRainAt - 6f + CastShortfall, () => Rain(RainCentres(rolls, 1), M3sActions.ExplosiveRainTwo));
        world.Events.Add(ShortGoesOff, () => FusesGoOff(rolls.ShortFuses, M3sActions.FuseExplosionShort));
        world.Events.Add(LongGoesOff, () => FusesGoOff(rolls.LongFuses, M3sActions.FuseExplosionLong));
        world.Events.Add(LariatAt, () => bomber?.Cast(rolls.Burning ? rolls.LariatKind.InCast : rolls.LariatKind.OutCast, animationLock: 1.1f));
        world.Events.Add(LariatLands - 7f + CastShortfall, StartLariat);
        world.Events.Add(LariatLands, AimCones);
    }

    public static float SpinRotation(Rolls<M3sFuseOrFoeRolls> rolls, int step)
        => MathF.PI - rolls.SpinStartBearing - step * (rolls.Clockwise ? 1f : -1f) * MathF.PI / 4f;

    public static float SpinTime(int step) => FirstSpin + step * SpinInterval;

    public static Vector3[] RainCentres(Rolls<M3sFuseOrFoeRolls> rolls, int wave)
    {
        var southeast = rolls.FirstRainNorthwest == (wave == 0);
        var c = southeast ? new Vector3(RainOffset, 0f, RainOffset) : new Vector3(RainOffset, 0f, -RainOffset);
        return [c, -c];
    }

    private void StartSpin()
    {
        bomber?.Cast(rolls.Clockwise ? ActionId.InfernalSpinFirstClockwise : ActionId.InfernalSpinFirstCounterclockwise, animationLock: 1.1f);
        world.Events.Add(FirstSpin - 6f + CastShortfall - SpinAt, () => bomber?.CastFromHelper(M3sActions.InfernalSpinFirst, at: new Placement(Vector3.Zero, SpinRotation(rolls, 0))));
        for (var step = 1; step < Spins; step++)
        {
            var rotation = SpinRotation(rolls, step);
            world.Events.Add(SpinTime(step) - 0.5f + CastShortfall - SpinAt, () =>
            {
                bomber?.SetRotation(rotation);
                bomber?.CastFromHelper(M3sActions.InfernalSpinRest, at: new Placement(Vector3.Zero, rotation));
            });
        }
    }

    private void Rain(Vector3[] centres, EnemyAction[] rings)
    {
        foreach (var centre in centres)
            foreach (var ring in rings)
                bomber?.CastFromHelper(ring, at: new Placement(centre, 0f));
    }

    private void FusesGoOff(RoleGroup group, EnemyAction explosion)
    {
        foreach (var role in group.Roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                bomber?.CastFromHelper(explosion, target, at: target.Placement());
    }

    private void StartLariat()
    {
        var lariat = rolls.LariatKind;
        bomber?.CastFromHelper(rolls.Burning ? lariat.Donut : lariat.Circle, at: new Placement(Vector3.Zero, MathF.PI));
    }

    private void AimCones()
    {
        var roles = rolls.LariatKind.OnEveryone ? Enum.GetValues<PartyRole>() : rolls.LariatGroup.Roles;
        foreach (var role in roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
            {
                var p = target.Position;
                bomber?.CastFromHelper(rolls.LariatKind.Cone, target, at: new Placement(Vector3.Zero, MathF.Atan2(p.X, p.Z)));
            }
    }
}
