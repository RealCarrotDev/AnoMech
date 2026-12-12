using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s.SecondBeat;

// M2S Honey B. Live: 2nd Beat. Honey stores Spread Love or Drop of Love, then Love Me Tender: two
// Heartsick role stacks share four hearts each, Heart-Struck puddles drop where the stack targets stand
// every two seconds, two Heartsore spreads and two Fracture towers each add a heart, and Tempting Twist
// or Honey Beeline lets the stored love out before the Finale. A fourth heart makes a Drone.
public sealed class M2sSecondBeatScenario : IScenario<M2sSecondBeatRolls>
{
    public string Name => "Honey B. Live: 2nd Beat";
    public IPhase Phase => M2sZone.HoneyBLovely;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M2sSecondBeatAi()];

    public const float HeartsAt = 10.25f;
    public const float MarkersAt = 29.30f;
    // UNVERIFIED: that the puddles follow the Heartsick targets; two drop each time.
    public static readonly float[] PuddlesAt = [29.34f, 31.35f, 33.36f, 35.37f, 37.38f];
    public const float PuddleResolvesAfter = 3.0f;
    public const float TowersAt = 35.37f;
    public const float HeartsickAt = 36.35f;
    public const float HeartsoreMarkedAt = 35.28f;
    public const float HeartsoreAt = 42.38f;
    public const float TowersResolveAt = 43.37f;
    public const float PatternAt = 46.98f;
    public const float PatternResolvesAfter = 6.16f;
    public const float LoveAt = 57.65f;
    private const float FinaleAt = 61.66f;
    private const float TowerRadius = 11f;

    private SimWorld world = null!;
    private Rolls<M2sSecondBeatRolls> rolls = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sSecondBeatRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sSecondBeatRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        world.Events.Add(1.99f, () => honey?.Cast(ActionId.HoneyBLiveSecondBeat, animationLock: 1.1f));
        world.Events.Add(HeartsAt - 1.0f, () => honey?.CastFromHelper(M2sActions.SecondBeatRaidwide));
        world.Events.Add(HeartsAt, GiveStartingHearts);
        world.Events.Add(13.11f, () => honey?.Cast(rolls.DropOfLove ? ActionId.DropOfLove : ActionId.SpreadLove, animationLock: 1.1f));
        world.Events.Add(24.22f, () => honey?.Cast(ActionId.LoveMeTender, animationLock: 1.1f));
        world.Events.Add(MarkersAt, () => Mark(rolls.HeartsickTargets, LockonId.Heartsick));
        foreach (var at in PuddlesAt)
            world.Events.Add(at, Puddles);
        world.Events.Add(HeartsoreMarkedAt, () => Mark(rolls.HeartsoreTargets, LockonId.Heartsore));
        foreach (var tower in Towers(rolls.TowersNorthSouth))
            world.Events.Add(TowersAt, () => honey?.CastFromHelper(M2sActions.Fracture, at: new Placement(tower, 0f)));
        world.Events.Add(HeartsickAt - 1.0f, () => HitEach(rolls.HeartsickTargets, M2sActions.Heartsick));
        world.Events.Add(HeartsoreAt - 1.0f, () => HitEach(rolls.HeartsoreTargets, M2sActions.Heartsore));
        world.Events.Add(PatternAt, Pattern);
        world.Events.Add(LoveAt - 1.0f, ReleaseLove);
        world.Events.Add(FinaleAt, () => honey?.Cast(ActionId.HoneyBFinale, animationLock: 1.1f));
        world.Events.Add(FinaleAt + 5.0f, () => world.Party.ActiveMembers().ToList().ForEach(M2sHearts.Clear));
    }

    public void OnActionResolved(ActionResolved resolved)
        => Core.Game.Towers.ResolveTower(world, resolved, ActionId.Fracture, M2sActions.FractureBigBurst, minSoakers: 1);

    public static IReadOnlyList<Vector3> Towers(bool northSouth) => northSouth
        ? [new Vector3(0f, 0f, -TowerRadius), new Vector3(0f, 0f, TowerRadius)]
        : [new Vector3(TowerRadius, 0f, 0f), new Vector3(-TowerRadius, 0f, 0f)];

    private void SpawnHoney()
    {
        honey = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HoneyBLovely,
            NameId: BNpcNameId.HoneyBLovely,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private IEnumerable<SimCharacter> Living(IEnumerable<PartyRole> roles)
    {
        foreach (var role in roles)
            if (world.Party.Get(role) is { } member && member.IsAlive())
                yield return member;
    }

    private void GiveStartingHearts()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (world.Party.Get(role) is { } member && member.IsAlive())
                M2sHearts.Set(member, rolls.StartingHearts(role));
    }

    private void Mark(IEnumerable<PartyRole> roles, uint lockon)
    {
        foreach (var member in Living(roles))
            member.AttachLockonVfx(lockon);
    }

    private void Puddles()
    {
        foreach (var member in Living(rolls.HeartsickTargets))
            honey?.CastFromHelper(M2sActions.HeartStruck, at: member.Placement());
    }

    private void HitEach(IEnumerable<PartyRole> roles, EnemyAction action)
    {
        foreach (var member in Living(roles))
            honey?.CastFromHelper(action, member, at: member.Placement());
    }

    private void Pattern()
    {
        honey?.Cast(rolls.Twist ? ActionId.BeatTemptingTwist : ActionId.BeatHoneyBeeline, animationLock: 1.1f);
        if (rolls.Twist) honey?.CastFromHelper(M2sActions.BeatTemptingTwistDonut, at: new Placement(Vector3.Zero, 0f));
        else honey?.CastFromHelper(M2sActions.BeatHoneyBeelineLine, at: new Placement(new Vector3(0f, 0f, 30f), MathF.PI));
    }

    private void ReleaseLove()
    {
        if (rolls.DropOfLove) HitEach(rolls.DropGroup.Roles, M2sActions.DropOfLoveHit);
        else HitEach(Enum.GetValues<PartyRole>(), M2sActions.SpreadLoveHit);
    }
}
