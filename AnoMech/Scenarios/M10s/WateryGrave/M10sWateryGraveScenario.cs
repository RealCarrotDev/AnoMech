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

namespace AnoMech.Scenarios.M10s.WateryGrave;

// Watery Grave: Deep Aerial's two-player tower traps its soakers in a bubble in the middle (they
// are immune to the waves) and the arena turns round. Six times, each boss tethers a random free
// player and sends an 8-wide wave from where he stands through them, then ends up at the wall
// beyond. The tethered player must be at least 28 away; anyone else in a wave dies. Red Hot's
// fire wave must clip the bubble every time and Deep Blue's water wave never, or the bubble
// survives and wipes the party. Timings and boss starts from a logged pull.
// UNVERIFIED: the stretch distance (VBM's guess), that a wave kills bystanders, and the starts.
public sealed class M10sWateryGraveScenario : IScenario<M10sWateryGraveRolls>
{
    public string Name => "Watery Grave: Deep Aerial and Xtreme Wave";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sWateryGraveAi()];

    public static readonly PartyRole[] Free =
        [PartyRole.MainTank, PartyRole.OffTank, PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];

    public const float DeepAerialCastAt = 1.0f;
    public const float TowerLands = 6.97f;
    public const float ArenaRadius = 20f;
    public const float BossesSetAt = 12.0f;
    public static readonly float[] WavesLand = [18.34f, 26.89f, 35.45f, 44.04f, 52.60f, 61.21f];
    public const float WaveCastLead = 5.17f;
    public const float EnrageAt = 63.5f;

    public const float TowerRadius = 6f;
    public const float BubbleRadius = 4f;
    public const float WaveHalfWidth = 4f;
    public const float WaveLength = 60f;
    public const float Stretch = 28f;
    public const float WallRadius = 19f;
    public static readonly Vector2 RedStart = new(14.12f, 14.12f);
    public static readonly Vector2 BlueStart = new(-14.12f, 14.12f);

    private const float TowerCast = 5.7f;

    public static Vector2 Frame(Rolls<M10sWateryGraveRolls> rolls, Vector2 p) => new(rolls.WaterWest ? p.X : -p.X, rolls.South ? p.Y : -p.Y);

    public static PartyRole FireTarget(Rolls<M10sWateryGraveRolls> rolls, int wave) => Free[rolls.FirePicks[wave]];

    public static PartyRole WaterTarget(Rolls<M10sWateryGraveRolls> rolls, int wave) => Free[(rolls.FirePicks[wave] + rolls.WaterOffsets[wave]) % Free.Length];

    public static Vector2 EndOf(Vector2 source, Vector2 target)
    {
        var d = Vector2.Normalize(target - source);
        var b = Vector2.Dot(source, d);
        var t = -b + MathF.Sqrt(MathF.Max(0f, b * b - source.LengthSquared() + WallRadius * WallRadius));
        return source + d * t;
    }

    public static bool InWave(Vector2 source, Vector2 target, Vector2 point, float extra)
    {
        var d = Vector2.Normalize(target - source);
        var rel = point - source;
        var along = Vector2.Dot(rel, d);
        var across = MathF.Abs(rel.X * d.Y - rel.Y * d.X);
        return along >= -extra && along <= WaveLength + extra && across <= WaveHalfWidth + extra;
    }

    private SimWorld world = null!;
    private Rolls<M10sWateryGraveRolls> rolls = null!;
    private SimEnemy? redHot;
    private SimEnemy? deepBlue;
    private SimEnemy? bubble;
    private readonly SimTether?[] waveTethers = new SimTether?[2];

    public const float StunFor = 1.25f;
    public const float ScathingSteamAfter = 0.73f;

    public void Run(SimWorld worldParam, Rolls<M10sWateryGraveRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        waveTethers[0] = waveTethers[1] = null;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sWateryGraveRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            redHot = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.RedHot,
                NameId: BNpcNameId.RedHot,
                Level: Level,
                Targetable: true,
                Placement: new Placement(new Vector3(3f, 0f, -3f), MathF.PI)));
            deepBlue = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.DeepBlue,
                NameId: BNpcNameId.DeepBlue,
                Level: Level,
                Targetable: true,
                Placement: new Placement(new Vector3(-3f, 0f, -3f), MathF.PI)));
        });
        world.Events.Add(DeepAerialCastAt, () => deepBlue?.Cast(ActionId.DeepAerialBoss, animationLock: 1.1f));
        world.Events.Add(TowerLands - TowerCast, () => deepBlue?.CastFromHelper(M10sActions.DeepAerialTower, at: new Placement(Vector3.Zero, 0f)));

        var trapped = new HashSet<SimCharacter>();
        world.Events.Add(TowerLands, () =>
        {
            foreach (var member in Alive().Where(m => Flat(m).Length() <= TowerRadius))
            {
                trapped.Add(member);
                member.AddStatus(StatusId.Stun, StunFor + 0.75f);
                world.Events.Add(StunFor, () => member.AddStatus(StatusId.WateryGrave, 60f));
            }
            world.Events.Add(StunFor, () => bubble = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.WateryGrave,
                Level: Level,
                Targetable: true,
                Placement: new Placement(Vector3.Zero, 0f))));
            world.EnforceArenaBoundary(new CircleArena(ArenaRadius), "Went past the arena's edge.");
        });

        var red = Frame(rolls, RedStart);
        var blue = Frame(rolls, BlueStart);
        world.Events.Add(BossesSetAt, () =>
        {
            M10sFx.Jump(world, redHot, Facing(red, Vector2.Zero));
            M10sFx.Jump(world, deepBlue, Facing(blue, Vector2.Zero));
        });

        var failures = new List<string>();
        for (var wave = 0; wave < WavesLand.Length; wave++)
        {
            var w = wave;
            world.Events.Add(WavesLand[w] - WaveCastLead, () =>
            {
                redHot?.Cast(w == 0 ? ActionId.XtremeWaveRedFirst : ActionId.XtremeWaveRedRest, animationLock: 1.1f);
                deepBlue?.Cast(w == 0 ? ActionId.XtremeWaveBlueFirst : ActionId.XtremeWaveBlueRest, animationLock: 1.1f);
                var fireTarget = world.Party.Get(FireTarget(rolls, w));
                var waterTarget = world.Party.Get(WaterTarget(rolls, w));
                M10sFx.Marker(fireTarget, IconId.BubbleTetherRed);
                M10sFx.Marker(waterTarget, IconId.BubbleTetherBlue);
                TetherWave(0, redHot, fireTarget);
                TetherWave(1, deepBlue, waterTarget);
            });
            world.Events.Add(WavesLand[w], () =>
            {
                var fire = world.Party.Get(FireTarget(rolls, w));
                var water = world.Party.Get(WaterTarget(rolls, w));
                var fireAt = fire is { } f && f.IsAlive() ? Flat(f) : -red;
                var waterAt = water is { } wt && wt.IsAlive() ? Flat(wt) : -blue;

                foreach (var tether in waveTethers) tether?.Despawn();
                waveTethers[0] = waveTethers[1] = null;
                world.Events.Add(ScathingSteamAfter, () => bubble?.Cast(ActionId.ScathingSteam, animationLock: 0.6f));
                redHot?.CastFromHelper(M10sActions.XtremeWaveRed, at: Facing(red, fireAt));
                deepBlue?.CastFromHelper(M10sActions.XtremeWaveBlue, at: Facing(blue, waterAt));

                if (!InWave(red, fireAt, Vector2.Zero, BubbleRadius))
                    failures.Add("Red Hot's fire wave missed the bubble: the fire-tethered player lines it up through the middle every time");
                if (InWave(blue, waterAt, Vector2.Zero, BubbleRadius))
                    failures.Add("Deep Blue's water wave touched the bubble and shielded it: the water-tethered player keeps the wave well to one side");

                foreach (var member in Alive().Where(m => !trapped.Contains(m)))
                {
                    var at = Flat(member);
                    if (member == fire && Vector2.Distance(red, at) < Stretch)
                        member.Die(ActionId.XtremeWaveRed, "Xtreme Wave kills its target up close: stretch the tether right across the arena");
                    else if (member == water && Vector2.Distance(blue, at) < Stretch)
                        member.Die(ActionId.XtremeWaveBlue, "Xtreme Wave kills its target up close: stretch the tether right across the arena");
                    else if (member != fire && InWave(red, fireAt, at, 0f))
                        member.Die(ActionId.XtremeWaveRed, "Red Hot's wave runs from him through his target: keep out of its line");
                    else if (member != water && InWave(blue, waterAt, at, 0f))
                        member.Die(ActionId.XtremeWaveBlue, "Deep Blue's wave runs from him through his target: keep out of its line");
                }

                red = EndOf(red, fireAt);
                blue = EndOf(blue, waterAt);
                redHot?.TeleportTo(Facing(red, Vector2.Zero));
                deepBlue?.TeleportTo(Facing(blue, Vector2.Zero));
            });
        }

        world.Events.Add(EnrageAt, () =>
        {
            if (failures.Count == 0 && trapped.Count > 0) return;
            var reason = failures.FirstOrDefault() ?? "nobody was trapped in the Watery Grave";
            foreach (var member in Alive())
                member.Die(ActionId.ImpactZone, reason);
        });
    }

    // Retail swaps the tether to its stretched look once the target is far enough.
    private void TetherWave(int slot, SimEnemy? boss, SimCharacter? target)
    {
        if (boss is null || target is null || !target.IsAlive()) return;
        waveTethers[slot] = world.Tether(boss, target, TetherId.Unstretched);
        for (var t = 0.25f; t < WaveCastLead; t += 0.25f)
            world.Events.Add(t, () =>
            {
                if (waveTethers[slot] is not { IsActive: true } tether) return;
                var stretched = Vector3.Distance(boss.Position, target.Position) >= Stretch;
                if (stretched == (tether.TetherId == TetherId.Stretched)) return;
                tether.Despawn();
                waveTethers[slot] = world.Tether(boss, target, stretched ? TetherId.Stretched : TetherId.Unstretched);
            });
    }

    private static Placement Facing(Vector2 from, Vector2 to) =>
        new(new Vector3(from.X, 0f, from.Y), MathF.Atan2(to.X - from.X, to.Y - from.Y));

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
