using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M9s.HalfMoon;
using static AnoMech.Scenarios.M9s.M9sConstants;

namespace AnoMech.Scenarios.M9s.Coffinmaker;

// The Coffinmaker, on the narrowed 20x40 arena: it crushes the northmost 10y row with Dead Wake,
// then four 5-wide columns fire down the rest (Coffinfiller: two together, a third 3 s later)
// while Vamp Fatale, at the east or west wall, cleaves the front or back half with Half Moon and
// then the other. Three times; the last row instead gets two volleys, the second with Half Moon
// from the rear splitting west from east.
// UNVERIFIED: which columns fire together and that a column is always left alone, the wall she
// casts from, and the timings (cactbot's, from the first Dead Wake). The Coffinmaker is not drawn.
public sealed class M9sCoffinmakerScenario : IScenario<M9sCoffinmakerRolls>
{
    public string Name => "Coffinmaker: Dead Wake, Coffinfiller and Half Moon";
    public IPhase Phase => M9sZone.Coffinmaker;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M9sCoffinmakerAi()];

    public static readonly float[] DeadWakeLands = [5.0f, 22.4f, 39.7f];
    public static readonly float[] VolleyLands = [12.2f, 29.6f, 46.9f, 57.0f];
    public const float ThirdColumnDelay = 3.0f;
    public const float RowLength = 10f;
    public const float ColumnWidth = 5f;

    private static readonly EnemyAction[] Fillers = [M9sActions.CoffinfillerLong, M9sActions.CoffinfillerMedium, M9sActions.CoffinfillerShort, M9sActions.CoffinfillerShort];

    private const float DeadWakeCast = 5.0f;
    private const float FillerCast = 5.0f;
    private const float HalfMoonFirstCast = 5.0f;
    private const float HalfMoonSecondCast = 8.0f;
    private const float CastShortfall = 0.3f;

    public static float ColumnX(int column) => -7.5f + column * ColumnWidth;

    public static float Front(int cycle) => -ArenaHalfWidth + RowLength * Math.Min(cycle + 1, 3);

    public static float Middle(int cycle) => (Front(cycle) + ArenaHalfWidth) / 2f;

    // The half her first Half Moon hits, for the side casts: +1 south, -1 north; for the rear cast: +1 east, -1 west.
    public static float FirstHalf(Rolls<M9sCoffinmakerRolls> rolls, int cycle)
    {
        var left = cycle < 3 ? (rolls.BossEast ? 1f : -1f) : -1f;
        return rolls.LeftFirst(cycle) ? left : -left;
    }

    private SimWorld world = null!;
    private Rolls<M9sCoffinmakerRolls> rolls = null!;
    private SimEnemy? vamp;

    public void Run(SimWorld worldParam, Rolls<M9sCoffinmakerRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M9sCoffinmakerRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => vamp = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.VampFatale,
            NameId: BNpcNameId.VampFatale,
            Level: Level,
            Targetable: false,
            Placement: SidePlacement(0))));

        for (var row = 0; row < DeadWakeLands.Length; row++)
        {
            var top = -ArenaHalfWidth + row * RowLength;
            world.Events.Add(DeadWakeLands[row] - DeadWakeCast + CastShortfall, () =>
                vamp?.CastFromHelper(M9sActions.DeadWake, at: new Placement(new Vector3(0f, 0f, top), 0f)));
            world.Events.Add(DeadWakeLands[row] + 0.1f, () =>
                world.EnforceArenaBoundary(new RectArena(-10f, 10f, top + RowLength, ArenaHalfWidth), "Walked into the Coffinmaker's rows"));
        }

        for (var cycle = 0; cycle < VolleyLands.Length; cycle++)
        {
            var c = cycle;
            var lands = VolleyLands[c];
            var front = Front(c);
            var filler = Fillers[c];
            var boss = c < 3 ? SidePlacement(c) : new Placement(new Vector3(0f, 0f, ArenaHalfWidth), MathF.PI);
            var side = rolls.LeftFirst(c) ? MoonSide.LeftFirst : MoonSide.RightFirst;
            var left = boss.Rotation + MathF.PI / 2f;
            var right = boss.Rotation - MathF.PI / 2f;

            world.Events.Add(lands - HalfMoonFirstCast - 0.5f, () =>
            {
                vamp?.TeleportTo(boss);
                vamp?.Cast(side.BossCast, animationLock: 1.1f);
            });
            world.Events.Add(lands - HalfMoonFirstCast + CastShortfall, () =>
            {
                vamp?.CastFromHelper(side.First, at: new Placement(boss.Position, side.StartsLeft ? left : right));
                vamp?.CastFromHelper(side.Second, at: new Placement(boss.Position, side.StartsLeft ? right : left));
            });
            world.Events.Add(lands - FillerCast + CastShortfall, () =>
            {
                foreach (var column in rolls.FirstPair(c))
                    vamp?.CastFromHelper(filler, at: new Placement(new Vector3(ColumnX(column), 0f, front), 0f));
            });
            world.Events.Add(lands + ThirdColumnDelay - FillerCast + CastShortfall, () =>
                vamp?.CastFromHelper(filler, at: new Placement(new Vector3(ColumnX(rolls.Third(c)), 0f, front), 0f)));
        }
    }

    private Placement SidePlacement(int cycle) =>
        rolls.BossEast
            ? new Placement(new Vector3(10f, 0f, Middle(cycle)), -MathF.PI / 2f)
            : new Placement(new Vector3(-10f, 0f, Middle(cycle)), MathF.PI / 2f);
}
