using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s.RottenHeart;

// M2S last phase: a tank buster, then Rotten Heart. Each pair's α and β burst for everyone when they
// touch, which clears both; a debuff that runs out kills its holder. A burst leaves a magic
// vulnerability, so the pairs must pop well apart and clear of each Call Me Honey. Sheer Heart Attack,
// the enrage, is left out.
public sealed class M2sRottenHeartScenario : IScenario<M2sRottenHeartRolls>
{
    public string Name => "Rotten Heart";
    public IPhase Phase => M2sZone.HoneyBLovely;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M2sRottenHeartAi()];

    public const float BusterCastAt = 2.00f;
    public const float BusterHitsAt = 7.26f;
    public const float DebuffsAt = 23.20f;
    public static readonly float[] Durations = [12f, 28f, 44f, 60f];
    public static readonly float[] CallMeHoneyAt = [34.70f, 51.90f, 69.10f, 86.30f];
    // UNVERIFIED: how close counts as touching.
    public const float TouchRadius = 1.0f;

    private SimWorld world = null!;
    private Rolls<M2sRottenHeartRolls> rolls = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sRottenHeartRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sRottenHeartRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        M2sTankBuster.Schedule(world, () => honey, rolls.KillerSting, BusterCastAt, BusterHitsAt);
        world.Events.Add(DebuffsAt - 4.6f, () => honey?.Cast(ActionId.RottenHeart, animationLock: 1.1f));
        world.Events.Add(DebuffsAt, () => honey?.CastFromHelper(M2sActions.RottenHeartRaidwide));
        world.Events.Add(DebuffsAt, GiveDebuffs);
        for (var pair = 0; pair < Durations.Length; pair++)
        {
            var p = pair;
            world.Events.Add(DebuffsAt + Durations[p] - 0.05f, () => RunOut(p));
        }
        foreach (var at in CallMeHoneyAt)
            world.Events.Add(at, () => honey?.Cast(M2sActions.CallMeHoneyAfterBurst));
    }

    public void Tick(float delta, float elapsed)
    {
        foreach (var alpha in Holding(StatusId.BeelovedVenomAlpha))
            foreach (var beta in Holding(StatusId.BeelovedVenomBeta))
                if (Vector3.Distance(alpha.Position, beta.Position) <= TouchRadius)
                {
                    alpha.RemoveStatus(StatusId.BeelovedVenomAlpha);
                    beta.RemoveStatus(StatusId.BeelovedVenomBeta);
                    honey?.CastFromHelper(M2sActions.RottenHeartBigBurst);
                    return;
                }
    }

    private IEnumerable<SimCharacter> Holding(ushort status)
        => world.Party.ActiveMembers().Where(m => m.IsAlive() && m.HasStatus(status)).ToList();

    private void SpawnHoney()
    {
        honey = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HoneyBLovely,
            NameId: BNpcNameId.HoneyBLovely,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private void GiveDebuffs()
    {
        for (var pair = 0; pair < Durations.Length; pair++)
        {
            var (a, b) = rolls.Pair(pair);
            var alpha = world.Party.Get(a);
            var beta = world.Party.Get(b);
            alpha?.AddStatus(StatusId.BeelovedVenomAlpha, Durations[pair]);
            beta?.AddStatus(StatusId.BeelovedVenomBeta, Durations[pair]);
            if (alpha != null && beta != null)
                world.Tether(alpha, beta, TetherId.RottenHeart).BreaksWhen(t => !(t.A?.HasStatus(StatusId.BeelovedVenomAlpha) ?? false));
        }
    }

    private void RunOut(int pair)
    {
        var (a, b) = rolls.Pair(pair);
        if (world.Party.Get(a) is { } alpha && alpha.IsAlive() && alpha.HasStatus(StatusId.BeelovedVenomAlpha))
            alpha.DieOfStatus(StatusId.BeelovedVenomAlpha, "ran out before its holder touched the β partner");
        if (world.Party.Get(b) is { } beta && beta.IsAlive() && beta.HasStatus(StatusId.BeelovedVenomBeta))
            beta.DieOfStatus(StatusId.BeelovedVenomBeta, "ran out before its holder touched the α partner");
    }
}
