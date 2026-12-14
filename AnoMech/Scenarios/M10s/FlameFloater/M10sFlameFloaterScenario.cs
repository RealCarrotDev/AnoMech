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

namespace AnoMech.Scenarios.M10s.FlameFloater;

// Flame Floater: Red Hot jumps to an edge and marks four players First to Fourth in Line, then dashes at
// each in turn from where the last dash ended: a 60-long, 8-wide line that hurts anyone else in it and
// leaves fire along its whole length 1.2s later. The marked player has to be well away from where he
// starts (proximity damage).
// Timings from one logged pull. UNVERIFIED: the 12-yalm proximity cut-off and the fire lasting through
// the scenario.
public sealed class M10sFlameFloaterScenario : IScenario<M10sFlameFloaterRolls>
{
    public string Name => "Flame Floater";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sFlameFloaterAi()];

    public static readonly float[] Dashes = [8.35f, 11.56f, 14.90f, 18.07f];
    public const float FireDelay = 1.2f;
    public const float LineHalfWidth = 4f;
    public const float LineLength = 60f;
    public const float ProximityCutoff = 12f;
    public static readonly Vector2 EastStart = new(20f, 0f);

    public static Vector2 Turn(Vector2 eastFrame, int edge)
    {
        var v = eastFrame;
        for (var i = 0; i < edge; i++)
            v = new Vector2(v.Y, -v.X);
        return v;
    }

    private SimWorld world = null!;
    private M10sFx fx = null!;
    private SimEnemy? redHot;
    private readonly List<SimTether> tethers = [];

    private static readonly ushort[] InLineStatus = [StatusId.FirstInLine, StatusId.SecondInLine, StatusId.ThirdInLine, StatusId.FourthInLine];
    public const float InLineFirstAt = 0.95f;
    public const float InLineEvery = 2.0f;
    private readonly List<(Vector2 Origin, Vector2 Dir, float From)> fires = [];

    public void Run(SimWorld worldParam, Rolls<M10sFlameFloaterRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        fx = new M10sFx(world);
        tethers.Clear();
        fires.Clear();
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sFlameFloaterRolls>>)AiStrats[idx]).Run(rolls, world);

        var start = Turn(EastStart, rolls.Edge);
        var origin = start;
        world.Events.Add(0.00f, () => redHot = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.RedHot,
            NameId: BNpcNameId.RedHot,
            Level: Level,
            Targetable: true,
            Placement: new Placement(new Vector3(start.X, 0f, start.Y), MathF.Atan2(-start.X, -start.Y)))));
        world.Events.Add(1.00f, () =>
        {
            redHot?.Cast(ActionId.FlameFloaterCast, animationLock: 1.1f);
            redHot?.AddStatus(StatusId.DirectionalDisregard);
        });
        for (var k = 0; k < InLineStatus.Length; k++)
        {
            var order = k;
            world.Events.Add(InLineFirstAt + InLineEvery * order, () =>
            {
                if (world.Party.Get(rolls.Targets[order]) is not { } target || !target.IsAlive()) return;
                target.AddStatus(InLineStatus[order]);
                SimCharacter? from = order == 0 ? redHot : world.Party.Get(rolls.Targets[order - 1]);
                tethers.Add(world.Tether(from, target, TetherId.FlameFloaterLong));
            });
        }
        for (var k = 0; k < Dashes.Length; k++)
        {
            var order = k;
            world.Events.Add(Dashes[k], () =>
            {
                if (world.Party.Get(rolls.Targets[order]) is not { } target || !target.IsAlive()) return;
                var to = Flat(target);
                var dir = Vector2.Normalize(to - origin);
                var facing = MathF.Atan2(dir.X, dir.Y);
                redHot?.CastFromHelper(M10sActions.FlameFloaterDash with { ActionId = ActionId.FlameFloater1 + (uint)order },
                    at: new Placement(new Vector3(origin.X, 0f, origin.Y), facing));
                redHot?.TeleportTo(new Placement(new Vector3(to.X, 0f, to.Y), facing));
                target.RemoveStatus(InLineStatus[order]);
                target.AddStatus(StatusId.FireResistanceDownII, 4f);
                if (order < tethers.Count) tethers[order].Despawn();
                fx.DropFloor(FireFloor.Line, new Vector3(origin.X, 0f, origin.Y), facing);
                if (Vector2.Distance(to, origin) < ProximityCutoff)
                    target.Die(ActionId.FlameFloater1, "Flame Floater hits harder the closer you are to where Red Hot starts the dash: stretch the tether");
                foreach (var other in Alive().Where(m => m != target && InLine(Flat(m), origin, dir)))
                    other.Die(ActionId.FlameFloater1, "only the marked player may stand in Red Hot's dash line");
                fires.Add((origin, dir, Dashes[order] + FireDelay));
                origin = to;
            });
        }
        for (var t = Dashes[0] + 0.5f; t < Dashes[^1] + 3f; t += 0.25f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive().Where(m => fires.Any(f => f.From <= now && InLine(Flat(m), f.Origin, f.Dir))))
                    member.Die(ActionId.FlameFloater1, "Flame Floater leaves fire along each dash: step out of it straight after yours");
            });
        }
        world.Events.Add(Dashes[^1] + 3f, () => fx.FadeFloors());
    }

    private static bool InLine(Vector2 p, Vector2 origin, Vector2 dir)
    {
        var d = p - origin;
        var along = Vector2.Dot(d, dir);
        return along >= 0f && along <= LineLength && MathF.Abs(dir.X * d.Y - dir.Y * d.X) <= LineHalfWidth + 0.5f;
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();

    private static Vector2 Flat(SimCharacter m) => new(m.Position.X, m.Position.Z);
}
