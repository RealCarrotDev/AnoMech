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
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.LightningCage;

public enum CondenserKind { LongOnce, LongTwice, ShortTwice, ShortThrice }

// M4S's second Electrope Edge: Electrical Condenser on everyone, short or long. Witchgleam fires at
// players in four volleys, each hit (and later a hit from Four or Eight Star) adding to the count. When
// a condenser runs out it bursts three squares wide at two and five at three, as the Lightning Cage
// fills twelve squares of a five by five grid. Between the cages Sidewise Spark cleaves half the arena
// while Four Star pairs up or Eight Star spreads the long debuffs.
public sealed class M4sLightningCageScenario : IScenario<M4sLightningCageRolls>
{
    public string Name => "Lightning Cage";
    public IPhase Phase => M4sZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sLightningCageAi()];

    public const float EdgeAt = 2.00f;
    public const float CondenserAt = 6.10f;
    public const float GleamAt = 8.15f;
    public static readonly float[] Volleys = [12.28f, 13.89f, 15.44f, 17.00f];
    public const float CageAt = 17.44f;
    public const float FirstCageLands = 28.43f;
    public const float ShortBursts = 28.16f;
    public const float CleaveLands = 37.59f;
    public const float StarsLand = 37.63f;
    public const float SecondCageLands = 48.75f;
    public const float LongBursts = 48.18f;
    public const float Cell = 8f;

    private const float CastShortfall = 0.3f;

    public static readonly (int[] Cells, int Safe, int TwoA, int TwoB, int ThreeA, int ThreeB)[] Patterns =
    [
        ([0, 1, 3, 4, 10, 18, 24, 26, 28, 33, 34, 35], 2, 8, 12, 32, 36),
        ([1, 4, 8, 12, 16, 17, 18, 19, 24, 28, 33, 36], 20, 3, 35, 0, 32),
        ([1, 2, 3, 8, 10, 12, 18, 26, 32, 33, 35, 36], 34, 24, 28, 0, 4),
        ([0, 3, 8, 12, 17, 18, 19, 20, 24, 28, 32, 35], 16, 1, 33, 4, 36),
    ];

    private SimWorld world = null!;
    private Rolls<M4sLightningCageRolls> rolls = null!;
    private SimEnemy? witch;
    private readonly Dictionary<SimCharacter, int> hits = [];

    public void Run(SimWorld worldParam, Rolls<M4sLightningCageRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sLightningCageRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => witch = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.WickedThunder,
            NameId: BNpcNameId.WickedThunder,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(EdgeAt, () => witch?.Cast(ActionId.ElectropeEdge, animationLock: 1.1f));
        world.Events.Add(CondenserAt, Condense);
        world.Events.Add(GleamAt, () => witch?.Cast(ActionId.CageWitchgleamCast, animationLock: 1.1f));
        var volleys = VolleyTargets();
        for (var v = 0; v < Volleys.Length; v++)
        {
            var targets = volleys[v];
            world.Events.Add(Volleys[v], () => Gleam(targets));
        }
        world.Events.Add(CageAt, () => witch?.Cast(ActionId.LightningCage, animationLock: 1.1f));
        world.Events.Add(FirstCageLands - 7f + CastShortfall, () => Cage(rolls.FirstCage));
        world.Events.Add(ShortBursts, () => Burst(shortDebuff: true));
        world.Events.Add(CleaveLands - 7f + CastShortfall, () =>
        {
            witch?.SetRotation(new Placement(Vector3.Zero, 0f).Face(Cleaved(rolls)).Rotation);
            witch?.Cast(M4sActions.SidewiseSparkRight);
        });
        world.Events.Add(StarsLand, Stars);
        world.Events.Add(SecondCageLands - 7f + CastShortfall, () => Cage(rolls.SecondCage));
        world.Events.Add(LongBursts, () => Burst(shortDebuff: false));
    }

    public void OnActionResolved(ActionResolved resolved)
    {
        if (resolved.Action != M4sActions.CageWitchgleam && resolved.Action != M4sActions.FourStar && resolved.Action != M4sActions.EightStar) return;
        foreach (var hit in resolved.Hits)
            hits[hit] = hits.GetValueOrDefault(hit) + 1;
    }

    public static CondenserKind Kind(Rolls<M4sLightningCageRolls> rolls, PartyRole role)
    {
        var supports = RoleGroup.Supports.Contains(role);
        var group = (supports ? RoleGroup.Supports : RoleGroup.Dps).Roles.ToList();
        var order = supports ? rolls.SupportOrder : rolls.DpsOrder;
        return (CondenserKind)order.ToList().IndexOf(group.IndexOf(role));
    }

    public static bool IsShort(CondenserKind kind) => kind is CondenserKind.ShortTwice or CondenserKind.ShortThrice;

    public static int Gleams(CondenserKind kind) => kind switch
    {
        CondenserKind.LongOnce => 1,
        CondenserKind.ShortThrice => 3,
        _ => 2,
    };

    public static Vector3 CellCentre(int index) => new(-2f * Cell + Cell * (index & 7), 0f, -2f * Cell + Cell * (index >> 3));

    public static Vector3 Cleaved(Rolls<M4sLightningCageRolls> rolls)
    {
        var b = rolls.CleavedBearing;
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b));
    }

    private List<PartyRole>[] VolleyTargets()
    {
        var volleys = Enumerable.Range(0, Volleys.Length).Select(_ => new List<PartyRole>()).ToArray();
        foreach (var role in Enum.GetValues<PartyRole>().OrderByDescending(r => Gleams(Kind(rolls, r))))
            foreach (var v in Enumerable.Range(0, Volleys.Length).OrderBy(v => volleys[v].Count).Take(Gleams(Kind(rolls, role))).ToList())
                volleys[v].Add(role);
        return volleys;
    }

    private void Condense()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (world.Party.Get(role) is { } member)
                member.AddStatus(StatusId.ElectricalCondenser, (IsShort(Kind(rolls, role)) ? ShortBursts : LongBursts) - CondenserAt);
    }

    private void Gleam(List<PartyRole> targets)
    {
        foreach (var role in targets)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                witch?.CastFromHelper(M4sActions.CageWitchgleam, at: new Placement(Vector3.Zero, 0f).Face(target.Position));
    }

    private void Cage(int pattern)
    {
        foreach (var cell in Patterns[pattern].Cells)
            witch?.CastFromHelper(M4sActions.LightningCageCell, at: new Placement(CellCentre(cell) - new Vector3(0f, 0f, Cell / 2f), 0f));
    }

    private void Burst(bool shortDebuff)
    {
        foreach (var role in Enum.GetValues<PartyRole>().Where(r => IsShort(Kind(rolls, r)) == shortDebuff))
            if (world.Party.Get(role) is { } target && target.IsAlive())
            {
                var three = hits.GetValueOrDefault(target) >= 3;
                var half = three ? 20f : 12f;
                witch?.CastFromHelper(three ? M4sActions.SparkIII : M4sActions.SparkII, target,
                    at: new Placement(target.Position - new Vector3(0f, 0f, half), 0f));
            }
    }

    private void Stars()
    {
        foreach (var role in Enum.GetValues<PartyRole>().Where(r => !IsShort(Kind(rolls, r))))
            if (world.Party.Get(role) is { } target && target.IsAlive())
                witch?.CastFromHelper(rolls.EightStar ? M4sActions.EightStar : M4sActions.FourStar, target, at: target.Placement());
    }
}
