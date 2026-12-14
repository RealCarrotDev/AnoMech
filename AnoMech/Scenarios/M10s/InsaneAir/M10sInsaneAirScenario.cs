using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s.InsaneAir;

public enum Board { Spread, Stack, Buster }

// Insane Air 1: Red Hot and Deep Blue each dash across a 3x3 grid of surfboards four times. The board
// decides the move: Snap fires 45-degree cones at the four players closest to the boss, Re-Entry fires one
// cone at the closest that four must share, and Vertical is a 6-yalm buster on the closest, who must be a
// tank. Red Hot's hits leave fire 1.2s later for the rest of the mechanic.
// The board sequence and timings are from one logged pull. UNVERIFIED: other sequences, and Deep Blue's
// hits setting off fire (not modelled).
public sealed class M10sInsaneAirScenario : IScenario<M10sInsaneAirRolls>
{
    public string Name => "Insane Air 1";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sInsaneAirAi()];

    public static readonly float[] Resolves = [9.91f, 17.26f, 24.61f, 31.96f];
    public const float DashLead = 1.16f;
    public const float BoardLead = 8.6f;
    public const float FireDelay = 1.2f;
    public const float ConeHalfAngle = MathF.PI / 8f;
    public const float BusterRadius = 6f;

    public static readonly Vector2 RedStart = new(13f, 13f), BlueStart = new(-13f, -13f);
    public static readonly Vector2[] RedPath = [new(0f, 13f), new(-13f, 13f), new(-13f, 0f), new(0f, 0f)];
    public static readonly Vector2[] BluePath = [new(0f, -13f), new(13f, -13f), new(13f, 0f), new(13f, 13f)];
    public static readonly Board[] RedBoards = [Board.Buster, Board.Spread, Board.Stack, Board.Spread];
    public static readonly Board[] BlueBoards = [Board.Spread, Board.Stack, Board.Spread, Board.Buster];

    public static Vector2 Place(Vector2 logged, int quarterTurns, bool mirrored)
    {
        var v = mirrored ? new Vector2(-logged.X, logged.Y) : logged;
        for (var i = 0; i < quarterTurns; i++)
            v = new Vector2(v.Y, -v.X);
        return v;
    }

    private SimWorld world = null!;
    private Rolls<M10sInsaneAirRolls> rolls = null!;
    private SimEnemy? redHot, deepBlue;
    private M10sFx fx = null!;
    private readonly List<(Vector2 Origin, Vector2 Dir, float Radius, float From)> fires = [];

    public void Run(SimWorld worldParam, Rolls<M10sInsaneAirRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        fx = new M10sFx(world);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sInsaneAirRolls>>)AiStrats[idx]).Run(rolls, world);

        Vector2 P(Vector2 v) => Place(v, rolls.QuarterTurns, rolls.Mirrored);
        world.Events.Add(0.00f, () =>
        {
            redHot = Spawn(BNpcBaseId.RedHot, BNpcNameId.RedHot, P(RedStart));
            deepBlue = Spawn(BNpcBaseId.DeepBlue, BNpcNameId.DeepBlue, P(BlueStart));
        });
        world.Events.Add(1.00f, () =>
        {
            redHot?.Cast(ActionId.InsaneAirRedFirst, animationLock: 1.1f);
            deepBlue?.Cast(ActionId.InsaneAirBlueFirst, animationLock: 1.1f);
        });
        for (var k = 0; k < Resolves.Length; k++)
        {
            var step = k;
            if (k > 0)
                world.Events.Add(Resolves[k - 1] + 0.44f, () =>
                {
                    redHot?.Cast(ActionId.InsaneAirRedRest, animationLock: 1.1f);
                    deepBlue?.Cast(ActionId.InsaneAirBlueRest, animationLock: 1.1f);
                });
            world.Events.Add(Resolves[k] - BoardLead, () =>
            {
                fx.ShowBoard(P(RedPath[step]), red: true, RedBoards[step]);
                fx.ShowBoard(P(BluePath[step]), red: false, BlueBoards[step]);
            });
            world.Events.Add(Resolves[k] - DashLead, () =>
            {
                redHot?.TeleportTo(new Placement(Flat3(P(RedPath[step])), 0f));
                deepBlue?.TeleportTo(new Placement(Flat3(P(BluePath[step])), 0f));
            });
            world.Events.Add(Resolves[k], () =>
            {
                Resolve(P(RedPath[step]), RedBoards[step], red: true, Resolves[step]);
                Resolve(P(BluePath[step]), BlueBoards[step], red: false, Resolves[step]);
                fx.ClearBoard(P(RedPath[step]));
                fx.ClearBoard(P(BluePath[step]));
            });
        }
        for (var t = Resolves[0] + FireDelay; t < Resolves[^1] + 2.5f; t += 0.25f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive().Where(m => fires.Any(f => f.From <= now && InFire(Flat(m), f))))
                    member.Die(ActionId.BlastingSnap, "Red Hot's Insane Air hits leave fire behind: step out of it straight away");
            });
        }
    }

    private SimEnemy Spawn(uint baseId, uint nameId, Vector2 at) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId, NameId: nameId, Level: Level, Targetable: true,
        Placement: new Placement(Flat3(at), 0f)));

    private static Vector3 Flat3(Vector2 v) => new(v.X, 0f, v.Y);
    private static Vector2 Flat(SimCharacter m) => new(m.Position.X, m.Position.Z);
    private static bool IsTank(SimCharacter m) => m is ISimPartyMember p && p.Role.IsTank();

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();

    private static bool InCone(Vector2 p, Vector2 origin, Vector2 dir)
    {
        var d = p - origin;
        var len = d.Length();
        return len <= 60f && (len < 0.01f || Vector2.Dot(d / len, dir) >= MathF.Cos(ConeHalfAngle));
    }

    private static bool InFire(Vector2 p, (Vector2 Origin, Vector2 Dir, float Radius, float From) f) =>
        f.Radius > 0f ? Vector2.Distance(p, f.Origin) <= f.Radius : InCone(p, f.Origin, f.Dir);

    private void Resolve(Vector2 boss, Board board, bool red, float at)
    {
        var source = red ? redHot : deepBlue;
        var closest = Alive().OrderBy(m => Vector2.Distance(Flat(m), boss)).ToList();
        if (closest.Count == 0) return;
        var hits = new List<(SimCharacter, string)>();
        switch (board)
        {
            case Board.Buster:
            {
                source?.Cast(red ? ActionId.VerticalBlastBoss : ActionId.VerticalPlungeBoss, animationLock: 0.6f);
                var target = closest[0];
                source?.CastFromHelper(M10sActions.InsaneAirCircle with { ActionId = red ? ActionId.VerticalBlast : ActionId.VerticalPlunge }, target, at: target.Placement());
                if (!IsTank(target))
                    hits.Add((target, "a Vertical board is a buster on whoever is closest: the tank stands right by the boss"));
                hits.AddRange(Alive().Where(m => m != target && Vector2.Distance(Flat(m), Flat(target)) <= BusterRadius)
                    .Select(m => (m, "keep away from the tank taking the Vertical buster")));
                if (red)
                {
                        fires.Add((Flat(target), Vector2.Zero, BusterRadius, at + FireDelay));
                    fx.DropFloor(FireFloor.Puddle6, Flat(target));
                }
                break;
            }
            case Board.Stack:
            {
                source?.Cast(red ? ActionId.ReEntryBlastBoss : ActionId.ReEntryPlungeBoss, animationLock: 0.6f);
                var dir = Vector2.Normalize(Flat(closest[0]) - boss);
                source?.CastFromHelper(M10sActions.InsaneAirCone with { ActionId = red ? ActionId.ReEntryBlast : ActionId.ReEntryPlunge }, at: new Placement(Flat3(boss), MathF.Atan2(dir.X, dir.Y)));
                var inside = Alive().Where(m => InCone(Flat(m), boss, dir)).ToList();
                if (inside.Count < 4)
                    hits.AddRange(inside.Select(m => (m, "a Re-Entry board is one cone on the closest player that four must share")));
                if (red)
                {
                        fires.Add((boss, dir, 0f, at + FireDelay));
                    fx.DropFloor(FireFloor.Cone, boss, MathF.Atan2(dir.X, dir.Y));
                }
                break;
            }
            default:
            {
                source?.Cast(red ? ActionId.BlastingSnapBoss : ActionId.PlungingSnapBoss, animationLock: 0.6f);
                foreach (var target in closest.Take(4))
                {
                    var dir = Vector2.Normalize(Flat(target) - boss);
                    source?.CastFromHelper(M10sActions.InsaneAirCone with { ActionId = red ? ActionId.BlastingSnap : ActionId.PlungingSnap }, at: new Placement(Flat3(boss), MathF.Atan2(dir.X, dir.Y)));
                    hits.AddRange(Alive().Where(m => m != target && InCone(Flat(m), boss, dir))
                        .Select(m => (m, "a Snap board fires a cone at each of the four closest: fan out so no cone hits anyone else")));
                    if (red)
                    {
                            fires.Add((boss, dir, 0f, at + FireDelay));
                        fx.DropFloor(FireFloor.Cone, boss, MathF.Atan2(dir.X, dir.Y));
                    }
                }
                break;
            }
        }
        foreach (var (m, why) in hits)
            if (m.IsAlive())
                m.Die(red ? ActionId.BlastingSnap : ActionId.PlungingSnap, why);
    }
}
