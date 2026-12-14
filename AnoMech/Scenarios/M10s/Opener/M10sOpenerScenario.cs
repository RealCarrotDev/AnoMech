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

namespace AnoMech.Scenarios.M10s.Opener;

// Red Hot's opener: Hot Impact shared by the tanks, Alley-oop Inferno on everyone (each leaves a 5y
// fire under its target), then a three-hit Pyrotation stack on a healer, each hit leaving 6y fire.
// The fire shows 1.2 s after its hit and burns 1.2 s after that (VBM), until the section's
// raidwide. Markers from cactbot and VBM.
// UNVERIFIED: that the fire kills outright.
public sealed class M10sOpenerScenario : IScenario<M10sOpenerRolls>
{
    public string Name => "Hot Impact, Alley-oop Inferno, Pyrotation";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sOpenerAi()];

    public const float ImpactCastAt = 2.0f;
    public const float ImpactLands = 7.0f;
    public const float InfernoStarts = 9.0f;
    public const float InfernoLands = 14.0f;
    public const float PyrotationStarts = 16.0f;
    public static readonly float[] PyrotationHits = [21.2f, 23.2f, 25.2f];
    public const float FireBurnsAfter = 2.4f;
    public const float End = 28.0f;
    public const float InfernoRadius = 5f;
    public const float PyrotationRadius = 6f;

    private SimWorld world = null!;
    private Rolls<M10sOpenerRolls> rolls = null!;
    private M10sFx fx = null!;
    private SimEnemy? redHot;
    private readonly List<(Vector2 At, float Radius, float From)> fires = [];

    public void Run(SimWorld worldParam, Rolls<M10sOpenerRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        fx = new M10sFx(world);
        fires.Clear();
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sOpenerRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => redHot = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.RedHot,
            NameId: BNpcNameId.RedHot,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI),
            Statuses: [new SpawnStatus(StatusId.BrotherlyLove)])));
        world.Events.Add(ImpactCastAt, () =>
        {
            if (world.Party.Get(PartyRole.MainTank) is not { } tank || !tank.IsAlive()) return;
            M10sFx.Marker(tank, IconId.SharedTankbuster);
            redHot?.Cast(M10sActions.HotImpact, tank);
        });
        world.Events.Add(InfernoStarts, () =>
        {
            redHot?.Cast(ActionId.AlleyOopInfernoCast, animationLock: 1.1f);
            M10sFx.Marker(Alive(), IconId.FireSpread);
            foreach (var member in Alive())
                redHot?.CastFromHelper(M10sActions.AlleyOopInferno, member, at: member.Placement());
        });
        world.Events.Add(InfernoLands, () =>
        {
            foreach (var member in Alive())
                Burn(Flat(member), InfernoRadius, FireFloor.Puddle5, InfernoLands);
        });
        world.Events.Add(PyrotationStarts, () =>
        {
            redHot?.Cast(ActionId.PyrotationCast, animationLock: 1.1f);
            M10sFx.Marker(world.Party.Get(rolls.PyrotationTarget), IconId.Pyrotation);
        });
        foreach (var hit in PyrotationHits)
        {
            var at = hit;
            world.Events.Add(at, () =>
            {
                if (world.Party.Get(rolls.PyrotationTarget) is not { } healer || !healer.IsAlive()) return;
                redHot?.CastFromHelper(M10sActions.Pyrotation, healer, at: healer.Placement());
                Burn(Flat(healer), PyrotationRadius, FireFloor.Puddle6, at);
            });
        }
        for (var t = InfernoLands + FireBurnsAfter; t <= End; t += 0.25f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive().Where(m => fires.Any(f => f.From <= now && Vector2.Distance(f.At, Flat(m)) <= f.Radius)))
                    member.Die(ActionId.AlleyOopInferno, "Alley-oop Inferno and each Pyrotation hit leave fire where they land: step out of it before it burns");
            });
        }
        world.Events.Add(End, () => fx.FadeFloors());
    }

    private void Burn(Vector2 at, float radius, FireFloor floor, float hitAt)
    {
        fires.Add((at, radius, hitAt + FireBurnsAfter));
        fx.DropFloor(floor, at);
    }

    private static Vector2 Flat(SimCharacter m) => new(m.Position.X, m.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
