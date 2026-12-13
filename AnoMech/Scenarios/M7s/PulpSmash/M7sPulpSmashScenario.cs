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

namespace AnoMech.Scenarios.M7s.PulpSmash;

// M7S Explosion, then Pulp Smash. Three proximity blasts go off at walls a quarter turn apart, one
// every 2.5 s, so the party walks round the boss ahead of them. Pulp Smash marks a healer for a
// party stack; the boss jumps onto it, the ground under him erupts (r6) and The Unpotted fires a
// narrow cone from him at every player, so everyone runs out to their own clock spot.
// The Stoneringer and Smash between the two are in their own scenario.
// UNVERIFIED: where the blasts stand and how far they kill (here 15 from a point 19 out).
public sealed class M7sPulpSmashScenario : IScenario<M7sPulpSmashRolls>
{
    public string Name => "Explosion and Pulp Smash";
    public IPhase Phase => M7sZone.BruteAbombinator;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M7sPulpSmashAi()];

    public static readonly float[] ExplosionsLand = [12.00f, 14.50f, 17.00f];
    public const float PulpCastAt = 20.00f;
    public const float PulpLands = 25.00f;
    public const float UnpottedLands = 27.00f;

    public const float ExplosionOut = 19f;
    public const float ExplosionKills = 15f;

    private const float ExplosionCast = 9f;
    private const float DirtCast = 2f;
    private const float CastShortfall = 0.3f;

    public static Vector3 OnBearing(float radians, float radius) => new(MathF.Sin(radians) * radius, 0f, -MathF.Cos(radians) * radius);

    public static Vector3 ExplosionAt(int k, float first, float turn) => OnBearing(first + turn * k * MathF.PI / 2f, ExplosionOut);

    private SimWorld world = null!;
    private Rolls<M7sPulpSmashRolls> rolls = null!;
    private SimEnemy? brute;

    public void Run(SimWorld worldParam, Rolls<M7sPulpSmashRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M7sPulpSmashRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => brute = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteAbombinator,
            NameId: BNpcNameId.BruteAbombinator,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        for (var k = 0; k < ExplosionsLand.Length; k++)
        {
            var at = ExplosionAt(k, rolls.FirstExplosion, rolls.Turn);
            world.Events.Add(ExplosionsLand[k] - ExplosionCast + CastShortfall, () => brute?.CastFromHelper(M7sActions.Explosion, at: new Placement(at, 0f)));
            world.Events.Add(ExplosionsLand[k], () =>
            {
                foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive() && Flat(m.Position - at) < ExplosionKills))
                    member.Die(ActionId.Explosion, "Explosion is deadly close to where it lands: keep ahead of the blasts round the boss");
            });
        }
        world.Events.Add(PulpCastAt, () => brute?.Cast(ActionId.PulpSmashVisual, animationLock: 1.1f));
        world.Events.Add(PulpLands, () =>
        {
            if (world.Party.Get(rolls.PulpTarget) is not { } healer || !healer.IsAlive()) return;
            brute?.TeleportTo(new Placement(healer.Position, MathF.PI));
            brute?.CastFromHelper(M7sActions.PulpSmashStack, healer);
            brute?.CastFromHelper(M7sActions.ItCameFromTheDirt, at: new Placement(healer.Position, 0f));
        });
        world.Events.Add(UnpottedLands, () =>
        {
            if (brute is null) return;
            foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()))
            {
                var d = member.Position - brute.Position;
                brute.CastFromHelper(M7sActions.TheUnpotted, member, at: new Placement(brute.Position, MathF.Atan2(d.X, d.Z)));
            }
        });
    }

    private static float Flat(Vector3 d) => new Vector2(d.X, d.Z).Length();
}
