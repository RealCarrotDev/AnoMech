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
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s.BackUpDance;

// M5S Disco Infernal 2: Burn Baby Burn again, one role short and one long. Four frogs in the middle
// each cone whoever is nearest (Back-Up Dance), twice, turning from the intercardinals to the
// cardinals or the other way between; the spotlights stand on the other four directions out by the
// wall and swap with them. The short role holds the spotlights while the long role baits, then
// they trade.
// UNVERIFIED: the debuffs' timers, the spotlights' distance and size.
public sealed class M5sBackUpDanceScenario : IScenario<M5sBackUpDanceRolls>
{
    public string Name => "Disco Infernal 2: Back-Up Dance";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sBackUpDanceAi()];

    public const float DiscoLands = 5.96f;
    public const float BurnAt = 6.30f;
    public static readonly float[] Expiries = [15.30f, 25.30f];
    public const float FrogsAppear = 7.00f;
    public static readonly float[] Baits = [17.76f, 27.88f];
    public const float FrogsTurn = 17.90f;

    public const float FrogRadius = 7.07f;
    public const float SpotlightDistance = 15f;
    public const float SpotlightRadius = 2.5f;

    private const float CastShortfall = 0.3f;
    private const float DiscoCast = 4f;
    private const float DanceCast = 9.2f;

    public static float Bearing(int index, bool intercardinal) => (index * 90f + (intercardinal ? 45f : 0f)) * MathF.PI / 180f;

    public static Vector3 OnBearing(float bearing, float radius) => new(MathF.Sin(bearing) * radius, 0f, -MathF.Cos(bearing) * radius);

    private SimWorld world = null!;
    private Rolls<M5sBackUpDanceRolls> rolls = null!;
    private SimEnemy? dancer;
    private readonly List<SimEnemy> frogs = [];
    private readonly List<SimEnemy> spotlights = [];

    public void Run(SimWorld worldParam, Rolls<M5sBackUpDanceRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sBackUpDanceRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => dancer = Spawn(BNpcBaseId.DancingGreen, BNpcNameId.DancingGreen, new Placement(Vector3.Zero, MathF.PI), true));
        world.Events.Add(DiscoLands - DiscoCast + CastShortfall, () => dancer?.Cast(M5sActions.DiscoInfernal));
        world.Events.Add(BurnAt, () =>
        {
            foreach (var role in Enum.GetValues<PartyRole>())
                world.Party.Get(role)?.AddStatus(StatusId.BurnBabyBurn, Expiries[rolls.ShortBurn.Contains(role) ? 0 : 1] - BurnAt);
        });
        world.Events.Add(FrogsAppear, () =>
        {
            for (var i = 0; i < 4; i++)
            {
                var frogAt = OnBearing(Bearing(i, rolls.FrogsIntercardinal(0)), FrogRadius);
                if (Spawn(BNpcBaseId.Frogtourage, BNpcNameId.Frogtourage, new Placement(frogAt, 0f).Face(frogAt * 2f), false) is { } frog)
                    frogs.Add(frog);
                if (Spawn(BNpcBaseId.Spotlight, BNpcNameId.Spotlight, new Placement(Spotlight(0, i), 0f), false) is { } light)
                    spotlights.Add(light);
            }
        });
        world.Events.Add(FrogsTurn, () =>
        {
            for (var i = 0; i < frogs.Count; i++)
            {
                var frogAt = OnBearing(Bearing(i, rolls.FrogsIntercardinal(1)), FrogRadius);
                frogs[i].TeleportTo(new Placement(frogAt, 0f).Face(frogAt * 2f));
            }
            for (var i = 0; i < spotlights.Count; i++)
                spotlights[i].TeleportTo(new Placement(Spotlight(1, i), 0f));
        });
        for (var s = 0; s < 2; s++)
        {
            var set = s;
            world.Events.Add(Baits[s] - DanceCast + CastShortfall, () =>
            {
                foreach (var frog in frogs) frog.Cast(ActionId.BackUpDanceVisual, animationLock: 1.1f);
            });
            world.Events.Add(Baits[s], Dance);
            world.Events.Add(Expiries[s], () => Burn(set));
        }
    }

    public Vector3 Spotlight(int set, int index) => OnBearing(Bearing(index, !rolls.FrogsIntercardinal(set)), SpotlightDistance);

    private void Dance()
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        foreach (var frog in frogs)
        {
            if (living.Count == 0) return;
            var bait = living.OrderBy(m => Vector3.Distance(m.Position, frog.Position)).First();
            var d = bait.Position - frog.Position;
            frog.CastFromHelper(M5sActions.BackUpDance, bait, at: new Placement(frog.Position, MathF.Atan2(d.X, d.Z)));
        }
    }

    private void Burn(int set)
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        var lights = Enumerable.Range(0, 4).Select(i => Spotlight(set, i)).ToList();
        foreach (var role in Enum.GetValues<PartyRole>())
        {
            if (rolls.ShortBurn.Contains(role) != (set == 0) || world.Party.Get(role) is not { } member || !member.IsAlive()) continue;
            var spot = lights.Where(s => Flat(member.Position - s) <= SpotlightRadius).Cast<Vector3?>().FirstOrDefault();
            if (spot is not { } lit)
                member.Die(ActionId.Shame, "Burn Baby Burn: be in a spotlight when it runs out");
            else if (living.Any(o => o != member && Flat(o.Position - lit) <= SpotlightRadius))
                member.Die(ActionId.Shame, "Burn Baby Burn: the spotlight must hold you alone");
        }
    }

    private static float Flat(Vector3 d) => new Vector2(d.X, d.Z).Length();

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at, bool boss) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: boss,
        EnemyList: boss ? EnemyListMode.Always : EnemyListMode.Never,
        Placement: at));
}
