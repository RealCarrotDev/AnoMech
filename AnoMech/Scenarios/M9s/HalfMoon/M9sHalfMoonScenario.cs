using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M9s.M9sConstants;

namespace AnoMech.Scenarios.M9s.HalfMoon;

// Half Moon: from the arena's edge, facing the middle, Vamp Fatale cleaves one half of the arena and
// then the other, her left or her right first.
public sealed class M9sHalfMoonScenario : IScenario<M9sHalfMoonRolls>
{
    public string Name => "Half Moon";
    public IPhase Phase => M9sZone.VampFatale;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M9sHalfMoonAi()];

    public const float FirstLands = 7.0f;
    public const float SecondLands = 10.0f;

    private SimWorld world = null!;
    private Rolls<M9sHalfMoonRolls> rolls = null!;
    private SimEnemy? vamp;

    public static Vector3 AtBearing(float bearing, float radius) => new(MathF.Sin(bearing) * radius, 0f, -MathF.Cos(bearing) * radius);

    public void Run(SimWorld worldParam, Rolls<M9sHalfMoonRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M9sHalfMoonRolls>>)AiStrats[idx]).Run(rolls, world);

        var side = rolls.Side;
        var bearing = rolls.BossBearing;
        var at = AtBearing(bearing, ArenaHalfWidth);
        var left = MathF.PI / 2f - bearing;
        var right = 3f * MathF.PI / 2f - bearing;

        world.Events.Add(0.00f, () => vamp = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.VampFatale,
            NameId: BNpcNameId.VampFatale,
            Level: Level,
            Targetable: true,
            Placement: new Placement(at, -bearing))));
        world.Events.Add(2.00f, () =>
        {
            vamp?.Cast(side.BossCast, animationLock: 1.1f);
            vamp?.CastFromHelper(side.First, at: new Placement(at, side.StartsLeft ? left : right));
            vamp?.CastFromHelper(side.Second, at: new Placement(at, side.StartsLeft ? right : left));
        });
    }
}
