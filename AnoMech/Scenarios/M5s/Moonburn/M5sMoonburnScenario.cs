using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s.Moonburn;

// M5S Frogtourage: four frogs dance down the floor, two down columns and two across rows, and
// Moonburn then burns the three-tile band each one danced. On one axis the two frogs part (the
// outer bands, the middle open), on the other they meet (the middle bands), so two opposite
// cardinals stay safe. Quarter or Eighth Beats lands just before.
// UNVERIFIED: the bands; vbm reads them off the floor as three-tile columns and rows, the log's
// helper positions do not sit on tiles.
public sealed class M5sMoonburnScenario : IScenario<M5sMoonburnRolls>
{
    public string Name => "Frogtourage: Moonburn";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sMoonburnAi()];

    public const float FrogtourageAt = 2.00f;
    public const float FrogsAppear = 5.00f;
    public const float MoonburnLands = 19.69f;
    public const float BeatsCastAt = 14.17f;
    public const float BeatsLand = 19.16f;

    private const float CastShortfall = 0.3f;
    private const float MoonburnCast = 10.5f;
    private const float BeatsCast = 5f;

    // Band centres: the outer pair leaves the two middle tiles open, the inner pair covers them.
    public static readonly float[] Outer = [-12.5f, 12.5f];
    public static readonly float[] Inner = [-2.5f, 2.5f];

    private SimWorld world = null!;
    private Rolls<M5sMoonburnRolls> rolls = null!;
    private SimEnemy? dancer;

    public void Run(SimWorld worldParam, Rolls<M5sMoonburnRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sMoonburnRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => dancer = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.DancingGreen,
            NameId: BNpcNameId.DancingGreen,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(FrogtourageAt, () => dancer?.Cast(ActionId.Frogtourage, animationLock: 1.1f));
        world.Events.Add(FrogsAppear, () =>
        {
            foreach (var band in Bands())
                world.SpawnEnemy(new EnemySpawnConfig(
                    BNpcBaseId: BNpcBaseId.Frogtourage,
                    NameId: BNpcNameId.Frogtourage,
                    Level: Level,
                    Targetable: false,
                    EnemyList: EnemyListMode.Never,
                    Placement: band));
        });
        world.Events.Add(MoonburnLands - MoonburnCast + CastShortfall, () =>
        {
            var i = 0;
            foreach (var band in Bands())
                dancer?.CastFromHelper(i++ % 2 == 0 ? M5sActions.MoonburnA : M5sActions.MoonburnB, at: band);
        });
        world.Events.Add(BeatsCastAt, () => dancer?.Cast(rolls.Quarter ? ActionId.QuarterBeatsBoss : ActionId.EighthBeatsBoss, animationLock: 1.1f));
        world.Events.Add(BeatsLand - BeatsCast + CastShortfall, () =>
        {
            foreach (var role in Enum.GetValues<PartyRole>())
                if ((!rolls.Quarter || rolls.QuarterTargets.Contains(role)) && world.Party.Get(role) is { } member && member.IsAlive())
                    dancer?.CastFromHelper(rolls.Quarter ? M5sActions.QuarterBeats : M5sActions.EighthBeats, member);
        });
    }

    // Column bands start on the south edge facing north, row bands on the east edge facing west.
    private IEnumerable<Placement> Bands()
    {
        foreach (var x in rolls.NorthSouthSafe ? Outer : Inner)
            yield return new Placement(new Vector3(x, 0f, ArenaHalfWidth), MathF.PI);
        foreach (var z in rolls.NorthSouthSafe ? Inner : Outer)
            yield return new Placement(new Vector3(ArenaHalfWidth, 0f, z), -MathF.PI / 2f);
    }
}
