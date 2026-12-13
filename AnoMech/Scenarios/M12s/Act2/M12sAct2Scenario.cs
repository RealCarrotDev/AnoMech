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

namespace AnoMech.Scenarios.M12s.Act2;

// Grotesquerie: Act 2. One role gets Bonds of Flesh Alpha and the other Beta, each with an In Line
// number. Four ground markers become towers in the order they appeared. Cruel Coil drags everyone
// to the middle and Lindwurm coils round it (9.5-13.5 out) with one 45° exit. Every 5 s Skinsplitter
// hits the coil band outside the exit and the exit turns 90°. From the second Skinsplitter, each In
// Line pair is chained in turn and must stretch past 14 within a few seconds. Breaking puts a 4y burst
// on both and a vulnerability for 10 s; the Beta leaves a tower that lands 4 s later. Each tower takes
// exactly one player, who can never soak again. Constrictor then kills everyone still within 13 of
// the middle. Timings and tower spots from FFLogs vD268VxTrPX9dFKf fight 5.
// UNVERIFIED: the break deadline, how long the burst vulnerability lasts, that touching the coil kills
// (it knocks back in game), and the mirrored tower layout.
public sealed class M12sAct2Scenario : IScenario<M12sAct2Rolls>
{
    public string Name => "Grotesquerie: Act 2 and Cruel Coil";
    public IPhase Phase => M12sZone.LindwurmAct1;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sAct2Ai()];

    public static readonly PartyRole[] Supports = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer];
    public static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
    public static readonly Vector2[] Gaps = [new(0f, -1f), new(-1f, 0f), new(0f, 1f), new(1f, 0f)];
    public static readonly Vector2[] GroundTowers = [new(4f, 4f), new(-4f, -4f), new(-15f, 10f), new(15f, -10f)];

    public const float ActCastAt = 1.0f;
    public static readonly float[] Spotlights = [13.17f, 15.17f, 17.18f, 19.18f];
    public const float CoilCastAt = 16.15f;
    public const float BindAt = 20.24f;
    public static readonly float[] Skinsplitters = [25.13f, 30.11f, 35.08f, 40.06f, 45.03f, 50.01f, 54.99f];
    public static readonly float[] GroundTowerTimes = [36.91f, 41.93f, 46.95f, 51.93f];
    public const float ConstrictorAt = 61.0f;
    public const float BreakDeadline = 4.5f;
    public const float ChainTowerAfter = 4.08f;
    public const float LysisVulnerability = 10f;

    public const float SpotlightRadius = 5f;
    public const float CoilInner = 9.5f, CoilOuter = 13.5f;
    public const float SplitterInner = 9f, SplitterOuter = 14f;
    public static readonly float GapHalfAngle = MathF.PI / 8f;
    public const float ChainLength = 14f;
    public const float LysisRadius = 4f;
    public const float TowerRadius = 3f;
    public const float ConstrictorRadius = 13f;
    private const float Tick = 0.1f;

    public static float TetherAt(int k) => Skinsplitters[k + 1];

    public static Vector2 GapAt(Rolls<M12sAct2Rolls> rolls, int splitter) => Gaps[(rolls.FirstGap + Math.Max(0, splitter)) % 4];

    public static Vector2 GroundTower(Rolls<M12sAct2Rolls> rolls, int k) =>
        rolls.Mirrored ? new Vector2(-GroundTowers[k].X, GroundTowers[k].Y) : GroundTowers[k];

    public static PartyRole[] AlphaGroup(Rolls<M12sAct2Rolls> rolls) => rolls.AlphaSupports ? Supports : Dps;
    public static PartyRole[] BetaGroup(Rolls<M12sAct2Rolls> rolls) => rolls.AlphaSupports ? Dps : Supports;

    public static PartyRole Alpha(Rolls<M12sAct2Rolls> rolls, int order) => AlphaGroup(rolls)[rolls.AlphaOrder.ToList().IndexOf(order)];
    public static PartyRole Beta(Rolls<M12sAct2Rolls> rolls, int order) => BetaGroup(rolls)[rolls.BetaOrder.ToList().IndexOf(order)];

    private SimWorld world = null!;
    private Rolls<M12sAct2Rolls> rolls = null!;
    private SimEnemy? lindwurm;
    private readonly Dictionary<SimCharacter, float> lysisUntil = [];
    private readonly HashSet<SimCharacter> soaked = [];

    public void Run(SimWorld worldParam, Rolls<M12sAct2Rolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sAct2Rolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Lindwurm, NameId: BNpcNameId.Lindwurm, Level: Level, Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f))));
        world.Events.Add(ActCastAt, () => lindwurm?.Cast(ActionId.GrotesquerieActTwo, animationLock: 1.1f));
        world.Events.Add(ActCastAt + 3f, () =>
        {
            for (var order = 1; order <= 4; order++)
            {
                Mark(Alpha(rolls, order), StatusId.BondsAlpha, order);
                Mark(Beta(rolls, order), StatusId.BondsBeta, order);
            }
        });
        for (var i = 0; i < Spotlights.Length; i++)
        {
            var at = GroundTower(rolls, i);
            world.Events.Add(Spotlights[i], () =>
            {
                lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.Act2Spotlight), at: Place(at, 0f));
                foreach (var member in Alive().Where(m => Vector2.Distance(Flat(m), at) <= SpotlightRadius))
                    member.Die(ActionId.Act2Spotlight, "the four ground markers drop under where they appear: keep clear of them");
            });
        }
        world.Events.Add(CoilCastAt, () => lindwurm?.Cast(ActionId.CruelCoil, animationLock: 1.1f));
        world.Events.Add(BindAt, () => lindwurm?.TeleportTo(Place(Vector2.Zero, Rotation(GapAt(rolls, 0)))));

        for (var j = 0; j < Skinsplitters.Length; j++)
        {
            var splitter = j;
            world.Events.Add(Skinsplitters[j], () =>
            {
                var gap = GapAt(rolls, splitter);
                lindwurm?.TeleportTo(Place(Vector2.Zero, Rotation(gap)));
                lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.Skinsplitter), at: Place(Vector2.Zero, Rotation(-gap)));
                foreach (var member in Alive())
                {
                    var r = Flat(member).Length();
                    if (r >= SplitterInner && r <= SplitterOuter && !InGap(Flat(member), gap))
                        member.Die(ActionId.Skinsplitter, "Skinsplitter hits the whole coil except its exit: stay well inside it, or well outside it");
                }
            });
        }

        var broken = new bool[4];
        var chainTowers = new List<(Vector2 At, float Lands, int Index)>();
        var resolvedChains = new HashSet<int>();
        for (var t = Skinsplitters[0] + Tick; t <= ConstrictorAt; t += Tick)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                var splitter = Array.FindLastIndex(Skinsplitters, s => s <= now);
                var gap = GapAt(rolls, splitter);
                foreach (var member in Alive())
                {
                    var p = Flat(member);
                    var r = p.Length();
                    if (r >= CoilInner && r <= CoilOuter && !InGap(p, gap))
                        member.Die(ActionId.Skinsplitter, "the coil is solid except at its exit: only cross it through the gap");
                }

                for (var k = 0; k < 4; k++)
                {
                    if (broken[k] || now < TetherAt(k)) continue;
                    var alpha = world.Party.Get(Alpha(rolls, k + 1));
                    var beta = world.Party.Get(Beta(rolls, k + 1));
                    if (alpha is null || beta is null || !alpha.IsAlive() || !beta.IsAlive()) { broken[k] = true; continue; }
                    if (Vector2.Distance(Flat(alpha), Flat(beta)) > ChainLength)
                    {
                        broken[k] = true;
                        foreach (var end in new[] { alpha, beta })
                        {
                            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.LysisBreak), at: Place(Flat(end), 0f));
                            foreach (var other in Alive().Where(m => m != alpha && m != beta && Vector2.Distance(Flat(m), Flat(end)) <= LysisRadius))
                                other.Die(ActionId.LysisBreak, "a chain breaking bursts 4 around both ends: keep away from the pair breaking theirs");
                            lysisUntil[end] = now + LysisVulnerability;
                        }
                        chainTowers.Add((Flat(beta), now + ChainTowerAfter, k));
                    }
                    else if (now > TetherAt(k) + BreakDeadline)
                    {
                        broken[k] = true;
                        foreach (var end in new[] { alpha, beta })
                            end.Die(ActionId.LysisBreak, "each chain must be stretched past 14 as soon as it appears: Alpha out through the exit, Beta to the far side");
                    }
                }

                foreach (var (at, lands, index) in chainTowers.Where(c => c.Lands <= now && !resolvedChains.Contains(c.Index)).ToList())
                {
                    resolvedChains.Add(index);
                    Tower(at, ActionId.RoilingMassChain, now);
                }
            });
        }
        for (var k = 0; k < GroundTowerTimes.Length; k++)
        {
            var tower = k;
            world.Events.Add(GroundTowerTimes[k], () => Tower(GroundTower(rolls, tower), ActionId.RoilingMassBlob, GroundTowerTimes[tower]));
        }

        world.Events.Add(ConstrictorAt, () =>
        {
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.Constrictor), at: Place(Vector2.Zero, 0f));
            foreach (var member in Alive().Where(m => Flat(m).Length() <= ConstrictorRadius))
                member.Die(ActionId.Constrictor, "Constrictor crushes everything inside the coil: be out through the exit before it closes");
        });
    }

    private void Tower(Vector2 at, uint actionId, float now)
    {
        lindwurm?.CastFromHelper(M12sActions.Visual(actionId), at: Place(at, 0f));
        var inside = Alive().Where(m => Vector2.Distance(Flat(m), at) <= TowerRadius).ToList();
        if (inside.Count == 0)
        {
            foreach (var member in Alive())
                member.Die(actionId, "every Roiling Mass tower needs one soaker: In Line 3 and 4 take the first two, 1 and 2 the last two");
            return;
        }
        if (inside.Count > 1)
        {
            foreach (var member in inside)
                member.Die(actionId, "a Roiling Mass tower takes exactly one player");
            return;
        }
        var soaker = inside[0];
        if (soaked.Contains(soaker))
            soaker.Die(actionId, "a tower leaves a vulnerability for the rest of the mechanic: soak only one");
        else if (lysisUntil.TryGetValue(soaker, out var until) && until > now)
            soaker.Die(actionId, "breaking a chain leaves a vulnerability: soak the tower two places ahead of your own number, not one right after your break");
        soaked.Add(soaker);
    }

    private void Mark(PartyRole role, ushort bonds, int order)
    {
        if (world.Party.Get(role) is not { } member) return;
        member.AddStatus(bonds, 60f);
        member.AddStatus(StatusId.InLine[order - 1], 60f);
    }

    public static bool InGap(Vector2 p, Vector2 gap)
    {
        var len = p.Length();
        return len > 0.01f && Vector2.Dot(p / len, gap) >= MathF.Cos(GapHalfAngle);
    }

    private static float Rotation(Vector2 dir) => MathF.Atan2(dir.X, dir.Y);

    private static Placement Place(Vector2 at, float rotation) => new(new Vector3(at.X, 0f, at.Y), rotation);

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
