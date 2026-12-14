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
using AnoMech.Scenarios.M10s.InsaneAir;
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s.InsaneAir2;

public enum Slot { Tank, Healer, Melee, Ranged }

// Insane Air 2: from the middle Red Hot gives Xtreme Firesnaking and Deep Blue Xtreme Watersnaking to
// their four closest (or furthest). Then both dash over four surfboards as in Insane Air 1, both on the
// same board each round: Snap cones on each boss's four closest, Re-Entry one cone four share, Vertical a
// buster on the closest. A debuff is cleansed only by a hit from the other boss, setting off a Bailout;
// two of the same debuff cleansed together wipe the party, and one never cleansed kills its holder.
// Red Hot's hits leave fire. Paths and timings from a logged pull.
// UNVERIFIED: the other board sequences, that the debuff kills at the end, and Deep Blue's hits setting
// off fire (not modelled).
public sealed class M10sInsaneAir2Scenario : IScenario<M10sInsaneAir2Rolls>
{
    public string Name => "Insane Air 2: Xtreme Snaking";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sInsaneAir2Ai()];

    public static readonly Dictionary<PartyRole, (bool Second, Slot Slot)> Party = new()
    {
        [PartyRole.MainTank] = (false, Slot.Tank), [PartyRole.RegenHealer] = (false, Slot.Healer), [PartyRole.MeleeDpsA] = (false, Slot.Melee), [PartyRole.PhysRangedDps] = (false, Slot.Ranged),
        [PartyRole.OffTank] = (true, Slot.Tank), [PartyRole.ShieldHealer] = (true, Slot.Healer), [PartyRole.MeleeDpsB] = (true, Slot.Melee), [PartyRole.CasterDps] = (true, Slot.Ranged),
    };

    public static readonly Vector2 RedMiddle = new(5f, 0f), BlueMiddle = new(-5f, 0f);
    public static readonly Vector2 RedStart = new(13f, 13f), BlueStart = new(-13f, -13f);
    public static readonly Vector2[] RedPath = [new(0f, 13f), new(-13f, 13f), new(-13f, 0f), new(-13f, -13f)];
    public static readonly Vector2[] BluePath = [new(0f, -13f), new(13f, -13f), new(13f, 0f), new(0f, 0f)];
    public static readonly float[] RedOutward = [90f, 135f, 180f, 225f];
    public static readonly float[] BlueOutward = [270f, 315f, 0f, 45f];

    public const float SnakingCastAt = 1.0f;
    public const float DebuffsAt = 6.0f;
    public const float CornersAt = 11.24f;
    public const float InsaneAirCastAt = 13.96f;
    public static readonly float[] Resolves = [23.85f, 34.18f, 44.53f, 54.86f];
    public const float DashLead = 1.16f;
    public const float FirstBoardLead = 9.6f;
    public const float BoardLead = 11.6f;
    public const float BailoutAfter = 1.51f;
    public const float ExpiryAt = 57.5f;
    public const float FireDelay = 1.2f;
    public const float ConeHalfAngle = MathF.PI / 8f;
    public const float BusterRadius = 6f;

    public static Board BoardAt(Rolls<M10sInsaneAir2Rolls> rolls, int round) =>
        round == rolls.BusterRound ? Board.Buster : rolls.Others[round < rolls.BusterRound ? round : round - 1];

    // The round each slot crosses to the other boss to be cleansed: tanks on the Vertical, then healers, melee, ranged.
    public static int CleanseRound(Rolls<M10sInsaneAir2Rolls> rolls, Slot slot)
    {
        if (slot == Slot.Tank) return rolls.BusterRound;
        var rest = Enumerable.Range(0, Resolves.Length).Where(r => r != rolls.BusterRound).ToList();
        return rest[slot switch { Slot.Healer => 0, Slot.Melee => 1, _ => 2 }];
    }

    public static Vector2 Place(Rolls<M10sInsaneAir2Rolls> rolls, Vector2 logged) => M10sInsaneAirScenario.Place(logged, rolls.QuarterTurns, rolls.Mirrored);

    private SimWorld world = null!;
    private Rolls<M10sInsaneAir2Rolls> rolls = null!;
    private SimEnemy? redHot, deepBlue;
    private M10sFx fx = null!;
    private readonly List<(Vector2 Origin, Vector2 Dir, float Radius, float From)> fires = [];

    public void Run(SimWorld worldParam, Rolls<M10sInsaneAir2Rolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        fx = new M10sFx(world);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sInsaneAir2Rolls>>)AiStrats[idx]).Run(rolls, world);

        Vector2 P(Vector2 v) => Place(rolls, v);
        world.Events.Add(0.00f, () =>
        {
            redHot = Spawn(BNpcBaseId.RedHot, BNpcNameId.RedHot, RedMiddle);
            deepBlue = Spawn(BNpcBaseId.DeepBlue, BNpcNameId.DeepBlue, BlueMiddle);
        });
        world.Events.Add(SnakingCastAt, () =>
        {
            redHot?.Cast(ActionId.XtremeFiresnakingCast, animationLock: 1.1f);
            deepBlue?.Cast(ActionId.XtremeWatersnakingCast, animationLock: 1.1f);
        });
        world.Events.Add(DebuffsAt, () =>
        {
            Mark(RedMiddle, StatusId.XtremeFiresnaking);
            Mark(BlueMiddle, StatusId.XtremeWatersnaking);
        });
        world.Events.Add(CornersAt, () =>
        {
            M10sFx.Jump(world, redHot, new Placement(Flat3(P(RedStart)), 0f));
            M10sFx.Jump(world, deepBlue, new Placement(Flat3(P(BlueStart)), 0f));
        });
        world.Events.Add(InsaneAirCastAt, () =>
        {
            redHot?.Cast(ActionId.InsaneAir2RedFirst, animationLock: 1.1f);
            deepBlue?.Cast(ActionId.InsaneAir2BlueFirst, animationLock: 1.1f);
        });

        for (var k = 0; k < Resolves.Length; k++)
        {
            var step = k;
            if (k > 0)
                world.Events.Add(Resolves[k - 1] + 0.44f, () =>
                {
                    redHot?.Cast(ActionId.InsaneAir2RedRest, animationLock: 1.1f);
                    deepBlue?.Cast(ActionId.InsaneAir2BlueRest, animationLock: 1.1f);
                });
            world.Events.Add(Resolves[k] - (k == 0 ? FirstBoardLead : BoardLead), () =>
            {
                fx.ShowBoard(P(RedPath[step]), red: true, BoardAt(rolls, step));
                fx.ShowBoard(P(BluePath[step]), red: false, BoardAt(rolls, step));
            });
            world.Events.Add(Resolves[k] - DashLead, () =>
            {
                redHot?.TeleportTo(new Placement(Flat3(P(RedPath[step])), 0f));
                deepBlue?.TeleportTo(new Placement(Flat3(P(BluePath[step])), 0f));
            });
            var cleansed = new List<(SimCharacter Member, bool ByRed)>();
            world.Events.Add(Resolves[k], () =>
            {
                var board = BoardAt(rolls, step);
                cleansed.AddRange(Resolve(P(RedPath[step]), board, red: true, Resolves[step]).Select(m => (m, true)));
                cleansed.AddRange(Resolve(P(BluePath[step]), board, red: false, Resolves[step]).Select(m => (m, false)));
                fx.ClearBoard(P(RedPath[step]));
                fx.ClearBoard(P(BluePath[step]));
                if (cleansed.Count(c => c.ByRed) > 1 || cleansed.Count(c => !c.ByRed) > 1)
                    foreach (var member in Alive())
                        member.Die(ActionId.BailoutRed, "two players with the same Xtreme debuff were cleansed together and their Bailouts stacked up: only one of each per board, healers then melee then ranged, tanks on the Vertical");
            });
            world.Events.Add(Resolves[k] + BailoutAfter, () =>
            {
                foreach (var (member, byRed) in cleansed.Where(c => c.Member.IsAlive()))
                    (byRed ? redHot : deepBlue)?.CastFromHelper(M10sActions.Bailout with { ActionId = byRed ? ActionId.BailoutRed : ActionId.BailoutBlue }, member, at: member.Placement());
            });
        }
        for (var t = Resolves[0] + FireDelay; t < ExpiryAt; t += 0.25f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive().Where(m => fires.Any(f => f.From <= now && InFire(Flat(m), f))))
                    member.Die(ActionId.BlastingSnap, "Red Hot's Insane Air hits leave fire behind: step out of it straight away");
            });
        }
        world.Events.Add(ExpiryAt, () =>
        {
            foreach (var member in Alive().Where(m => m.HasStatus(StatusId.XtremeFiresnaking) || m.HasStatus(StatusId.XtremeWatersnaking)))
                member.Die(ActionId.BailoutRed, "an Xtreme Snaking debuff that is never cleansed kills: take a hit from the other boss on your turn");
        });
    }

    private void Mark(Vector2 boss, ushort status)
    {
        var order = Alive().OrderBy(m => Vector2.Distance(Flat(m), boss)).ToList();
        foreach (var member in rolls.Closest ? order.Take(4) : order.AsEnumerable().Reverse().Take(4))
            member.AddStatus(status, 60f);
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

    private List<SimCharacter> Resolve(Vector2 boss, Board board, bool red, float at)
    {
        var source = red ? redHot : deepBlue;
        var closest = Alive().OrderBy(m => Vector2.Distance(Flat(m), boss)).ToList();
        var hit = new List<SimCharacter>();
        if (closest.Count == 0) return hit;
        var deaths = new List<(SimCharacter, string)>();
        switch (board)
        {
            case Board.Buster:
            {
                source?.Cast(red ? ActionId.VerticalBlastBoss : ActionId.VerticalPlungeBoss, animationLock: 0.6f);
                var target = closest[0];
                hit.Add(target);
                source?.CastFromHelper(M10sActions.InsaneAirCircle with { ActionId = red ? ActionId.VerticalBlast : ActionId.VerticalPlunge }, target, at: target.Placement());
                if (!IsTank(target))
                    deaths.Add((target, "a Vertical board is a buster on whoever is closest: the tank stands right by the boss"));
                deaths.AddRange(Alive().Where(m => m != target && Vector2.Distance(Flat(m), Flat(target)) <= BusterRadius)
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
                hit.AddRange(inside);
                if (inside.Count < 4)
                    deaths.AddRange(inside.Select(m => (m, "a Re-Entry board is one cone on the closest player that four must share")));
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
                    hit.Add(target);
                    var dir = Vector2.Normalize(Flat(target) - boss);
                    source?.CastFromHelper(M10sActions.InsaneAirCone with { ActionId = red ? ActionId.BlastingSnap : ActionId.PlungingSnap }, at: new Placement(Flat3(boss), MathF.Atan2(dir.X, dir.Y)));
                    deaths.AddRange(Alive().Where(m => m != target && InCone(Flat(m), boss, dir))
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
        foreach (var (m, why) in deaths)
            if (m.IsAlive())
                m.Die(red ? ActionId.BlastingSnap : ActionId.PlungingSnap, why);

        var other = red ? StatusId.XtremeWatersnaking : StatusId.XtremeFiresnaking;
        var cleansed = hit.Where(m => m.IsAlive() && m.HasStatus(other)).Distinct().ToList();
        foreach (var member in cleansed)
            member.RemoveStatus(other);
        return cleansed;
    }
}
