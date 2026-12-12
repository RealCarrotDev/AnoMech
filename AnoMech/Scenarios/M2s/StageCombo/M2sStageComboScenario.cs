using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s.StageCombo;

// Centerstage / Outerstage Combo: three untelegraphed Lacerations from the boss. The donut comes with
// cones on the cardinals, the point-blank circle with cones on the intercardinals, and the plus always
// sits in the middle. Centerstage runs donut, plus, circle; Outerstage the reverse.
public sealed class M2sStageComboScenario : IScenario<M2sStageComboRolls>
{
    public string Name => "Centerstage / Outerstage Combo";
    public IPhase Phase => M2sZone.HoneyBLovely;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M2sStageComboAi()];

    public const float CastAt = 2.00f;
    public const float FirstHitAfter = 6.18f;
    public const float PlusHitAfter = 9.16f;
    public const float LastHitAfter = 12.40f;

    private static readonly float[] CardinalBearings = [0f, MathF.PI / 2f, MathF.PI, 3f * MathF.PI / 2f];
    private static readonly float[] IntercardinalBearings = [MathF.PI / 4f, 3f * MathF.PI / 4f, 5f * MathF.PI / 4f, 7f * MathF.PI / 4f];

    private SimWorld world = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sStageComboRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sStageComboRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        Schedule(world, () => honey, rolls.Combo, CastAt);
    }

    // The whole combo from its cast, for any scenario Honey runs it in.
    public static void Schedule(SimWorld world, Func<SimEnemy?> honey, StageCombo combo, float castAt)
    {
        world.Events.Add(castAt, () => honey()?.Cast(combo.BossCast, animationLock: 1.1f));
        world.Events.Add(castAt + 5.25f, () => honey()?.Cast(combo.DonutFirst ? ActionId.ComboDonutStep : ActionId.ComboCircleStep));
        world.Events.Add(castAt + FirstHitAfter, () => { if (combo.DonutFirst) DonutAndCardinalCones(honey()); else CircleAndIntercardinalCones(honey()); });
        world.Events.Add(castAt + 8.36f, () => honey()?.Cast(ActionId.ComboPlusStep));
        world.Events.Add(castAt + PlusHitAfter, () => honey()?.CastFromHelper(M2sActions.LacerationPlus, at: Facing(0f)));
        world.Events.Add(castAt + 11.47f, () => honey()?.Cast(combo.DonutFirst ? ActionId.ComboCircleStep : ActionId.ComboDonutStep));
        world.Events.Add(castAt + LastHitAfter, () => { if (combo.DonutFirst) CircleAndIntercardinalCones(honey()); else DonutAndCardinalCones(honey()); });
    }

    private void SpawnHoney()
    {
        honey = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HoneyBLovely,
            NameId: BNpcNameId.HoneyBLovely,
            Level: Level,
            Targetable: true,
            Placement: Facing(0f)));
    }

    private static Placement Facing(float bearing) => new(Vector3.Zero, MathF.PI - bearing);

    private static void DonutAndCardinalCones(SimEnemy? honey) => Fire(honey, M2sActions.LacerationDonut, CardinalBearings);

    private static void CircleAndIntercardinalCones(SimEnemy? honey) => Fire(honey, M2sActions.LacerationCircle, IntercardinalBearings);

    private static void Fire(SimEnemy? honey, EnemyAction centre, float[] coneBearings)
    {
        honey?.CastFromHelper(centre, at: Facing(0f));
        foreach (var bearing in coneBearings)
            honey?.CastFromHelper(M2sActions.LacerationCone, at: Facing(bearing));
    }
}
