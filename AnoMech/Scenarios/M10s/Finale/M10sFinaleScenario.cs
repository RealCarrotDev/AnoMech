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
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s.Finale;

// The last mechanic: both Xtremes in the middle. Deep Blue fires Alley-oop at everyone (Double-dip
// repeats on the same lines, Reverse between them) while Red Hot drops Alley-oop Inferno on all eight,
// leaving fire. The repeat cones turn the fire they touch to steam, bursting 9y 4.6 s later. Then
// Pyrotation stacks three times on a healer, each hit leaving 6y fire, as Deep Impact busts whoever is
// furthest from Deep Blue and knocks them 10 back. Timings from VBM and cactbot.
// UNVERIFIED: that the repeat cones set off the Inferno fire, and that the fire and steam kill outright.
public sealed class M10sFinaleScenario : IScenario<M10sFinaleRolls>
{
    public string Name => "Finale: double Alley-oop, Pyrotation and Deep Impact";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sFinaleAi()];

    public const float AlleyOopCastAt = 1.0f;
    public const float InfernoCastAt = 3.8f;
    public const float ConesLand = 6.5f;
    public const float InfernoLands = 8.7f;
    public const float RepeatLands = 9.1f;
    public const float SteamAfter = 4.59f;
    public const float PyrotationCastAt = 12.7f;
    public const float DeepImpactCastAt = 13.4f;
    public static readonly float[] PyrotationHits = [17.7f, 19.75f, 21.8f];
    public const float DeepImpactLands = 18.0f;
    public const float End = 23.5f;

    public const float FireAfter = 1.2f;
    public const float InfernoRadius = 5f;
    public const float PyrotationRadius = 6f;
    public const float SteamRadius = 9f;
    public const float ImpactPush = 10f;
    public const float HalfWidth = 20f;

    private const float InfernoCast = 4.4f;
    private static readonly float FirstHalfAngle = MathF.PI / 12f;
    private static readonly float RepeatHalfAngle = MathF.PI / 24f;
    private static readonly float ReverseOffset = MathF.PI / 8f;
    private static readonly ushort[] KnockbackImmunity = [160, 1209, 2663];

    private SimWorld world = null!;
    private Rolls<M10sFinaleRolls> rolls = null!;
    private M10sFx fx = null!;
    private SimEnemy? redHot;
    private SimEnemy? deepBlue;

    public void Run(SimWorld worldParam, Rolls<M10sFinaleRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        fx = new M10sFx(world);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sFinaleRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            redHot = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.RedHot, NameId: BNpcNameId.RedHot, Level: Level, Targetable: true,
                Placement: new Placement(new Vector3(0.5f, 0f, 0f), 0f)));
            deepBlue = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.DeepBlue, NameId: BNpcNameId.DeepBlue, Level: Level, Targetable: true,
                Placement: new Placement(new Vector3(-0.5f, 0f, 0f), 0f)));
            world.EnforceArenaBoundary(new RectArena(-HalfWidth, HalfWidth, -HalfWidth, HalfWidth), "Went past the arena's edge.");
        });
        world.Events.Add(AlleyOopCastAt, () => deepBlue?.Cast(rolls.Reverse ? ActionId.ReverseAlleyOopCast : ActionId.AlleyOopDoubleDipCast, animationLock: 1.1f));
        world.Events.Add(InfernoCastAt, () => redHot?.Cast(ActionId.AlleyOopInfernoCast, animationLock: 1.1f));
        world.Events.Add(InfernoLands - InfernoCast, () =>
        {
            M10sFx.Marker(Alive(), IconId.FireSpread);
            foreach (var member in Alive())
                redHot?.CastFromHelper(M10sActions.AlleyOopInferno, member);
        });

        var fires = new List<(Vector2 At, float Radius, float From)>();
        world.Events.Add(InfernoLands, () =>
        {
            foreach (var member in Alive())
            {
                fires.Add((Flat(member), InfernoRadius, InfernoLands + FireAfter));
                fx.DropFloor(FireFloor.Puddle5, Flat(member));
            }
        });

        var lines = new List<float>();
        var origin = new Placement(Vector3.Zero, 0f);
        world.Events.Add(ConesLand, () =>
        {
            foreach (var member in Alive())
            {
                var line = MathF.Atan2(member.Position.X, member.Position.Z);
                lines.Add(line);
                deepBlue?.CastFromHelper(rolls.Reverse ? M10sActions.ReverseAlleyOopFirst : M10sActions.AlleyOopDoubleDipFirst, at: origin with { Rotation = line });
            }
        });
        var steam = new List<Vector2>();
        world.Events.Add(RepeatLands, () =>
        {
            var repeats = rolls.Reverse
                ? lines.SelectMany(l => new[] { l + ReverseOffset, l - ReverseOffset }).Select(r => (r, RepeatHalfAngle)).ToList()
                : lines.Select(l => (l, FirstHalfAngle)).ToList();
            foreach (var (rotation, _) in repeats)
                deepBlue?.CastFromHelper(rolls.Reverse ? M10sActions.ReverseAlleyOopRepeat : M10sActions.AlleyOopDoubleDipRepeat, at: origin with { Rotation = rotation });
            foreach (var (at, _, _) in fires)
            {
                var dist = at.Length();
                var bearing = MathF.Atan2(at.X, at.Y);
                if (repeats.Any(r => MathF.Abs(Wrap(bearing - r.Item1)) <= r.Item2 + MathF.Asin(MathF.Min(1f, InfernoRadius / MathF.Max(dist, InfernoRadius)))))
                    steam.Add(at);
            }
            foreach (var point in steam)
            {
                fires.RemoveAll(f => f.At == point);
                world.Events.Add(SteamAfter, () => fx.FadePuddleAt(point));
                fx.Steam(point, SteamAfter);
            }
        });
        world.Events.Add(RepeatLands + SteamAfter, () =>
        {
            foreach (var point in steam)
            {
                foreach (var member in Alive().Where(m => Vector2.Distance(Flat(m), point) <= SteamRadius))
                    member.Die(ActionId.SteamBurst, "Deep Blue's repeat cones turn the Inferno fire to steam, bursting 9 around it: drop it at the wall, then come into the middle");
            }
        });

        world.Events.Add(PyrotationCastAt, () =>
        {
            redHot?.Cast(ActionId.PyrotationCast, animationLock: 1.1f);
            M10sFx.Marker(world.Party.Get(rolls.PyrotationTarget), IconId.Pyrotation);
        });
        foreach (var hit in PyrotationHits)
        {
            var at = hit;
            world.Events.Add(at, () =>
            {
                if (world.Party.Get(rolls.PyrotationTarget) is not { } healer || !healer.IsAlive()) return;
                redHot?.CastFromHelper(M10sActions.Pyrotation, healer, at: healer.Placement());
                fires.Add((Flat(healer), PyrotationRadius, at + FireAfter));
                fx.DropFloor(FireFloor.Puddle6, Flat(healer));
            });
        }
        world.Events.Add(DeepImpactCastAt, () => deepBlue?.Cast(ActionId.DeepImpactCast, animationLock: 1.1f));
        world.Events.Add(DeepImpactLands, () =>
        {
            if (Alive().OrderByDescending(m => Flat(m).Length()).FirstOrDefault() is not { } target) return;
            deepBlue?.Cast(M10sActions.DeepImpact, target);
            if (!KnockbackImmunity.Any(target.HasStatus))
                target.Push(MathF.Atan2(target.Position.X, target.Position.Z), ImpactPush, 0.5f);
        });

        for (var t = InfernoLands + FireAfter; t <= End; t += 0.25f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive().Where(m => fires.Any(f => f.From <= now && Vector2.Distance(f.At, Flat(m)) <= f.Radius)))
                    member.Die(ActionId.AlleyOopInferno, "the Inferno and Pyrotation hits leave fire behind: step out of it at once");
            });
        }
    }

    private static float Wrap(float a)
    {
        while (a > MathF.PI) a -= 2f * MathF.PI;
        while (a < -MathF.PI) a += 2f * MathF.PI;
        return a;
    }

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
