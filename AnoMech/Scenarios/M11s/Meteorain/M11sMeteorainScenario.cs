using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s.Meteorain;

// Meteorain: three times the two players closest to the Tyrant get a meteor 8.1s later that leaves a rock
// where it lands. Fearsome Fireball (four times) is a 6-wide line stack from the Tyrant at a non-prey,
// non-tank player: the tanks take the first one in front, after that a rock must be in front, which
// breaks and explodes 3s later. Foregone Fatality (three times) tethers cardinal portals to rocks: a
// tank must stand on each tether or the rock explodes. Triple Tyrannhilation then hits three times from
// the Tyrant; each hit needs a rock in the way and breaks the nearest rock.
// Timings are from one logged pull. UNVERIFIED: the bait, line and rock radii, how close two rocks may
// land, which rock a portal tethers (taken here as the nearest one free), the portal sides in other
// pulls, and the vulnerabilities, which are not modelled.
public sealed class M11sMeteorainScenario : IScenario<M11sMeteorainRolls>
{
    public string Name => "Meteorain";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sMeteorainAi()];

    public static readonly float[] Drops = [15.17f, 25.20f, 35.18f];
    public const float PreyLead = 8.1f;
    public static readonly float[] Fireballs = [13.97f, 24.00f, 34.02f, 44.00f];
    public static readonly float[] Tethers = [23.15f, 33.17f, 43.20f];
    public static readonly float[] Shockwaves = [57.73f, 59.30f, 60.85f];
    public const float RockExplodes = 3.0f;

    public const float BaitRadius = 4f;
    public const float RocksTooClose = 5f;
    public const float LineHalfWidth = 3f;
    public const float RockRadius = 2f;
    public const float TetherReach = 1.5f;

    public static readonly Vector2 West = new(-25f, 0f), North = new(0f, -25f), South = new(0f, 25f), East = new(25f, 0f);
    public static readonly Vector2[][] Portals = [[West, North], [South, North], [East, North]];

    private SimWorld world = null!;
    private Rolls<M11sMeteorainRolls> rolls = null!;
    private SimEnemy? tyrant;
    private readonly List<Vector2> rocks = [];
    private readonly List<SimCharacter> prey = [];
    private Vector3? broken;

    public void Run(SimWorld worldParam, Rolls<M11sMeteorainRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sMeteorainRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(1.00f, () => tyrant?.Cast(ActionId.Meteorain, animationLock: 1.1f));
        foreach (var drop in Drops)
        {
            world.Events.Add(drop - PreyLead, MarkPrey);
            world.Events.Add(drop, Drop);
        }
        for (var round = 0; round < Fireballs.Length; round++)
        {
            var r = round;
            world.Events.Add(Fireballs[r] - 5.31f, () => tyrant?.Cast(ActionId.FearsomeFireball, animationLock: 1.1f));
            world.Events.Add(Fireballs[r], () => Fireball(r));
            world.Events.Add(Fireballs[r] + RockExplodes - 2.7f, () =>
            {
                if (broken is { } at)
                    tyrant?.CastFromHelper(M11sActions.CometExplosion, at: new Placement(at, 0f));
                broken = null;
            });
        }
        for (var round = 0; round < Tethers.Length; round++)
        {
            var r = round;
            world.Events.Add(Tethers[r], () => Tether(r));
        }
        world.Events.Add(47.79f, () => tyrant?.Cast(ActionId.TripleTyrannhilation, animationLock: 0.6f));
        world.Events.Add(49.62f, () => tyrant?.Cast(ActionId.TripleTyrannhilationCast, animationLock: 1.1f));
        foreach (var shockwave in Shockwaves)
            world.Events.Add(shockwave, Shockwave);
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();

    private static Vector2 Flat(SimCharacter m) => new(m.Position.X, m.Position.Z);

    private static bool IsTank(SimCharacter m) => m is ISimPartyMember p && p.Role.IsTank();

    private void MarkPrey()
    {
        prey.Clear();
        prey.AddRange(Alive().OrderBy(m => Flat(m).Length()).Take(2));
    }

    private void Drop()
    {
        foreach (var target in prey.Where(m => m.IsAlive()).ToList())
        {
            var at = Flat(target);
            tyrant?.CastFromHelper(M11sActions.CosmicKiss, target, at: target.Placement());
            foreach (var other in Alive().Where(m => m != target && Vector2.Distance(Flat(m), at) <= BaitRadius))
                other.Die(ActionId.CosmicKiss, "Cosmic Kiss drops a meteor on each prey: everyone else stays out of it");
            if (rocks.Any(r => Vector2.Distance(r, at) <= RocksTooClose))
                foreach (var member in Alive())
                    member.Die(ActionId.CosmicKiss, "two rocks landed too close together and exploded: spread the meteor drops");
            rocks.Add(at);
        }
        prey.Clear();
    }

    private void Fireball(int round)
    {
        tyrant?.Cast(ActionId.FearsomeFireballCharge, animationLock: 0.6f);
        var eligible = Alive().Where(m => !IsTank(m) && !prey.Contains(m)).ToList();
        if (eligible.Count == 0) return;
        var target = eligible[rolls.FireballPick(round) % eligible.Count];
        var forward = Vector2.Normalize(Flat(target));
        var facing = MathF.Atan2(forward.X, forward.Y);
        tyrant?.TeleportTo(new Placement(Vector3.Zero, facing));

        var players = Alive()
            .Select(m => (Member: m, Along: Vector2.Dot(Flat(m), forward), Across: MathF.Abs(Cross(forward, Flat(m)))))
            .Where(x => x.Along >= 0f && x.Across <= LineHalfWidth + 0.5f)
            .OrderBy(x => x.Along)
            .ToList();
        var rock = rocks
            .Select(r => (Rock: r, Along: Vector2.Dot(r, forward), Across: MathF.Abs(Cross(forward, r))))
            .Where(x => x.Along >= 0f && x.Across <= LineHalfWidth)
            .OrderBy(x => x.Along)
            .Cast<(Vector2 Rock, float Along, float Across)?>()
            .FirstOrDefault();

        foreach (var hit in players.Where(x => prey.Contains(x.Member)))
            hit.Member.Die(ActionId.FearsomeFireballCharge, "the meteor prey stay out of Fearsome Fireball");
        if (round == 0)
        {
            if (players.Count > 0 && !IsTank(players[0].Member))
                players[0].Member.Die(ActionId.FearsomeFireballCharge, "the tanks stand in front for the first Fearsome Fireball");
            return;
        }
        foreach (var hit in players.Where(x => IsTank(x.Member)))
            hit.Member.Die(ActionId.FearsomeFireballCharge, "after the first Fearsome Fireball the tanks hold tethers and stay out of the line");
        if (rock is { } blocker && (players.Count == 0 || blocker.Along < players[0].Along))
        {
            rocks.Remove(blocker.Rock);
            var at = new Vector3(blocker.Rock.X, 0f, blocker.Rock.Y);
            broken = at;
        }
        else if (players.Count > 0)
            players[0].Member.Die(ActionId.FearsomeFireballCharge, "hide behind a rock for Fearsome Fireball: the rock takes the front");
    }

    public static List<(Vector2 Portal, Vector2 Rock)> TetherPairs(int round, IReadOnlyList<Vector2> rocks)
    {
        var free = rocks.ToList();
        var pairs = new List<(Vector2, Vector2)>();
        foreach (var portal in Portals[round])
        {
            if (free.Count == 0) break;
            var rock = free.OrderBy(r => Vector2.Distance(r, portal)).First();
            free.Remove(rock);
            pairs.Add((portal, rock));
        }
        return pairs;
    }

    private void Tether(int round)
    {
        var used = new HashSet<SimCharacter>();
        foreach (var (portal, rock) in TetherPairs(round, rocks))
        {
            var taker = Alive().Where(m => IsTank(m) && !used.Contains(m) && SegmentDistance(Flat(m), portal, rock) <= TetherReach)
                .OrderBy(m => SegmentDistance(Flat(m), portal, rock)).FirstOrDefault();
            if (taker != null)
            {
                used.Add(taker);
                continue;
            }
            rocks.Remove(rock);
            foreach (var member in Alive().Where(m => Vector2.Distance(Flat(m), rock) <= 8f))
                member.Die(ActionId.ForegoneFatality, "a Foregone Fatality tether nobody took blew up its rock: a tank stands on each tether");
        }
    }

    private void Shockwave()
    {
        tyrant?.CastFromHelper(M11sActions.Shockwave, at: new Placement(Vector3.Zero, 0f));
        foreach (var member in Alive())
        {
            var p = Flat(member);
            var length = p.Length();
            var dir = length > 0.01f ? p / length : Vector2.UnitY;
            var hidden = rocks.Any(r =>
            {
                var along = Vector2.Dot(r, dir);
                return along > 0f && along < length && MathF.Abs(Cross(dir, r)) < RockRadius;
            });
            if (!hidden)
                member.Die(ActionId.Shockwave, "Triple Tyrannhilation: stay behind a rock from the Tyrant, and each hit breaks the nearest rock");
        }
        if (rocks.Count > 0)
            rocks.Remove(rocks.OrderBy(r => r.Length()).First());
    }

    public static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        var t = Math.Clamp(Vector2.Dot(p - a, ab) / ab.LengthSquared(), 0f, 1f);
        return Vector2.Distance(p, a + ab * t);
    }

    private static float Cross(Vector2 a, Vector2 b) => a.X * b.Y - a.Y * b.X;
}
