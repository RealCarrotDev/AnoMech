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
using static AnoMech.Scenarios.M7s.M7sConstants;

namespace AnoMech.Scenarios.M7s.SinisterSeeds;

// M7S Sinister Seeds. Four players of one half (tanks and melee, or healers and ranged) are marked
// with a seed (a 6y spread, 7 s). The other four are chased: every 2 s a 7y puddle starts under each
// of them and lands 3 s later, four times. Where the seeds fell, Tendrils of Terror runs out along
// the cardinals and the diagonals, as Impact stacks four on each healer. Then every chasing puddle
// grows back as Roots of Evil, 12 around.
// Spore Sac, Pollen and the adds that come with it are left out.
// UNVERIFIED: that each seed's lines run both ways (cardinal and diagonal).
public sealed class M7sSinisterSeedsScenario : IScenario<M7sSinisterSeedsRolls>
{
    public string Name => "Sinister Seeds";
    public IPhase Phase => M7sZone.BruteAbombinator;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M7sSinisterSeedsAi()];

    public const float SeedsCastAt = 5.10f;
    public const float SpreadCastAt = 6.50f;
    public static readonly float[] ChaseAt = [6.20f, 8.20f, 10.20f, 12.20f];
    public const float SeedsLand = 13.20f;
    public const float TendrilsLand = 17.80f;
    public const float RootsLand = 23.10f;

    private const float SpreadCast = 7f;
    private const float ChaseCast = 3f;
    private const float TendrilsCast = 3f;
    private const float RootsCast = 3f;
    private const float CastShortfall = 0.3f;

    public static IReadOnlyList<PartyRole> Melee { get; } = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.MeleeDpsA, PartyRole.MeleeDpsB];
    public static IReadOnlyList<PartyRole> Ranged { get; } = [PartyRole.RegenHealer, PartyRole.ShieldHealer, PartyRole.PhysRangedDps, PartyRole.CasterDps];

    private SimWorld world = null!;
    private Rolls<M7sSinisterSeedsRolls> rolls = null!;
    private SimEnemy? brute;
    private readonly List<Vector3> chased = [];
    private readonly List<Vector3> seeds = [];

    public void Run(SimWorld worldParam, Rolls<M7sSinisterSeedsRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M7sSinisterSeedsRolls>>)AiStrats[idx]).Run(rolls, world);

        var seeded = rolls.SeedsOnMelee ? Melee : Ranged;
        var chasedRoles = rolls.SeedsOnMelee ? Ranged : Melee;

        world.Events.Add(0.00f, () => brute = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteAbombinator,
            NameId: BNpcNameId.BruteAbombinator,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(SeedsCastAt, () => brute?.Cast(ActionId.SinisterSeedsVisual, animationLock: 1.1f));
        world.Events.Add(SpreadCastAt, () =>
        {
            foreach (var role in seeded)
                if (world.Party.Get(role) is { } member && member.IsAlive())
                    brute?.CastFromHelper(M7sActions.SinisterSeedsSpread, member);
        });
        foreach (var at in ChaseAt)
            world.Events.Add(at, () =>
            {
                foreach (var role in chasedRoles)
                    if (world.Party.Get(role) is { } member && member.IsAlive())
                    {
                        chased.Add(member.Position);
                        brute?.CastFromHelper(M7sActions.SinisterSeedsChase, at: member.Placement());
                    }
            });
        world.Events.Add(SeedsLand, () =>
        {
            foreach (var role in seeded)
                if (world.Party.Get(role) is { } member && member.IsAlive())
                    seeds.Add(member.Position);
        });
        world.Events.Add(TendrilsLand - TendrilsCast + CastShortfall, () =>
        {
            foreach (var seed in seeds)
            {
                brute?.CastFromHelper(M7sActions.TendrilsOfTerror, at: new Placement(seed, 0f));
                brute?.CastFromHelper(M7sActions.TendrilsOfTerror, at: new Placement(seed, MathF.PI / 4f));
            }
        });
        world.Events.Add(TendrilsLand, () =>
        {
            foreach (var role in new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer })
                if (world.Party.Get(role) is { } healer && healer.IsAlive())
                    brute?.CastFromHelper(M7sActions.Impact, healer);
        });
        world.Events.Add(RootsLand - RootsCast + CastShortfall, () =>
        {
            foreach (var spot in chased)
                brute?.CastFromHelper(M7sActions.RootsOfEvil, at: new Placement(spot, 0f));
        });
    }
}
