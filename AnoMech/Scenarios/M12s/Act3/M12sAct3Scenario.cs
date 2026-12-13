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
using static AnoMech.Scenarios.M12s.M12sConstants;

namespace AnoMech.Scenarios.M12s.Act3;

// Grotesquerie: Act 3. Everyone gets a cell fixed to north, east, south or west (each once per role).
// Snakes rise in the floor and Bring Down the House drops all of it except four 10x10 platforms, at
// the cardinals or the intercardinals. When the cells go off everyone bursts (9y, so spread) and
// throws a 3y tower 20 (north/south) or 30 (east/west) in the cell's direction, which needs exactly
// one other player. Then the floor comes back as a plus (after cardinal platforms) or an X, two heads
// at the east and west walls each fire a 10-wide line at the nearest player (a tank), and 2.5 s later
// Venomous Scourge hits the three furthest players on each side for 5y, deadly on anyone the line hit.
// Timings and tower spots from FFLogs vD268VxTrPX9dFKf fight 5 and the VBM module.
// UNVERIFIED: where the heads are (the log only has helper positions), when the floor comes back, and
// that two lines on one tank kill.
public sealed class M12sAct3Scenario : IScenario<M12sAct3Rolls>
{
    public string Name => "Grotesquerie: Act 3 and Split Scourge";
    public IPhase Phase => M12sZone.LindwurmAct1;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sAct3Ai()];

    public static readonly PartyRole[] Supports = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer];
    public static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
    public static readonly Vector2[] Directions = [new(0f, -1f), new(1f, 0f), new(0f, 1f), new(-1f, 0f)];
    public static readonly Vector2[] CardinalPlatforms = [new(0f, -10f), new(15f, 0f), new(0f, 10f), new(-15f, 0f)];
    public static readonly Vector2[] IntercardinalPlatforms = [new(15f, -10f), new(15f, 10f), new(-15f, 10f), new(-15f, -10f)];
    public static readonly Vector2[] Heads = [new(-20f, 0f), new(20f, 0f)];

    public const float ActCastAt = 0f;
    public const float CellsAt = 3.0f;
    public const float EntranceAt = 6.19f;
    public const float HouseAt = 13.33f;
    public const float TowersSnapshot = 15.69f;
    public const float LysisAt = 15.78f;
    public const float TowersLand = 16.0f;
    public const float FloorReturns = 18.5f;
    public const float SplitAt = 25.85f;
    public const float VenomAt = 28.35f;
    public const float EndAt = 29.5f;

    public const float PlatformHalf = 5f;
    public const float LysisRadius = 9f;
    public const float TowerRadius = 3f;
    public const float LineLength = 60f, LineHalfWidth = 5f;
    public const float VenomRadius = 5f;
    private const float Tick = 0.1f;

    public static int Cell(Rolls<M12sAct3Rolls> rolls, PartyRole role)
    {
        var s = Array.IndexOf(Supports, role);
        return s >= 0 ? rolls.SupportCells[s] : rolls.DpsCells[Array.IndexOf(Dps, role)];
    }

    public static float Throw(int cell) => cell % 2 == 0 ? 20f : 30f;

    public static Vector2[] Platforms(bool cardinal) => cardinal ? CardinalPlatforms : IntercardinalPlatforms;

    public static bool OnPlatform(Vector2 p, Vector2 platform) =>
        MathF.Abs(p.X - platform.X) <= PlatformHalf && MathF.Abs(p.Y - platform.Y) <= PlatformHalf;

    public static bool OnPlatforms(Vector2 p, bool cardinal) => Platforms(cardinal).Any(c => OnPlatform(p, c));

    public static bool OnReturnedFloor(Vector2 p, bool cardinal) => !OnPlatforms(p, !cardinal);

    private SimWorld world = null!;
    private Rolls<M12sAct3Rolls> rolls = null!;
    private SimEnemy? lindwurm;
    private readonly List<Vector2> towers = [];
    private readonly HashSet<SimCharacter> lined = [];

    public void Run(SimWorld worldParam, Rolls<M12sAct3Rolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sAct3Rolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Lindwurm, NameId: BNpcNameId.Lindwurm, Level: Level, Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f))));
        world.Events.Add(ActCastAt, () => lindwurm?.Cast(ActionId.GrotesquerieActThree, animationLock: 1.1f));
        world.Events.Add(CellsAt, () =>
        {
            foreach (var role in Enum.GetValues<PartyRole>())
                world.Party.Get(role)?.AddStatus(StatusId.MitoticPhase, LysisAt - CellsAt);
        });
        world.Events.Add(EntranceAt, () =>
        {
            lindwurm?.Cast(ActionId.FeralFission, animationLock: 1.1f);
            foreach (var at in Platforms(!rolls.Cardinal))
                lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.GrandEntrance), at: Place(at, 0f));
        });
        world.Events.Add(HouseAt, () =>
        {
            lindwurm?.Cast(ActionId.BringDownTheHouse, animationLock: 1.1f);
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.BringDownTheHouseLarge), at: Place(Vector2.Zero, 0f));
        });

        world.Events.Add(TowersSnapshot, () =>
        {
            foreach (var member in Alive())
                if (member is ISimPartyMember slot)
                {
                    var cell = Cell(rolls, slot.Role);
                    towers.Add(Flat(member) + Directions[cell] * Throw(cell));
                }
        });
        world.Events.Add(LysisAt, () =>
        {
            foreach (var member in Alive())
                lindwurm?.CastFromHelper(M12sActions.MitoticLysis, member);
        });
        world.Events.Add(TowersLand, () =>
        {
            foreach (var at in towers)
            {
                lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.MetamitosisTower), at: Place(at, 0f));
                var inside = Alive().Where(m => Vector2.Distance(Flat(m), at) <= TowerRadius).ToList();
                if (inside.Count == 0)
                    foreach (var member in Alive())
                        member.Die(ActionId.MetamitosisTower, "every Metamitosis tower needs a soaker: stand where another player's cell throws its tower");
                else if (inside.Count > 1)
                    foreach (var member in inside)
                        member.Die(ActionId.MetamitosisTower, "a Metamitosis tower takes exactly one player");
            }
        });

        for (var t = HouseAt; t <= EndAt; t += Tick)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive())
                {
                    var p = Flat(member);
                    if (now < FloorReturns && !OnPlatforms(p, rolls.Cardinal))
                        member.Die(ActionId.BringDownTheHouseLarge, "Bring Down the House drops the floor except four platforms: those the snakes did not rise on");
                    else if (now >= FloorReturns && !OnReturnedFloor(p, rolls.Cardinal))
                        member.Die(ActionId.BringDownTheHouseLarge, "the floor comes back as a plus after cardinal platforms and an X after intercardinal ones: the other platforms stay gone");
                }
            });
        }

        world.Events.Add(SplitAt, SplitScourge);
        world.Events.Add(VenomAt, VenomousScourge);
    }

    private void SplitScourge()
    {
        var living = Alive();
        var hits = new Dictionary<SimCharacter, int>();
        foreach (var head in Heads)
        {
            var target = living.OrderBy(m => Vector2.Distance(Flat(m), head)).FirstOrDefault();
            if (target is null) continue;
            var dir = Vector2.Normalize(Flat(target) - head);
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.SplitScourge), at: Place(head, MathF.Atan2(dir.X, dir.Y)));
            foreach (var member in living)
            {
                var off = Flat(member) - head;
                var along = Vector2.Dot(off, dir);
                var across = MathF.Abs(off.X * dir.Y - off.Y * dir.X);
                if (along >= 0f && along <= LineLength && across <= LineHalfWidth)
                    hits[member] = hits.GetValueOrDefault(member) + 1;
            }
        }
        foreach (var (member, count) in hits)
        {
            lined.Add(member);
            if (member is not ISimPartyMember { Role: PartyRole.MainTank or PartyRole.OffTank })
                member.Die(ActionId.SplitScourge, "Split Scourge: each head fires a wide line at the nearest player: tanks take it, everyone else stays out of both lines");
            else if (count > 1)
                member.Die(ActionId.SplitScourge, "Split Scourge: one head per tank, keep out of the other head's line");
        }
    }

    private void VenomousScourge()
    {
        var living = Alive();
        var west = living.Where(m => m.Position.X < 0f).OrderBy(m => m.Position.X).Take(3);
        var east = living.Where(m => m.Position.X > 0f).OrderByDescending(m => m.Position.X).Take(3);
        var targets = west.Concat(east).ToList();
        var killed = new HashSet<SimCharacter>();
        foreach (var target in targets)
        {
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.VenomousScourge), at: Place(Flat(target), 0f));
            foreach (var member in living.Where(m => Vector2.Distance(Flat(m), Flat(target)) <= VenomRadius))
                if (member != target || lined.Contains(member))
                    killed.Add(member);
        }
        foreach (var member in killed)
            member.Die(ActionId.VenomousScourge, "Venomous Scourge hits the three furthest out on each side: those players spread, and whoever took a line comes to the middle");
    }

    private static Placement Place(Vector2 at, float rotation) => new(new Vector3(at.X, 0f, at.Y), rotation);

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
