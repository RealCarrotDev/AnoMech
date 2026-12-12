using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M2s.Venom;
using Scenario = AnoMech.Scenarios.M2s.BlindingLove.M2sBlindingLoveScenario;

namespace AnoMech.Scenarios.M2s.BlindingLove;

public sealed class M2sBlindingLoveAi : IScenarioAi<Rolls<M2sBlindingLoveRolls>>
{
    public string Name => "Spread on a ring, then step to the nearest spot clear of every line";

    private const float LineLength = 50f;
    private const float LineHalfWidth = 4f;
    private const float Margin = 1.5f;
    private const float RingRadius = 9f;
    private const float MaxRadius = 17f;
    private const float Step = 1.5f;
    private const float CheckEvery = 0.3f;

    private sealed record Line(Vector2 From, Vector2 Dir, float ResolvesAt);

    public void Run(Rolls<M2sBlindingLoveRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var lines = new List<Line>();
        var dest = new Dictionary<PartyRole, Vector2>();
        var now = 0f;

        ai.Move(1f, () => ByRole(role => M2sVenomAi.BusterSpot(rolls.KillerSting, role)), jitter: 0.2f);
        ai.Move(Scenario.BusterHitsAt + 0.3f, () => ByRole(role =>
        {
            var spot = Ring(role);
            dest[role] = new Vector2(spot.X, spot.Z);
            return spot;
        }));

        for (var bee = 0; bee < Scenario.Bees; bee++)
        {
            var b = bee;
            ai.Move(Scenario.BeeAt(b), () =>
            {
                var from = Scenario.BeeSpot(rolls, b);
                var target = world.Party.Get((PartyRole)rolls.BeeTargets[b]);
                var aim = target?.Position ?? Vector3.Zero;
                var dir = Vector2.Normalize(new Vector2(aim.X - from.X, aim.Z - from.Z));
                lines.Add(new Line(new Vector2(from.X, from.Z), dir, Scenario.BeeAt(b) + Scenario.BeeCast));
                return ByRole(_ => null);
            });
        }

        var end = Scenario.BeeAt(Scenario.Bees - 1) + Scenario.BeeCast;
        for (var t = Scenario.FirstBeeAt + 0.05f; t < end; t += CheckEvery)
        {
            var at = t;
            ai.Move(at, () =>
            {
                now = at;
                lines.RemoveAll(l => l.ResolvesAt < now);
                return ByRole(role => Dodge(world, role, lines, dest, now));
            }, sprint: true);
        }
    }

    private static Vector3? Dodge(SimWorld world, PartyRole role, List<Line> lines, Dictionary<PartyRole, Vector2> dest, float now)
    {
        if (world.Party.Get(role) is not { } member || !member.IsAlive()) return null;
        var current = dest.TryGetValue(role, out var d) ? d : new Vector2(member.Position.X, member.Position.Z);
        if (lines.All(l => !Inside(l, current))) return null;

        var here = new Vector2(member.Position.X, member.Position.Z);
        var others = dest.Where(kv => kv.Key != role).Select(kv => kv.Value).ToList();
        Vector2? best = null;
        var bestScore = float.MaxValue;
        for (var x = -MaxRadius; x <= MaxRadius; x += Step)
            for (var z = -MaxRadius; z <= MaxRadius; z += Step)
            {
                var c = new Vector2(x, z);
                if (c.Length() > MaxRadius || lines.Any(l => Inside(l, c) || Inside(l, OnTheWay(here, c, l.ResolvesAt - now)))) continue;
                var crowd = others.Count(o => Vector2.Distance(o, c) < 5f);
                var score = Vector2.Distance(here, c) + crowd * 6f;
                if (score < bestScore) { bestScore = score; best = c; }
            }
        if (best is not { } spot) return null;
        dest[role] = spot;
        return new Vector3(spot.X, 0f, spot.Y);
    }

    private static Vector2 OnTheWay(Vector2 from, Vector2 to, float after)
    {
        var dist = Vector2.Distance(from, to);
        var covered = MathF.Max(0f, after) * AiManager.SprintSpeed;
        return covered >= dist ? to : from + (to - from) * (covered / dist);
    }

    private static bool Inside(Line line, Vector2 p)
    {
        var v = p - line.From;
        var along = Vector2.Dot(v, line.Dir);
        var across = MathF.Abs(v.X * line.Dir.Y - v.Y * line.Dir.X);
        return along >= -Margin && along <= LineLength + Margin && across <= LineHalfWidth + Margin;
    }

    private static Vector3 Ring(PartyRole role)
    {
        var r = (int)role * MathF.PI / 4f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * RingRadius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
