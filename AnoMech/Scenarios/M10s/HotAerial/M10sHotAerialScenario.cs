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
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s.HotAerial;

// Hot Aerial, in the snaking phase: from the middle, Red Hot jumps four times, two seconds apart,
// each time onto the fire-team player furthest from where he last landed (6y, with a vuln), and
// leaves fire there. Here the fire team is light party 2. Timings from cactbot r10s.
// UNVERIFIED: how soon the fire burns and that it kills.
public sealed class M10sHotAerialScenario : IScenario<M10sHotAerialRolls>
{
    public string Name => "Hot Aerial";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sHotAerialAi()];

    public const float CastAt = 1.0f;
    public static readonly float[] JumpsLand = [7.5f, 9.5f, 11.6f, 13.7f];
    public const float FireAfter = 1.0f;
    public const float FireRadius = 6f;
    public const float FireUntil = 18f;

    public static readonly PartyRole[] FireTeam = [PartyRole.OffTank, PartyRole.ShieldHealer, PartyRole.MeleeDpsB, PartyRole.CasterDps];

    private static readonly EnemyAction[] Jumps = [M10sActions.HotAerial1, M10sActions.HotAerial2, M10sActions.HotAerial3, M10sActions.HotAerial4];

    private SimWorld world = null!;
    private M10sFx fx = null!;
    private SimEnemy? redHot;

    public void Run(SimWorld worldParam, Rolls<M10sHotAerialRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        fx = new M10sFx(world);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sHotAerialRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => redHot = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.RedHot,
            NameId: BNpcNameId.RedHot,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(CastAt, () => redHot?.Cast(ActionId.HotAerialCast, animationLock: 1.1f));

        var source = Vector2.Zero;
        var fires = new List<(Vector2 At, float From)>();
        for (var jump = 0; jump < JumpsLand.Length; jump++)
        {
            var j = jump;
            world.Events.Add(JumpsLand[j], () =>
            {
                var from = source;
                var target = FireTeam.Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive())
                    .OrderByDescending(m => Vector2.Distance(new Vector2(m.Position.X, m.Position.Z), from)).FirstOrDefault();
                if (target is null) return;
                source = new Vector2(target.Position.X, target.Position.Z);
                redHot?.Cast(ActionId.HotAerialJump, target);
                redHot?.TeleportTo(new Placement(target.Position, MathF.PI));
                redHot?.CastFromHelper(Jumps[j], target);
                fx.DropFloor(FireFloor.Puddle6, target.Position);
                fires.Add((source, JumpsLand[j] + FireAfter));
            });
        }
        for (var t = JumpsLand[0] + FireAfter; t <= FireUntil; t += 0.5f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList())
                    if (fires.Any(f => f.From <= now && Vector2.Distance(f.At, new Vector2(member.Position.X, member.Position.Z)) <= FireRadius))
                        member.Die(ActionId.HotAerial1, "Hot Aerial leaves fire where it lands: get out of it, and bait the next one clear of it");
            });
        }
        world.Events.Add(FireUntil, () => fx.FadeFloors());
    }
}
