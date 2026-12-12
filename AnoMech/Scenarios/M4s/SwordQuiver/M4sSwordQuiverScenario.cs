using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.SwordQuiver;

// M4S Sword Quiver, three times: four hits leave four sword lines through the platform, one north
// to south, two at 118 degrees from it, and one across the north, middle or south row as the cast
// says. They burst, and Laceration cones out from the middle at every member of one role group,
// each needing exactly one partner of the other group beside them.
public sealed class M4sSwordQuiverScenario : IScenario<M4sSwordQuiverRolls>
{
    public string Name => "Sword Quiver";
    public IPhase Phase => M4sSecondZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sSwordQuiverAi()];

    public const int Quivers = 3;
    // UNVERIFIED: the second and third casts' start, from the gap between casts alone.
    public const float Cycle = 17.18f;
    public const float FirstQuiverAt = 2.00f;
    public static readonly float[] HitsAfter = [6.36f, 7.34f, 8.37f, 9.57f];
    public const float BurstAfter = 13.88f;
    public const float LacerationAfter = 14.08f;
    public const float LineHalfWidth = 6f;
    public const float LineHalfLength = 30f;
    public static readonly float[] SlantedAngles = [0f, 118f * MathF.PI / 180f, -118f * MathF.PI / 180f];

    private const float CastShortfall = 0.3f;
    private const float BurstCast = 1f;

    private SimWorld world = null!;
    private Rolls<M4sSwordQuiverRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sSwordQuiverRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sSwordQuiverRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            world.EnforceArenaBoundary(new RectArena(-20f, 20f, -15f, 15f));
            witch = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.WickedThunderSecond,
                NameId: BNpcNameId.WickedThunderSecond,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(new Vector3(0f, 0f, -15f), 0f)));
        });
        for (var q = 0; q < Quivers; q++)
        {
            var quiver = q;
            var start = QuiverAt(q);
            world.Events.Add(start, () => witch?.Cast(rolls.Row(quiver).BossCast, animationLock: 1.1f));
            foreach (var hit in HitsAfter)
                world.Events.Add(start + hit, () => witch?.CastFromHelper(M4sActions.SwordQuiverHit, at: new Placement(Vector3.Zero, 0f)));
            world.Events.Add(start + BurstAfter - BurstCast + CastShortfall, () =>
            {
                foreach (var (centre, angle) in Lines(rolls, quiver))
                {
                    var along = new Vector3(MathF.Sin(angle), 0f, MathF.Cos(angle));
                    witch?.CastFromHelper(M4sActions.SwordQuiverBurst, at: new Placement(centre - along * LineHalfLength, angle));
                }
            });
            world.Events.Add(start + LacerationAfter, () =>
            {
                foreach (var role in rolls.Laceration(quiver).Roles)
                    if (world.Party.Get(role) is { } target && target.IsAlive())
                        witch?.CastFromHelper(M4sActions.SwordQuiverLaceration, at: new Placement(Vector3.Zero, 0f).Face(target.Position));
            });
        }
    }

    public static float QuiverAt(int quiver) => FirstQuiverAt + quiver * Cycle;

    public static IEnumerable<(Vector3 Centre, float Angle)> Lines(Rolls<M4sSwordQuiverRolls> rolls, int quiver)
    {
        foreach (var angle in SlantedAngles)
            yield return (Vector3.Zero, angle);
        yield return (new Vector3(0f, 0f, rolls.Row(quiver).Z), MathF.PI / 2f);
    }

    public static float DistanceToLines(Rolls<M4sSwordQuiverRolls> rolls, int quiver, Vector3 p)
        => Lines(rolls, quiver).Min(l =>
        {
            var d = new Vector3(MathF.Sin(l.Angle), 0f, MathF.Cos(l.Angle));
            var v = p - l.Centre;
            return MathF.Abs(v.X * d.Z - v.Z * d.X);
        });
}
