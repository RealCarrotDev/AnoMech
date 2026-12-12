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
using AnoMech.Scenarios.M2s.StageCombo;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s.ThirdBeat;

// M2S Honey B. Live: 3rd Beat. Everyone starts on no hearts with Poison 'n' Pop, which bursts in a
// wide circle that adds a heart to all it hits. One role group bursts after each Stage Combo while
// the other soaks four Fracture towers; then Tempting Twist or Honey Beeline lets the stored Spread
// Love or Drop of Love out before the Finale.
public sealed class M2sThirdBeatScenario : IScenario<M2sThirdBeatRolls>
{
    public string Name => "Honey B. Live: 3rd Beat";
    public IPhase Phase => M2sZone.HoneyBLovely;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M2sThirdBeatAi()];

    public const float HeartsAt = 10.30f;
    public const float FirstComboAt = 19.26f;
    public const float SecondComboAt = 38.88f;
    public static readonly float[] TowersAt = [31.69f, 51.32f];
    public const float TowerResolvesAfter = 8.0f;
    public static readonly float[] BurstAt = [36.33f, 56.32f];
    public const float PatternAt = 63.53f;
    public const float PatternResolvesAfter = 6.16f;
    public const float LoveAt = 74.18f;
    private const float FinaleAt = 77.50f;
    private const ushort PoisonNPop = 3934;

    private SimWorld world = null!;
    private Rolls<M2sThirdBeatRolls> rolls = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sThirdBeatRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sThirdBeatRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        world.Events.Add(2.00f, () => honey?.Cast(ActionId.HoneyBLiveThirdBeat, animationLock: 1.1f));
        world.Events.Add(HeartsAt, () => honey?.CastFromHelper(M2sActions.ThirdBeatRaidwide));
        world.Events.Add(HeartsAt, StartBeat);
        world.Events.Add(12.13f, () => honey?.Cast(rolls.DropOfLove ? ActionId.DropOfLove : ActionId.SpreadLove, animationLock: 1.1f));
        M2sStageComboScenario.Schedule(world, () => honey, rolls.FirstCombo, FirstComboAt);
        M2sStageComboScenario.Schedule(world, () => honey, rolls.SecondCombo, SecondComboAt);
        for (var wave = 0; wave < 2; wave++)
        {
            var group = wave == 0 ? rolls.FirstBurst : rolls.SecondBurst;
            foreach (var tower in Towers(TowersNorthSouth(rolls, wave)))
                world.Events.Add(TowersAt[wave], () => honey?.CastFromHelper(M2sActions.Fracture, at: new Placement(tower, 0f)));
            world.Events.Add(BurstAt[wave], () => HitEach(group.Roles, M2sActions.PoisonNPopBurst));
        }
        world.Events.Add(PatternAt, Pattern);
        world.Events.Add(LoveAt, ReleaseLove);
        world.Events.Add(FinaleAt, () => honey?.Cast(ActionId.HoneyBFinale, animationLock: 1.1f));
        world.Events.Add(FinaleAt + 5.0f, () => world.Party.ActiveMembers().ToList().ForEach(M2sHearts.Clear));
    }

    public void OnActionResolved(ActionResolved resolved)
        => Core.Game.Towers.ResolveTower(world, resolved, ActionId.Fracture, M2sActions.FractureBigBurst, minSoakers: 1);

    public static bool TowersNorthSouth(Rolls<M2sThirdBeatRolls> rolls, int wave)
        => rolls.FirstTowersNorthSouth == (wave == 0);

    public static IReadOnlyList<Vector3> Towers(bool northSouth) => northSouth
        ? [new(-4.5f, 0f, -10f), new(4.5f, 0f, -10f), new(4.5f, 0f, 10f), new(-4.5f, 0f, 10f)]
        : [new(-10f, 0f, -4.5f), new(10f, 0f, -4.5f), new(10f, 0f, 4.5f), new(-10f, 0f, 4.5f)];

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

    private void StartBeat()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (world.Party.Get(role) is { } member && member.IsAlive())
            {
                M2sHearts.Set(member, 0);
                var burstAt = BurstAt[rolls.FirstBurst.Contains(role) ? 0 : 1];
                member.AddStatus(PoisonNPop, burstAt - HeartsAt);
            }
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
