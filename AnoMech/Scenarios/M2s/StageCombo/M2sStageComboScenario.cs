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

    public const float FirstHitAt = 8.18f;
    public const float PlusHitAt = 11.16f;
    public const float LastHitAt = 14.40f;

    private static readonly float[] CardinalBearings = [0f, MathF.PI / 2f, MathF.PI, 3f * MathF.PI / 2f];
    private static readonly float[] IntercardinalBearings = [MathF.PI / 4f, 3f * MathF.PI / 4f, 5f * MathF.PI / 4f, 7f * MathF.PI / 4f];

    private SimWorld world = null!;
    private Rolls<M2sStageComboRolls> rolls = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sStageComboRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sStageComboRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        world.Events.Add(2.00f, () => honey?.Cast(rolls.Combo.BossCast, animationLock: 1.1f));
        world.Events.Add(7.25f, () => honey?.Cast(rolls.Combo.DonutFirst ? ActionId.ComboDonutStep : ActionId.ComboCircleStep));
        world.Events.Add(FirstHitAt, () => { if (rolls.Combo.DonutFirst) DonutAndCardinalCones(); else CircleAndIntercardinalCones(); });
        world.Events.Add(10.36f, () => honey?.Cast(ActionId.ComboPlusStep));
        world.Events.Add(PlusHitAt, () => honey?.CastFromHelper(M2sActions.LacerationPlus, at: Facing(0f)));
        world.Events.Add(13.47f, () => honey?.Cast(rolls.Combo.DonutFirst ? ActionId.ComboCircleStep : ActionId.ComboDonutStep));
        world.Events.Add(LastHitAt, () => { if (rolls.Combo.DonutFirst) CircleAndIntercardinalCones(); else DonutAndCardinalCones(); });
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

    private void DonutAndCardinalCones() => Fire(M2sActions.LacerationDonut, CardinalBearings);

    private void CircleAndIntercardinalCones() => Fire(M2sActions.LacerationCircle, IntercardinalBearings);

    private void Fire(EnemyAction centre, float[] coneBearings)
    {
        honey?.CastFromHelper(centre, at: Facing(0f));
        foreach (var bearing in coneBearings)
            honey?.CastFromHelper(M2sActions.LacerationCone, at: Facing(bearing));
    }
}
