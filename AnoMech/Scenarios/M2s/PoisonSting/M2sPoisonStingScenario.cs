using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M2s.Venom;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s.PoisonSting;

// M2S second Alarm Pheromones. Groupbees charge down four fixed lanes, two north-south and two
// east-west ten yalms off centre, leaving a box in the middle and pockets at the cardinals. Poison
// Sting drops on one support and one DPS four times over, then Bee Sting stacks the roles, a tank
// buster follows and Tempting Twist or Honey Beeline lets the stored venom out.
public sealed class M2sPoisonStingScenario : IScenario<M2sPoisonStingRolls>
{
    public string Name => "Alarm Pheromones: Poison / Bee Sting";
    public IPhase Phase => M2sZone.HoneyBLovely;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M2sPoisonStingAi()];

    public static readonly float[] PoisonMarkedAt = [15.26f, 20.26f, 25.29f, 30.28f];
    // UNVERIFIED: the charges' rhythm; the last set starts at 40.39.
    public static readonly float[] ChargesResolveAt = [21.66f, 26.66f, 31.66f, 36.66f, 41.66f, 46.39f];
    public const float ChargeCast = 6.0f;
    public const float LaneOffset = 10f;
    public const float BeeStingAt = 46.22f;
    public const float BusterCastAt = 49.34f;
    public const float BusterHitsAt = 54.59f;
    public const float PatternAt = 61.09f;
    public const float PatternResolvesAfter = 6.19f;
    private const float VenomAt = 71.73f;

    private SimWorld world = null!;
    private Rolls<M2sPoisonStingRolls> rolls = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sPoisonStingRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sPoisonStingRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        world.Events.Add(2.00f, () => honey?.Cast(rolls.Venom.BossCast, animationLock: 1.1f));
        world.Events.Add(9.10f, () => honey?.Cast(ActionId.AlarmPheromones, animationLock: 1.1f));
        world.Events.Add(PoisonMarkedAt[0], () => honey?.Cast(ActionId.PoisonSting, animationLock: 1.1f));
        for (var round = 0; round < PoisonMarkedAt.Length; round++)
        {
            var targets = rolls.PoisonTargets(round);
            world.Events.Add(PoisonMarkedAt[round], () => HitEach(targets, M2sActions.PoisonStingHit, LockonId.PoisonSting));
        }
        foreach (var at in ChargesResolveAt)
            world.Events.Add(at - ChargeCast, Charges);
        world.Events.Add(BeeStingAt - 5.0f, () => honey?.Cast(ActionId.BeeSting, animationLock: 1.1f));
        world.Events.Add(BeeStingAt - 5.0f, () => HitEach(rolls.BeeStingTargets, M2sActions.BeeStingStack, LockonId.BeeSting));
        M2sTankBuster.Schedule(world, () => honey, rolls.KillerSting, BusterCastAt, BusterHitsAt);
        world.Events.Add(PatternAt, () =>
        {
            honey?.Cast(rolls.Pattern.BossCast, animationLock: 1.1f);
            honey?.CastFromHelper(rolls.Pattern.Hit, at: rolls.Pattern.At);
        });
        world.Events.Add(VenomAt, ReleaseVenom);
    }

    // Each lane runs the length of the arena, ten yalms wide.
    public static IEnumerable<Placement> Lanes()
    {
        foreach (var offset in new[] { -LaneOffset, LaneOffset })
        {
            yield return new Placement(new Vector3(offset, 0f, -22.5f), 0f);
            yield return new Placement(new Vector3(-22.5f, 0f, offset), MathF.PI / 2f);
        }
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

    private void Charges()
    {
        foreach (var lane in Lanes())
            honey?.CastFromHelper(M2sActions.BlindingLoveCharge, at: lane);
    }

    private void HitEach(IEnumerable<PartyRole> roles, EnemyAction action, uint lockon)
    {
        foreach (var role in roles)
            if (world.Party.Get(role) is { } member && member.IsAlive())
            {
                member.AttachLockonVfx(lockon);
                honey?.CastFromHelper(action, member, at: member.Placement());
            }
    }

    private void ReleaseVenom()
    {
        var roles = rolls.Venom.OnEveryone ? Enum.GetValues<PartyRole>() : rolls.DropGroup.Roles;
        foreach (var role in roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                honey?.CastFromHelper(rolls.Venom.Hit, target, at: target.Placement());
    }
}
