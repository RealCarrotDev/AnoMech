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

namespace AnoMech.Scenarios.M4s.ElectropeEdge;

// M4S Electrope Edge: an electromine in each corner square. Witchgleam fires from Wicked Thunder at
// two of them once and at the other two twice; a once-hit mine bursts over its own square and a
// twice-hit one over its whole quarter. Sidewise Spark cleaves half the arena as they burst, leaving
// one quarter, less its mine's square, for Four Star pairs or Eight Star spreads.
public sealed class M4sElectropeEdgeScenario : IScenario<M4sElectropeEdgeRolls>
{
    public string Name => "Electrope Edge";
    public IPhase Phase => M4sZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sElectropeEdgeAi()];

    public const float EdgeAt = 2.00f;
    public const float MinesAppear = 4.99f;
    public const float GleamAt = 9.18f;
    public static readonly float[] Volleys = [13.33f, 14.94f, 16.50f];
    public const float SymphonyAt = 16.94f;
    public const float SparksLand = 30.04f;
    public const float CleaveLands = 30.09f;
    public const float StarsLand = 30.13f;
    public const float MineOffset = 15f;

    private const float CastShortfall = 0.3f;

    private SimWorld world = null!;
    private Rolls<M4sElectropeEdgeRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sElectropeEdgeRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sElectropeEdgeRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => witch = Spawn(BNpcBaseId.WickedThunder, BNpcNameId.WickedThunder, new Placement(Vector3.Zero, 0f).Face(Once(rolls) * 10f)));
        world.Events.Add(EdgeAt, () => witch?.Cast(ActionId.ElectropeEdge, animationLock: 1.1f));
        world.Events.Add(MinesAppear, () =>
        {
            foreach (var mine in Mines(rolls, once: true).Concat(Mines(rolls, once: false)))
                Spawn(BNpcBaseId.Electromine, BNpcNameId.Electromine, new Placement(mine, 0f));
        });
        world.Events.Add(GleamAt, () => witch?.Cast(ActionId.ElectropeEdgeWitchgleam, animationLock: 1.1f));
        for (var v = 0; v < Volleys.Length; v++)
        {
            var targets = Mines(rolls, once: v == 0);
            world.Events.Add(Volleys[v], () =>
            {
                foreach (var mine in targets)
                    witch?.CastFromHelper(M4sActions.Witchgleam, at: new Placement(Vector3.Zero, 0f).Face(mine));
            });
        }
        world.Events.Add(SymphonyAt, () => witch?.Cast(ActionId.SymphonyFantastique, animationLock: 1.1f));
        world.Events.Add(SparksLand - 7f + CastShortfall, Sparks);
        world.Events.Add(CleaveLands - 7f + CastShortfall, () =>
        {
            witch?.SetRotation(new Placement(Vector3.Zero, 0f).Face(Cleaved(rolls)).Rotation);
            witch?.Cast(rolls.CleaveClockwise ? M4sActions.SidewiseSparkRight : M4sActions.SidewiseSparkLeft);
        });
        world.Events.Add(StarsLand, Stars);
    }

    public static Vector3 Once(Rolls<M4sElectropeEdgeRolls> rolls)
    {
        var b = rolls.OnceBearing;
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b));
    }

    public static Vector3 Cleaved(Rolls<M4sElectropeEdgeRolls> rolls)
    {
        var u = Once(rolls);
        var clockwise = new Vector3(-u.Z, 0f, u.X);
        return rolls.CleaveClockwise ? clockwise : -clockwise;
    }

    public static Vector3[] Mines(Rolls<M4sElectropeEdgeRolls> rolls, bool once)
    {
        var u = Once(rolls) * (once ? 1f : -1f);
        var w = new Vector3(-u.Z, 0f, u.X);
        return [(u + w) * MineOffset, (u - w) * MineOffset];
    }

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: baseId == BNpcBaseId.WickedThunder,
        EnemyList: baseId == BNpcBaseId.WickedThunder ? EnemyListMode.Always : EnemyListMode.Never,
        Placement: at));

    private void Sparks()
    {
        foreach (var mine in Mines(rolls, once: true))
            witch?.CastFromHelper(M4sActions.Spark, at: new Placement(mine - new Vector3(0f, 0f, 5f), 0f));
        foreach (var mine in Mines(rolls, once: false))
            witch?.CastFromHelper(M4sActions.SparkTwo, at: new Placement(mine - new Vector3(0f, 0f, 15f), 0f));
    }

    private void Stars()
    {
        var roles = rolls.EightStar ? Enum.GetValues<PartyRole>() : RoleGroup.Supports.Roles;
        foreach (var role in roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                witch?.CastFromHelper(rolls.EightStar ? M4sActions.EightStar : M4sActions.FourStar, target, at: target.Placement());
    }
}
