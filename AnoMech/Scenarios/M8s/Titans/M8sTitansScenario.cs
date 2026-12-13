using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M8s.M8sConstants;

namespace AnoMech.Scenarios.M8s.Titans;

// M8S Great Divide, then Terrestrial Titans. Two pillars land on opposite cardinals; Titanic Pursuit
// cuts them and each falls sideways (30 long, 10 wide), leaving two opposite intercardinals. Two
// bits on the other cardinals fire Fanged Crossing as the pillars land: a plus that cuts off one of
// those corners and an X that leaves the other, so the safe corner is the one beside the X.
// Written for one layout (pillars north and south, the X west), turned and mirrored.
// UNVERIFIED: the pillars' and bits' distance from the middle and the way the pillars fall.
public sealed class M8sTitansScenario : IScenario<M8sTitansRolls>
{
    public string Name => "Great Divide and Terrestrial Titans";
    public IPhase Phase => M8sZone.HowlingBlade;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M8sTitansAi()];

    public const float DivideCastAt = 1.00f;
    public const float TitansCastAt = 8.00f;
    public const float PillarsLand = 11.70f;
    public const float PursuitLands = 15.70f;
    public const float CrossingLands = 23.50f;

    private const float TitansCast = 4f;
    private const float PursuitCast = 4f;
    private const float TowerfallCast = 8f;
    private const float CrossingCast = 4f;
    private const float CastShortfall = 0.3f;

    private static readonly (Vector3 At, float Facing)[] Pillars = [(new(0f, 0f, -14f), -MathF.PI / 2f), (new(0f, 0f, 14f), MathF.PI / 2f)];
    private static readonly Vector3 PlusBit = new(14f, 0f, 0f);
    private static readonly Vector3 XBit = new(-14f, 0f, 0f);
    public static readonly Vector3 SafeCorner = new(-11.3f, 0f, 11.3f);

    public static Vector3 Place(Vector3 p, float turn, bool mirrored)
    {
        var x = mirrored ? -p.X : p.X;
        return new Vector3(x * MathF.Cos(turn) - p.Z * MathF.Sin(turn), 0f, x * MathF.Sin(turn) + p.Z * MathF.Cos(turn));
    }

    private static float Face(float facing, float turn, bool mirrored) => (mirrored ? -facing : facing) - turn;

    private SimWorld world = null!;
    private Rolls<M8sTitansRolls> rolls = null!;
    private SimEnemy? wolf;

    public void Run(SimWorld worldParam, Rolls<M8sTitansRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M8sTitansRolls>>)AiStrats[idx]).Run(rolls, world);

        var turn = rolls.Turn;
        var mirrored = rolls.Mirrored;

        world.Events.Add(0.00f, () => wolf = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HowlingBlade,
            NameId: BNpcNameId.HowlingBlade,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(DivideCastAt, () =>
        {
            if (world.Party.Get(PartyRole.MainTank) is { } tank) wolf?.Cast(M8sActions.GreatDivide, tank);
        });
        world.Events.Add(TitansCastAt, () =>
        {
            wolf?.Cast(ActionId.TerrestrialTitansVisual, animationLock: 1.1f);
            foreach (var (at, _) in Pillars)
                wolf?.CastFromHelper(M8sActions.TerrestrialTitans, at: new Placement(Place(at, turn, mirrored), 0f));
        });
        world.Events.Add(PursuitLands - PursuitCast + CastShortfall, () => wolf?.CastFromHelper(M8sActions.TitanicPursuit, at: new Placement(Vector3.Zero, 0f)));
        world.Events.Add(CrossingLands - TowerfallCast + CastShortfall, () =>
        {
            foreach (var (at, facing) in Pillars)
                wolf?.CastFromHelper(M8sActions.Towerfall, at: new Placement(Place(at, turn, mirrored), Face(facing, turn, mirrored)));
        });
        world.Events.Add(CrossingLands - CrossingCast + CastShortfall, () =>
        {
            wolf?.CastFromHelper(M8sActions.FangedCrossing, at: new Placement(Place(PlusBit, turn, mirrored), -turn));
            wolf?.CastFromHelper(M8sActions.FangedCrossingX, at: new Placement(Place(XBit, turn, mirrored), -turn));
        });
    }
}
