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
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s.Cutback;

// Cutback Blaze into Pyrotation: Red Hot, dragged a little out of the fire corner, targets whoever
// is furthest from him and sets the whole arena alight except a 30° cone behind him, pointing away
// from that player. Then Pyrotation stacks three times on a healer, each hit leaving fire, to be
// stutter-stepped down the safe cone.
// UNVERIFIED: how long the party has to reach the cone and that the fire kills outright.
public sealed class M10sCutbackScenario : IScenario<M10sCutbackRolls>
{
    public string Name => "Cutback Blaze into Pyrotation";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sCutbackAi()];

    public const float CutbackCastAt = 1.9f;
    public const float CutbackLands = 6.9f;
    public const float FireBurnsFrom = CutbackLands + 3.0f;
    public const float FireBurnsUntil = 20.0f;
    public const float PyrotationCastAt = 7.3f;
    public static readonly float[] PyrotationHits = [12.5f, 14.5f, 16.5f];
    public const float PyrotationBurnsAfter = 2.4f;
    public const float PyrotationRadius = 6f;
    public const float BossOut = 5f;
    public const float SafeHalfAngle = MathF.PI / 12f;

    public static Vector3 Toward(float bearing) => new(MathF.Sin(bearing), 0f, -MathF.Cos(bearing));

    private SimWorld world = null!;
    private Rolls<M10sCutbackRolls> rolls = null!;
    private M10sFx fx = null!;
    private SimEnemy? redHot;

    public void Run(SimWorld worldParam, Rolls<M10sCutbackRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        fx = new M10sFx(world);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sCutbackRolls>>)AiStrats[idx]).Run(rolls, world);

        var boss = Toward(rolls.FireCorner) * BossOut;
        Vector2? safe = null;

        world.Events.Add(0.00f, () => redHot = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.RedHot,
            NameId: BNpcNameId.RedHot,
            Level: Level,
            Targetable: true,
            Placement: new Placement(boss, MathF.Atan2(boss.X, boss.Z)))));
        world.Events.Add(CutbackCastAt, () => redHot?.Cast(ActionId.CutbackBlazeCast, animationLock: 1.1f));
        world.Events.Add(CutbackLands, () =>
        {
            if (Alive().OrderByDescending(m => Vector3.Distance(m.Position, boss)).FirstOrDefault() is not { } target) return;
            var toward = Vector2.Normalize(new Vector2(target.Position.X - boss.X, target.Position.Z - boss.Z));
            safe = -toward;
            redHot?.CastFromHelper(M10sActions.CutbackBlaze, at: new Placement(boss, MathF.Atan2(toward.X, toward.Y)));
            fx.DropFloor(FireFloor.CutbackBlaze, boss, MathF.Atan2(toward.X, toward.Y));
        });
        for (var t = FireBurnsFrom; t <= FireBurnsUntil; t += 0.5f)
            world.Events.Add(t, () =>
            {
                if (safe is not { } away) return;
                foreach (var member in Alive())
                {
                    var off = new Vector2(member.Position.X - boss.X, member.Position.Z - boss.Z);
                    if (off.Length() > 0.5f && Vector2.Dot(Vector2.Normalize(off), away) >= MathF.Cos(SafeHalfAngle)) continue;
                    member.Die(ActionId.CutbackBlaze, "Cutback Blaze's fire covers all but the cone behind Red Hot: run through him into it");
                }
            });

        world.Events.Add(PyrotationCastAt, () =>
        {
            redHot?.Cast(ActionId.PyrotationCast, animationLock: 1.1f);
            M10sFx.Marker(world.Party.Get(rolls.PyrotationTarget), IconId.Pyrotation);
        });
        var puddles = new List<(Vector2 At, float From)>();
        foreach (var hit in PyrotationHits)
        {
            var now = hit;
            world.Events.Add(hit, () =>
            {
                if (world.Party.Get(rolls.PyrotationTarget) is not { } healer || !healer.IsAlive()) return;
                redHot?.CastFromHelper(M10sActions.Pyrotation, healer, at: healer.Placement());
                var spot = new Vector2(healer.Position.X, healer.Position.Z);
                puddles.Add((spot, now + PyrotationBurnsAfter));
                fx.DropFloor(FireFloor.Puddle6, spot);
            });
        }
        for (var t = PyrotationHits[0] + PyrotationBurnsAfter; t <= FireBurnsUntil; t += 0.25f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive().Where(m => puddles.Any(p => p.From <= now && Vector2.Distance(p.At, new Vector2(m.Position.X, m.Position.Z)) <= PyrotationRadius)))
                    member.Die(ActionId.Pyrotation, "each Pyrotation hit leaves fire where it landed: step out together before it burns");
            });
        }
        world.Events.Add(FireBurnsUntil, () => fx.FadeFloors());
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
