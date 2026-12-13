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
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s.Flatliner;

// Flatliner knocks everyone 15 out from the middle and drops the middle strip, leaving a platform each
// side. Majestic Meteor then makes four towers for two players each that throw their soakers 23 away from
// the tower centre, and tethers one player of each pair to a portal on their wall. Fire Breath marks the
// four players closest to the Tyrant for a 6-wide line, three sets of puddles drop under everyone, and at
// the end the tethers fire 10-wide lines from their portals (the tethered player must be 48 away), and
// Majestic Meteorain fires a 10-wide line down the inner or outer half of each platform.
// Timings from one logged pull. UNVERIFIED: the portal positions, the stretch distance (VBM's estimate),
// one tether per tower pair, the same Meteorain half on both platforms, and lethal puddles.
public sealed class M11sFlatlinerScenario : IScenario<M11sFlatlinerRolls>
{
    public string Name => "Flatliner: Majestic Meteor";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sFlatlinerAi()];

    public const float FlatlinerKnock = 6.98f;
    public const float FlatlinerPush = 15f;
    public const float GapHalfWidth = 6f;
    public const float TowersCall = 24.59f;
    public const float TowersLand = 34.29f;
    public const float TowerPush = 23f;
    public const float TowerRadius = 4f;
    public const float FireBreathCast = 40.30f;
    public static readonly float[] PuddleCalls = [42.59f, 44.60f, 46.60f];
    public const float LinesLand = 49.08f;
    public const float StretchDistance = 48f;

    public static readonly PartyRole[][] Pairs =
    [
        [PartyRole.MainTank, PartyRole.PhysRangedDps],
        [PartyRole.ShieldHealer, PartyRole.MeleeDpsA],
        [PartyRole.OffTank, PartyRole.CasterDps],
        [PartyRole.RegenHealer, PartyRole.MeleeDpsB],
    ];

    public static Vector2 Tower(int pair) => new(pair < 2 ? -16f : 16f, pair % 2 == 0 ? -11f : 11f);

    public static Vector2 Portal(int pair) => new(pair < 2 ? -26f : 26f, pair % 2 == 0 ? -15f : 15f);

    public static PartyRole Tethered(Rolls<M11sFlatlinerRolls> rolls, int pair) => Pairs[pair][rolls.FirstTethered(pair) ? 0 : 1];

    private SimWorld world = null!;
    private Rolls<M11sFlatlinerRolls> rolls = null!;
    private SimEnemy? tyrant;
    private readonly List<SimCharacter> prey = [];

    public void Run(SimWorld worldParam, Rolls<M11sFlatlinerRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sFlatlinerRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(1.00f, () => tyrant?.Cast(ActionId.Flatliner, animationLock: 1.1f));
        world.Events.Add(FlatlinerKnock, () =>
        {
            world.EnforceArenaBoundary(new RectArena(-26f, 26f, -20f, 20f), "fell off the platform");
            foreach (var member in Alive())
                member.Push(MathF.Atan2(member.Position.X, member.Position.Z), FlatlinerPush, 0.5f);
        });
        for (var t = FlatlinerKnock + 1f; t < LinesLand + 1f; t += 0.25f)
            if (t < TowersLand || t > TowersLand + 1.1f)
                world.Events.Add(t, () => CheckGap(ActionId.Flatliner));
        world.Events.Add(16.16f, () => tyrant?.Cast(ActionId.MajesticMeteor, animationLock: 1.1f));
        world.Events.Add(TowersCall, () =>
        {
            for (var pair = 0; pair < Pairs.Length; pair++)
            {
                var t = Tower(pair);
                tyrant?.CastFromHelper(M11sActions.ExplosionTower, at: new Placement(new Vector3(t.X, 0f, t.Y), 0f));
            }
        });
        world.Events.Add(TowersLand, () =>
        {
            for (var pair = 0; pair < Pairs.Length; pair++)
            {
                var t = Tower(pair);
                foreach (var member in Alive().Where(m => Vector2.Distance(Flat(m), t) <= TowerRadius + 0.5f))
                {
                    var away = Flat(member) - t;
                    member.Push(MathF.Atan2(away.X, away.Y), TowerPush, 0.6f);
                }
            }
        });
        world.Events.Add(FireBreathCast, () =>
        {
            tyrant?.Cast(ActionId.FireBreath, animationLock: 1.1f);
            prey.Clear();
            prey.AddRange(Alive().OrderBy(m => Flat(m).Length()).Take(4));
        });
        foreach (var call in PuddleCalls)
            world.Events.Add(call, () =>
            {
                foreach (var member in Alive())
                    tyrant?.CastFromHelper(M11sActions.MajesticMeteorPuddle, at: new Placement(member.Position, 0f));
            });
        world.Events.Add(LinesLand, Lines);
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();

    private static Vector2 Flat(SimCharacter m) => new(m.Position.X, m.Position.Z);

    private void CheckGap(uint actionId)
    {
        foreach (var member in Alive().Where(m => MathF.Abs(m.Position.X) < GapHalfWidth))
            member.Die(actionId, "Flatliner leaves a gap down the middle: stay on a platform");
    }

    private void Lines()
    {
        var hits = new List<(SimCharacter Member, string Why)>();
        foreach (var target in prey.Where(m => m.IsAlive()))
        {
            var dir = Vector2.Normalize(Flat(target));
            tyrant?.CastFromHelper(M11sActions.FireBreathLine, at: new Placement(Vector3.Zero, MathF.Atan2(dir.X, dir.Y)));
            foreach (var other in InLine(Vector2.Zero, dir, 3f).Where(m => m != target))
                hits.Add((other, "a Fire Breath line runs from the Tyrant through each prey: stay out of the other lines"));
        }
        for (var pair = 0; pair < Pairs.Length; pair++)
        {
            if (world.Party.Get(Tethered(rolls, pair)) is not { } tethered || !tethered.IsAlive()) continue;
            var portal = Portal(pair);
            var dir = Vector2.Normalize(Flat(tethered) - portal);
            tyrant?.CastFromHelper(M11sActions.MajesticMeteowrath, at: new Placement(new Vector3(portal.X, 0f, portal.Y), MathF.Atan2(dir.X, dir.Y)));
            if (prey.Contains(tethered))
                hits.Add((tethered, "a tethered player must not also take Fire Breath: the tethers stay away from the Tyrant while the others take the prey"));
            if (Vector2.Distance(Flat(tethered), portal) < StretchDistance)
                hits.Add((tethered, "stretch the Majestic Meteowrath tether: cross to the far corner of the other platform"));
            foreach (var other in InLine(portal, dir, 5f).Where(m => m != tethered))
                hits.Add((other, "Majestic Meteowrath fires a wide line from each portal through its tethered player: stay out of them"));
        }
        var lineX = rolls.MeteorainOnOuterHalf ? 21f : 11f;
        foreach (var x in new[] { -lineX, lineX })
        {
            tyrant?.CastFromHelper(M11sActions.MajesticMeteorain, at: new Placement(new Vector3(x, 0f, -25f), 0f));
            foreach (var member in Alive().Where(m => MathF.Abs(m.Position.X - x) <= 5.5f))
                hits.Add((member, "Majestic Meteorain covers one half of each platform: stand in the other half"));
        }
        foreach (var (member, why) in hits)
            if (member.IsAlive())
                member.Die(ActionId.MajesticMeteowrath, why);
    }

    private IEnumerable<SimCharacter> InLine(Vector2 origin, Vector2 dir, float halfWidth) =>
        Alive().Where(m =>
        {
            var p = Flat(m) - origin;
            return Vector2.Dot(p, dir) >= 0f && MathF.Abs(dir.X * p.Y - dir.Y * p.X) <= halfWidth + 0.5f;
        });
}
