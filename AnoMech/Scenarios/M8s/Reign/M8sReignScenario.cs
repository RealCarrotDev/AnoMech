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
using static AnoMech.Scenarios.M8s.M8sConstants;

namespace AnoMech.Scenarios.M8s.Reign;

// Eminent / Revolutionary Reign: the middle and the three wolf heads erupt, Howling Blade dashes from
// the glowing head across the arena and lands past the middle, then cleaves back toward the head
// (Eminent) or bursts around itself (Revolutionary). Reign's End then hits the two players nearest it
// and Sovereign Scar a light party each.
public sealed class M8sReignScenario : IScenario<M8sReignRolls>
{
    public string Name => "Eminent / Revolutionary Reign";
    public IPhase Phase => M8sZone.HowlingBlade;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M8sReignAi()];

    public const float PuddlesDone = 9.0f;
    public const float DashLands = 11.52f;
    public const float FinisherLands = 14.61f;

    private SimWorld world = null!;
    private Rolls<M8sReignRolls> rolls = null!;
    private SimEnemy? blade;

    public static Vector3 AtBearing(float bearing, float radius) => new(MathF.Sin(bearing) * radius, 0f, -MathF.Cos(bearing) * radius);

    public void Run(SimWorld worldParam, Rolls<M8sReignRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M8sReignRolls>>)AiStrats[idx]).Run(rolls, world);

        var kind = rolls.Kind;
        var head = rolls.HeadBearing;
        var headAt = AtBearing(head, WolfHeadRadius);
        var landing = AtBearing(head, -kind.LandingRadius);

        world.Events.Add(0.00f, SpawnBlade);
        world.Events.Add(2.00f, () =>
        {
            blade?.Cast(kind.BossCast, animationLock: 1.1f);
            Puddle(M8sActions.CentrePuddle, Vector3.Zero);
            Puddle(M8sActions.HeadPuddleA, AtBearing(head + 2f * MathF.PI / 3f, WolfHeadRadius));
            Puddle(M8sActions.HeadPuddleB, AtBearing(head - 2f * MathF.PI / 3f, WolfHeadRadius));
            Puddle(kind.HeadPuddle, headAt);
        });
        world.Events.Add(10.02f, () =>
        {
            blade?.Cast(kind.Leap, animationLock: 0.7f);
            blade?.CastFromHelper(kind.Dash, at: new Placement(headAt, -head));
        });
        world.Events.Add(11.00f, () => blade?.TeleportTo(new Placement(headAt, -head)));
        world.Events.Add(13.09f, () =>
        {
            blade?.Cast(kind.Land, animationLock: 1.0f);
            blade?.CastFromHelper(kind.Finisher, at: new Placement(landing, MathF.PI - head));
        });
        world.Events.Add(14.07f, () => blade?.TeleportTo(new Placement(landing, MathF.PI - head)));
        world.Events.Add(FinisherLands, () => Cleaves(landing));
    }

    private void SpawnBlade()
    {
        blade = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HowlingBlade,
            NameId: BNpcNameId.HowlingBlade,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, 0f)));
    }

    private void Puddle(EnemyAction action, Vector3 at) => blade?.CastFromHelper(action, at: new Placement(at, 0f));

    private void Cleaves(Vector3 from)
    {
        var alive = Enum.GetValues<PartyRole>()
            .Select(world.Party.Get)
            .OfType<SimCharacter>()
            .Where(m => m.IsAlive())
            .ToList();
        foreach (var target in alive.OrderBy(m => Vector3.DistanceSquared(m.Position, from)).Take(2).ToList())
            ConeAt(M8sActions.ReignsEnd, from, target);
        foreach (var healer in new[] { PartyRole.ShieldHealer, PartyRole.RegenHealer }.Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList())
            ConeAt(M8sActions.SovereignScar, from, healer);
    }

    private void ConeAt(EnemyAction action, Vector3 from, SimCharacter target)
    {
        var d = target.Position - from;
        blade?.CastFromHelper(action, target, at: new Placement(from, MathF.Atan2(d.X, d.Z)));
    }
}
