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

namespace AnoMech.Scenarios.M11s.EclipticStampede;

// Ecliptic Stampede: Mammoth Meteors at two opposite intercardinals (proximity, taken as lethal within 20),
// Atomic Impact prey on two of the four players furthest from the Tyrant that drop six fire puddles 3s apart,
// six Majestic Meteor puddle sets under everyone else 2s apart, then four inner-intercardinal towers: two
// Cosmic Kiss towers for one tank each and two Weighty Impact towers for two others. One soaker per tower is
// tethered to a cardinal portal that fires a 10-wide line through them (must be stretched far away), and the
// Tyrant ends with Four-way (four shared lines on the four closest) or Two-way Fireball (two lines), where a
// tethered player must not be the closest in a line.
// Timings from one logged pull. UNVERIFIED: the meteor falloff, the fire puddles lasting until 33s, the stretch
// distance, the tower corners and portal pairing beyond the logged pull, and the shares needed per line.
public sealed class M11sEclipticStampedeScenario : IScenario<M11sEclipticStampedeRolls>
{
    public string Name => "Ecliptic Stampede";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sEclipticStampedeAi()];

    public const float PreyMarked = 7.14f;
    public const float MeteorsLand = 13.12f;
    public const float MeteorFalloff = 20f;
    public static readonly float[] AtomicDrops = [13.16f, 16.19f, 19.17f, 22.20f, 25.18f, 28.17f];
    public const float AtomicRadius = 5f;
    public const float FirePuddleDelay = 1.2f;
    public const float FirePuddlesGone = 33.0f;
    public static readonly float[] MeteorSnapshots = [13.16f, 15.16f, 17.16f, 19.17f, 21.18f, 23.18f];
    public const float TowersCall = 24.49f;
    public const float TowersLand = 29.19f;
    public const float TowerRadius = 4f;
    public const float FireballCast = 36.18f;
    public const float MeteowrathLands = 38.77f;
    public const float StretchDistance = 35f;
    public const float FireballLands = 42.96f;

    public static readonly Vector2[] CornerSigns = [new(1f, -1f), new(1f, 1f), new(-1f, 1f), new(-1f, -1f)];
    public static readonly Vector2[] Portals = [new(0f, -25f), new(25f, 0f), new(0f, 25f), new(-25f, 0f)];
    public static readonly int[][] WeightyCombos = [[0, 1], [1, 2], [2, 3], [3, 0], [0, 2], [1, 3]];
    public static readonly int[][] PreyCombos = [[0, 1], [0, 2], [0, 3], [1, 2], [1, 3], [2, 3]];

    public static Vector2 Tower(int corner) => CornerSigns[corner] * 7.78f;
    public static Vector2 FarCorner(int corner) => CornerSigns[corner] * 19f;
    public static int StretchCorner(int tower, int turn) => ((tower + turn) % 4 + 2) % 4;
    public static Vector2 PortalFor(int tower, int turn) => Portals[(tower + turn) % 4];
    public static Vector2[] Meteors(bool northEast) => northEast ? [new(15f, -15f), new(-15f, 15f)] : [new(-15f, -15f), new(15f, 15f)];

    private SimWorld world = null!;
    private Rolls<M11sEclipticStampedeRolls> rolls = null!;
    private SimEnemy? tyrant;
    private readonly List<SimCharacter> prey = [];
    private readonly List<(Vector2 At, float From)> firePuddles = [];
    private readonly List<(SimCharacter Member, int Tower)> tethers = [];

    public void Run(SimWorld worldParam, Rolls<M11sEclipticStampedeRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sEclipticStampedeRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(1.00f, () => tyrant?.Cast(ActionId.EclipticStampede, animationLock: 1.1f));
        var meteors = Meteors(rolls.MeteorsNorthEast);
        world.Events.Add(PreyMarked, () =>
        {
            foreach (var m in meteors)
                tyrant?.CastFromHelper(M11sActions.MammothMeteor, at: new Placement(new Vector3(m.X, 0f, m.Y), 0f));
            var furthest = Alive().OrderByDescending(m => Flat(m).Length()).Take(4).OrderBy(Role).ToList();
            prey.Clear();
            if (furthest.Count == 4)
                prey.AddRange(PreyCombos[rolls.PreyPick].Select(i => furthest[i]));
        });
        world.Events.Add(MeteorsLand, () =>
        {
            foreach (var member in Alive().Where(m => meteors.Any(x => Vector2.Distance(Flat(m), x) < MeteorFalloff)))
                member.Die(ActionId.MammothMeteor, "Mammoth Meteor hits hardest near where it lands: get to the middle or the safe intercardinals");
        });
        foreach (var drop in AtomicDrops)
            world.Events.Add(drop, () =>
            {
                foreach (var target in prey.Where(m => m.IsAlive()).ToList())
                {
                    var at = Flat(target);
                    tyrant?.CastFromHelper(M11sActions.AtomicImpact, target, at: target.Placement());
                    foreach (var other in Alive().Where(m => m != target && Vector2.Distance(Flat(m), at) <= AtomicRadius))
                        other.Die(ActionId.AtomicImpact, "Atomic Impact hits around each prey: keep away from them");
                    firePuddles.Add((at, drop + FirePuddleDelay));
                }
            });
        for (var t = AtomicDrops[0] + 0.5f; t < FirePuddlesGone; t += 0.25f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive().Where(m => firePuddles.Any(p => p.From <= now && Vector2.Distance(Flat(m), p.At) <= AtomicRadius)))
                    member.Die(ActionId.AtomicImpact, "Atomic Impact leaves fire on the ground: the prey drop it along the walls and everyone keeps out");
            });
        }
        foreach (var snapshot in MeteorSnapshots)
            world.Events.Add(snapshot, () =>
            {
                foreach (var member in Alive().Where(m => !prey.Contains(m)))
                    tyrant?.CastFromHelper(M11sActions.EclipticMajesticMeteor, at: new Placement(member.Position, 0f));
            });

        var weighty = WeightyCombos[rolls.WeightyCorners];
        world.Events.Add(TowersCall, () =>
        {
            for (var c = 0; c < 4; c++)
            {
                var t = Tower(c);
                var action = weighty.Contains(c) ? M11sActions.WeightyImpact : M11sActions.EclipticCosmicKiss;
                tyrant?.CastFromHelper(action, at: new Placement(new Vector3(t.X, 0f, t.Y), 0f));
            }
        });
        world.Events.Add(TowersLand, () =>
        {
            tethers.Clear();
            for (var c = 0; c < 4; c++)
            {
                var soakers = Alive().Where(m => Vector2.Distance(Flat(m), Tower(c)) <= TowerRadius + 0.5f).OrderBy(Role).ToList();
                var isWeighty = weighty.Contains(c);
                foreach (var m in soakers)
                {
                    if (isWeighty && (IsTank(m) || prey.Contains(m)))
                        m.Die(ActionId.WeightyImpact, "the Weighty Impact towers are for two non-tanks without prey");
                    if (!isWeighty && !IsTank(m))
                        m.Die(ActionId.EclipticCosmicKiss, "the Cosmic Kiss towers are for one tank each");
                }
                soakers = soakers.Where(m => m.IsAlive()).ToList();
                if (soakers.Count == 0) continue;
                var pick = isWeighty && soakers.Count > 1 && !rolls.WeightyTetherFirst(Array.IndexOf(weighty, c)) ? 1 : 0;
                tethers.Add((soakers[pick], c));
            }
        });
        world.Events.Add(FireballCast, () => tyrant?.Cast(rolls.FourWay ? ActionId.FourWayFireball : ActionId.TwoWayFireball, animationLock: 1.1f));
        world.Events.Add(MeteowrathLands, Meteowrath);
        world.Events.Add(FireballLands, Fireball);
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();

    private static Vector2 Flat(SimCharacter m) => new(m.Position.X, m.Position.Z);
    private static int Role(SimCharacter m) => m is ISimPartyMember p ? (int)p.Role : 99;
    private static bool IsTank(SimCharacter m) => m is ISimPartyMember p && p.Role.IsTank();

    private IEnumerable<(SimCharacter Member, float Along)> InLine(Vector2 origin, Vector2 dir, float halfWidth) =>
        Alive().Select(m => (Member: m, P: Flat(m) - origin))
            .Where(x => Vector2.Dot(x.P, dir) >= 0f && MathF.Abs(dir.X * x.P.Y - dir.Y * x.P.X) <= halfWidth + 0.5f)
            .Select(x => (x.Member, Vector2.Dot(x.P, dir)));

    private void Meteowrath()
    {
        var hits = new List<(SimCharacter, string)>();
        foreach (var (member, tower) in tethers.Where(t => t.Member.IsAlive()))
        {
            var portal = PortalFor(tower, rolls.PortalTurn);
            var dir = Vector2.Normalize(Flat(member) - portal);
            tyrant?.CastFromHelper(M11sActions.EclipticMeteowrath, at: new Placement(new Vector3(portal.X, 0f, portal.Y), MathF.Atan2(dir.X, dir.Y)));
            if (Vector2.Distance(Flat(member), portal) < StretchDistance)
                hits.Add((member, "stretch the Majestic Meteowrath tether to the far wall and round into the corner"));
            foreach (var (other, _) in InLine(portal, dir, 5f).Where(x => x.Member != member))
                hits.Add((other, "the Majestic Meteowrath lines form a # across the arena: the middle is safe"));
        }
        foreach (var (m, why) in hits)
            if (m.IsAlive())
                m.Die(ActionId.EclipticMeteowrath, why);
    }

    private void Fireball()
    {
        var lines = rolls.FourWay ? 4 : 2;
        var need = 8 / lines;
        var targets = Alive().OrderBy(m => Flat(m).Length()).Take(lines).ToList();
        var hitCount = new Dictionary<SimCharacter, int>();
        var hits = new List<(SimCharacter, string)>();
        foreach (var target in targets)
        {
            var dir = Vector2.Normalize(Flat(target));
            tyrant?.CastFromHelper(M11sActions.FireballLine with { ActionId = rolls.FourWay ? ActionId.FourWayFireballLine : ActionId.TwoWayFireballLine },
                at: new Placement(Vector3.Zero, MathF.Atan2(dir.X, dir.Y)));
            var inLine = InLine(Vector2.Zero, dir, 3f).OrderBy(x => x.Along).Select(x => x.Member).ToList();
            foreach (var m in inLine)
                hitCount[m] = hitCount.GetValueOrDefault(m) + 1;
            if (inLine.Count < need)
                hits.AddRange(inLine.Select(m => (m, $"each Fireball line needs {need} players sharing it")));
            else if (tethers.Any(t => t.Member == inLine[0]))
                hits.Add((inLine[0], "a tethered player already has the fire vulnerability: bait the Fireball from inside and let them stand further out"));
        }
        foreach (var (m, count) in hitCount.Where(x => x.Value > 1))
            hits.Add((m, "stand in only one Fireball line"));
        foreach (var (m, why) in hits)
            if (m.IsAlive())
                m.Die(rolls.FourWay ? ActionId.FourWayFireballLine : ActionId.TwoWayFireballLine, why);
    }
}
