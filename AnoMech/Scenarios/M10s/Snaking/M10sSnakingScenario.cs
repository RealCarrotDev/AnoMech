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

namespace AnoMech.Scenarios.M10s.Snaking;

// Snaking 1, opening: from the middle Red Hot gives Firesnaking and Deep Blue Watersnaking to their
// four closest (or furthest) players; from then on each boss's attacks only go for his own team.
// Deep Blue jumps to the west wall and Red Hot near the east: Alley-oop Inferno drops 5y fire on the
// fire team, while Deep Blue's Alley-oop cones go only at the water team, who aim them north and
// south, clear of the fire team, then take the middle before the repeat. Hot Impact then lands on
// the fire team's tank and is shared by both tanks. Timings and boss spots from a logged pull.
// UNVERIFIED: that the spots are always these, and that standing in the fire kills.
public sealed class M10sSnakingScenario : IScenario<M10sSnakingRolls>
{
    public string Name => "Snaking 1: debuffs, Alley-oop Inferno and Alley-oop, Hot Impact";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sSnakingAi()];

    public static readonly Vector2 RedHotMiddle = new(5f, 0f);
    public static readonly Vector2 DeepBlueMiddle = new(-5f, 0f);
    public static readonly Vector2 RedHotEast = new(10f, 0f);
    public static readonly Vector2 DeepBlueWest = new(-20f, -10f);

    public const float SnakingCastAt = 1.0f;
    public const float DebuffsAt = 6.0f;
    public const float JumpAt = 11.2f;
    public const float AlleyOopCastAt = 13.5f;
    public const float InfernoLands = 18.6f;
    public const float ConesLand = 19.14f;
    public const float RepeatLands = 21.72f;
    public const float HotImpactCastAt = 25.06f;
    public const float HotImpactLands = 30.05f;
    public const float End = 31f;

    public const float FireAfter = 1.2f;
    public const float FireRadius = 5f;
    public const float ReverseOffset = MathF.PI / 8f;

    private const float InfernoCast = 4.4f;

    private SimWorld world = null!;
    private Rolls<M10sSnakingRolls> rolls = null!;
    private M10sFx fx = null!;
    private SimEnemy? redHot;
    private SimEnemy? deepBlue;

    public void Run(SimWorld worldParam, Rolls<M10sSnakingRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        fx = new M10sFx(world);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sSnakingRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            redHot = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.RedHot,
                NameId: BNpcNameId.RedHot,
                Level: Level,
                Targetable: true,
                Placement: new Placement(At(RedHotMiddle), MathF.PI)));
            deepBlue = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.DeepBlue,
                NameId: BNpcNameId.DeepBlue,
                Level: Level,
                Targetable: true,
                Placement: new Placement(At(DeepBlueMiddle), MathF.PI)));
        });
        world.Events.Add(SnakingCastAt, () =>
        {
            redHot?.Cast(ActionId.FiresnakingCast, animationLock: 1.1f);
            deepBlue?.Cast(ActionId.WatersnakingCast, animationLock: 1.1f);
        });
        world.Events.Add(DebuffsAt, () =>
        {
            Mark(RedHotMiddle, StatusId.Firesnaking);
            Mark(DeepBlueMiddle, StatusId.Watersnaking);
        });
        world.Events.Add(JumpAt, () =>
        {
            M10sFx.Jump(world, redHot, new Placement(At(RedHotEast), -MathF.PI / 2f));
            M10sFx.Jump(world, deepBlue, new Placement(At(DeepBlueWest), MathF.PI / 2f));
        });
        world.Events.Add(AlleyOopCastAt, () =>
        {
            redHot?.Cast(ActionId.AlleyOopInfernoCast, animationLock: 1.1f);
            deepBlue?.Cast(rolls.Reverse ? ActionId.ReverseAlleyOopCast : ActionId.AlleyOopDoubleDipCast, animationLock: 1.1f);
        });

        world.Events.Add(InfernoLands - InfernoCast, () =>
        {
            M10sFx.Marker(Team(StatusId.Firesnaking), IconId.FireSpread);
            foreach (var member in Team(StatusId.Firesnaking))
                redHot?.CastFromHelper(M10sActions.AlleyOopInferno, member);
        });
        var fires = new List<Vector2>();
        world.Events.Add(InfernoLands, () =>
        {
            foreach (var member in Team(StatusId.Firesnaking))
            {
                fires.Add(Flat(member));
                fx.DropFloor(FireFloor.Puddle5, Flat(member));
            }
        });
        for (var t = InfernoLands + FireAfter; t <= End; t += 0.25f)
            world.Events.Add(t, () =>
            {
                foreach (var member in Alive())
                    if (fires.Any(f => Vector2.Distance(f, Flat(member)) <= FireRadius))
                        member.Die(ActionId.AlleyOopInferno, "Alley-oop Inferno leaves fire under each fire-team player: drop it in the box by the east wall and step out");
            });

        var lines = new List<float>();
        var origin = new Placement(At(DeepBlueWest), MathF.PI / 2f);
        world.Events.Add(ConesLand, () =>
        {
            foreach (var member in Team(StatusId.Watersnaking))
            {
                var to = Flat(member) - DeepBlueWest;
                var line = MathF.Atan2(to.X, to.Y);
                lines.Add(line);
                deepBlue?.CastFromHelper(rolls.Reverse ? M10sActions.ReverseAlleyOopFirst : M10sActions.AlleyOopDoubleDipFirst, at: origin with { Rotation = line });
            }
        });
        world.Events.Add(RepeatLands, () =>
        {
            foreach (var line in lines)
            {
                if (rolls.Reverse)
                {
                    deepBlue?.CastFromHelper(M10sActions.ReverseAlleyOopRepeat, at: origin with { Rotation = line + ReverseOffset });
                    deepBlue?.CastFromHelper(M10sActions.ReverseAlleyOopRepeat, at: origin with { Rotation = line - ReverseOffset });
                }
                else
                    deepBlue?.CastFromHelper(M10sActions.AlleyOopDoubleDipRepeat, at: origin with { Rotation = line });
            }
        });

        world.Events.Add(HotImpactCastAt, () =>
        {
            var fireTeam = Team(StatusId.Firesnaking);
            var tank = new[] { PartyRole.MainTank, PartyRole.OffTank }.Select(world.Party.Get).OfType<SimCharacter>().FirstOrDefault(fireTeam.Contains);
            if ((tank ?? fireTeam.FirstOrDefault()) is not { } target) return;
            M10sFx.Marker(target, IconId.SharedTankbuster);
            redHot?.Cast(M10sActions.HotImpact2, target);
        });
    }

    private void Mark(Vector2 boss, ushort status)
    {
        var order = Alive().OrderBy(m => Vector2.Distance(Flat(m), boss)).ToList();
        foreach (var member in rolls.Closest ? order.Take(4) : order.AsEnumerable().Reverse().Take(4))
            member.AddStatus(status, 60f);
    }

    private static Vector3 At(Vector2 p) => new(p.X, 0f, p.Y);

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Team(ushort status) => Alive().Where(m => m.HasStatus(status)).ToList();

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
