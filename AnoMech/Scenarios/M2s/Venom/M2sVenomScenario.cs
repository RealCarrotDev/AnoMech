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

namespace AnoMech.Scenarios.M2s.Venom;

// M2S opener: Call Me Honey, then Splash of Venom (eight spreads) and Drop of Venom (partner stacks on
// one role group), each held until a few seconds after the next Tempting Twist or Honey Beeline.
// Both leave Poison Resistance Down II, so a second circle on anyone kills. The Splinter globs are
// left out. Honey closes with a tank buster.
public sealed class M2sVenomScenario : IScenario<M2sVenomRolls>
{
    public string Name => "Splash / Drop of Venom";
    public IPhase Phase => M2sZone.HoneyBLovely;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M2sVenomAi()];

    public const float FirstPatternAt = 19.65f;
    public const float FirstVenomAt = 30.29f;
    public const float SecondPatternAt = 38.48f;
    public const float SecondVenomAt = 49.15f;
    public const float PatternResolvesAfter = 6.19f;
    public const float BusterCastAt = 55.00f;
    public const float BusterHitsAt = 61.20f;

    private SimWorld world = null!;
    private Rolls<M2sVenomRolls> rolls = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sVenomRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sVenomRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        world.Events.Add(2.00f, () => honey?.Cast(M2sActions.CallMeHoney));
        world.Events.Add(9.12f, () => honey?.Cast(rolls.FirstVenom.BossCast, animationLock: 1.1f));
        world.Events.Add(FirstPatternAt, () => Spears(rolls.FirstPattern));
        world.Events.Add(FirstVenomAt, () => ReleaseVenom(rolls.FirstVenom));
        world.Events.Add(31.31f, () => honey?.Cast(rolls.SecondVenom.BossCast, animationLock: 1.1f));
        world.Events.Add(SecondPatternAt, () => Spears(rolls.SecondPattern));
        world.Events.Add(SecondVenomAt, () => ReleaseVenom(rolls.SecondVenom));
        world.Events.Add(BusterCastAt - 0.1f, MarkTanks);
        world.Events.Add(BusterCastAt, () => honey?.Cast(rolls.KillerSting ? ActionId.KillerSting : ActionId.StingingSlash, animationLock: 1.1f));
        world.Events.Add(BusterHitsAt - 1f, TankBuster);
    }

    private void SpawnHoney()
    {
        honey = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HoneyBLovely,
            NameId: BNpcNameId.HoneyBLovely,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, System.MathF.PI)));
    }

    private void Spears(SpearPattern pattern)
    {
        honey?.Cast(pattern.BossCast, animationLock: 1.1f);
        honey?.CastFromHelper(pattern.Hit, at: pattern.At);
    }

    private void ReleaseVenom(StoredVenom venom)
    {
        var roles = venom.OnEveryone ? Enum.GetValues<PartyRole>() : rolls.DropGroup.Roles;
        foreach (var role in roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                honey?.CastFromHelper(venom.Hit, target, at: target.Placement());
    }

    private IEnumerable<SimCharacter> BusterTargets()
    {
        PartyRole[] roles = rolls.KillerSting ? [PartyRole.MainTank] : [PartyRole.MainTank, PartyRole.OffTank];
        foreach (var role in roles)
            if (world.Party.Get(role) is { } tank && tank.IsAlive())
                yield return tank;
    }

    private void MarkTanks()
    {
        foreach (var tank in BusterTargets())
            tank.AttachLockonVfx(rolls.KillerSting ? LockonId.KillerSting : LockonId.StingingSlash);
    }

    private void TankBuster()
    {
        foreach (var tank in BusterTargets())
            if (rolls.KillerSting) honey?.CastFromHelper(M2sActions.KillerStingStack, tank, at: tank.Placement());
            else honey?.CastFromHelper(M2sActions.StingingSlashCone, tank, at: honey.Placement());
    }
}
