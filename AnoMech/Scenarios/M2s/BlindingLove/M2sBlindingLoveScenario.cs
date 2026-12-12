using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s.BlindingLove;

// M2S first Alarm Pheromones, after a tank buster: groupbees at the edge each fire a line through the
// player they lined up on seven seconds earlier. A line leaves Damage Down, so a second one kills.
public sealed class M2sBlindingLoveScenario : IScenario<M2sBlindingLoveRolls>
{
    public string Name => "Alarm Pheromones: Blinding Love";
    public IPhase Phase => M2sZone.HoneyBLovely;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M2sBlindingLoveAi()];

    public const float BusterCastAt = 2.00f;
    public const float BusterHitsAt = 7.26f;
    public const float FirstBeeAt = 20.07f;
    public const float BeeEvery = 1.2f;
    public const float BeeCast = 6.7f;
    public const int Bees = 16;
    public const float BeeRadius = 20f;

    private SimWorld world = null!;
    private Rolls<M2sBlindingLoveRolls> rolls = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sBlindingLoveRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sBlindingLoveRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        M2sTankBuster.Schedule(world, () => honey, rolls.KillerSting, BusterCastAt, BusterHitsAt);
        world.Events.Add(11.15f, () => honey?.Cast(ActionId.AlarmPheromones, animationLock: 1.1f));
        for (var bee = 0; bee < Bees; bee++)
        {
            var b = bee;
            world.Events.Add(BeeAt(b), () => Bee(b));
        }
    }

    public static float BeeAt(int bee) => FirstBeeAt + bee * BeeEvery;

    public static Vector3 BeeSpot(Rolls<M2sBlindingLoveRolls> rolls, int bee)
    {
        var r = rolls.BeeSpots[bee] * MathF.PI / 8f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * BeeRadius;
    }

    private void SpawnHoney()
    {
        honey = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HoneyBLovely,
            NameId: BNpcNameId.HoneyBLovely,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private void Bee(int bee)
    {
        var from = BeeSpot(rolls, bee);
        var target = world.Party.Get((PartyRole)rolls.BeeTargets[bee]);
        var aim = target is { } t && t.IsAlive() ? t.Position : Vector3.Zero;
        honey?.CastFromHelper(M2sActions.BlindingLoveBait, at: new Placement(from, 0f).Face(aim));
    }
}
