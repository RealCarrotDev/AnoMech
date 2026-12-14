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

namespace AnoMech.Scenarios.M10s.DeepBlue;

// Deep Blue alone: Sick Swell tethers him to a wall, Sickest Take-off sends him across from its
// middle (a 15-wide lane) as the swell washes everyone 10 away from that wall; then his orbs
// resolve, eight for spreads or two for healer stacks. Next, Alley-oop fires a cone at every
// player and again 2.6 s later, on the same lines (Double-dip) or between them (Reverse), and
// Deep Impact busts whoever is furthest from him, knocking them 10 back.
// UNVERIFIED: his wall position (the middle), where he stands for the Alley-oop (the centre),
// the cone widths of Reverse, that a second cone kills, and the Sick Swell wave actor standing at
// his wall (cactbot reads the wave's direction off it).
public sealed class M10sDeepBlueScenario : IScenario<M10sDeepBlueRolls>
{
    public string Name => "Deep Blue: Sick Swell, Sickest Take-off, Alley-oop and Deep Impact";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sDeepBlueAi()];

    public const float SwellCastAt = 3.9f;
    public const float TakeOffCastAt = 12.0f;
    public const float JumpAt = 16.0f;
    public const float SwellLands = 25.0f;
    public const float OrbsLand = 27.5f;
    public const float CentreAt = 28.5f;
    public const float AlleyOopCastAt = 30.2f;
    public const float ConesLand = 35.9f;
    public const float RepeatLands = 38.5f;
    public const float DeepImpactCastAt = 41.4f;
    public const float DeepImpactLands = 46.3f;

    public const float WallDistance = 20f;
    public const float SwellPush = 10f;
    public const float ImpactPush = 10f;
    public const float ReverseOffset = MathF.PI / 8f;

    private const float SwellCast = 7.0f;
    private const float AlleyOopCast = 5.0f;
    private const float CastShortfall = 0.3f;

    public static Vector3 Outward(float wall) => new(MathF.Sin(wall), 0f, -MathF.Cos(wall));

    public static Vector3 Right(float wall) => new(Outward(wall).Z, 0f, -Outward(wall).X);

    public static Vector3 FromWall(float wall, float depth, float lateral) => Outward(wall) * (WallDistance - depth) + Right(wall) * lateral;

    private static float Inward(float wall) => MathF.Atan2(-Outward(wall).X, -Outward(wall).Z);

    private SimWorld world = null!;
    private Rolls<M10sDeepBlueRolls> rolls = null!;
    private SimEnemy? deepBlue;
    private SimEnemy? swell;

    public void Run(SimWorld worldParam, Rolls<M10sDeepBlueRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sDeepBlueRolls>>)AiStrats[idx]).Run(rolls, world);

        var wall = rolls.Wall;
        var atWall = new Placement(Outward(wall) * WallDistance, Inward(wall));
        var facing = MathF.PI - rolls.Facing;

        world.Events.Add(0.00f, () => deepBlue = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.DeepBlue,
            NameId: BNpcNameId.DeepBlue,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, 0f))));
        world.Events.Add(SwellCastAt, () =>
        {
            deepBlue?.Cast(ActionId.SickSwellCast, animationLock: 1.1f);
            swell = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.SickSwell,
                Level: Level,
                EnemyList: EnemyListMode.Never,
                Placement: atWall));
            world.Tether(deepBlue, swell, TetherId.SickSwell, SwellLands - SwellCastAt);
        });
        world.Events.Add(TakeOffCastAt, () =>
        {
            deepBlue?.Cast(ActionId.SickestTakeOffCast, animationLock: 1.1f);
            deepBlue?.AddStatus(StatusId.Orbs, statusParam: rolls.Spread ? OrbParam.Spreads : OrbParam.HealerStacks);
        });
        world.Events.Add(JumpAt, () => deepBlue?.TeleportTo(atWall));
        world.Events.Add(SwellLands - SwellCast + CastShortfall, () =>
        {
            deepBlue?.CastFromHelper(M10sActions.SickSwell, at: atWall);
            deepBlue?.CastFromHelper(M10sActions.SickestTakeOff, at: atWall);
        });
        world.Events.Add(SwellLands, () =>
        {
            foreach (var member in Alive())
                member.Push(atWall.Rotation, SwellPush, 0.5f);
        });
        world.Events.Add(OrbsLand, () =>
        {
            deepBlue?.RemoveStatus(StatusId.Orbs);
            swell?.Despawn();
            if (rolls.Spread)
                foreach (var member in Alive())
                    deepBlue?.CastFromHelper(M10sActions.AwesomeSplash, member);
            else
                foreach (var role in new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer })
                    if (world.Party.Get(role) is { } healer && healer.IsAlive())
                        deepBlue?.CastFromHelper(M10sActions.AwesomeSlab, healer);
        });

        world.Events.Add(CentreAt, () => deepBlue?.TeleportTo(new Placement(Vector3.Zero, facing)));
        world.Events.Add(AlleyOopCastAt, () => deepBlue?.Cast(rolls.Reverse ? ActionId.ReverseAlleyOopCast : ActionId.AlleyOopDoubleDipCast, animationLock: 1.1f));
        var lines = new List<float>();
        world.Events.Add(ConesLand, () =>
        {
            foreach (var member in Alive())
            {
                var line = MathF.Atan2(member.Position.X, member.Position.Z);
                lines.Add(line);
                deepBlue?.CastFromHelper(rolls.Reverse ? M10sActions.ReverseAlleyOopFirst : M10sActions.AlleyOopDoubleDipFirst, at: new Placement(Vector3.Zero, line));
            }
        });
        world.Events.Add(RepeatLands, () =>
        {
            foreach (var line in lines)
            {
                if (rolls.Reverse)
                {
                    deepBlue?.CastFromHelper(M10sActions.ReverseAlleyOopRepeat, at: new Placement(Vector3.Zero, line + ReverseOffset));
                    deepBlue?.CastFromHelper(M10sActions.ReverseAlleyOopRepeat, at: new Placement(Vector3.Zero, line - ReverseOffset));
                }
                else
                    deepBlue?.CastFromHelper(M10sActions.AlleyOopDoubleDipRepeat, at: new Placement(Vector3.Zero, line));
            }
        });

        world.Events.Add(DeepImpactCastAt, () => deepBlue?.Cast(ActionId.DeepImpactCast, animationLock: 1.1f));
        world.Events.Add(DeepImpactLands, () =>
        {
            if (Alive().OrderByDescending(m => new Vector2(m.Position.X, m.Position.Z).Length()).FirstOrDefault() is not { } target) return;
            deepBlue?.Cast(M10sActions.DeepImpact, target);
            target.Push(MathF.Atan2(target.Position.X, target.Position.Z), ImpactPush, 0.5f);
        });
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
