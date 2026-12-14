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

namespace AnoMech.Scenarios.M10s.ArenaSplit;

// Arena split: from the north wall Red Hot's Flame Floater burns an 8-wide line down the middle
// for the rest of the phase. From the centre he drops Alley-oop Inferno on all eight (5y, fire
// left behind), then Deep Blue, at one side, fires Alley-oop at everyone. Any fire a cone touches
// turns to steam and bursts 9y 4.6 s later: each Inferno puddle once, the dividing line where
// each cone crosses it. Freaky Pyrotation then stacks on four of one role, in pairs, leaving
// fire; Sickest Take-off runs down a lane as Sick Swell pushes 10 (knockback immunity stops it),
// Awesome Slab stacks the light parties on the healers, and the wave sets off all the fire.
// Timings, boss spots and the steam from a logged pull.
// UNVERIFIED: that steam and fire kill outright, and that the take-off lane spans the arena.
public sealed class M10sArenaSplitScenario : IScenario<M10sArenaSplitRolls>
{
    public string Name => "Arena split: Flame Floater, Alley-oop, Freaky Pyrotation, Sickest Take-off";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sArenaSplitAi()];

    public const float SwellCastAt = 0.0f;
    public const float FloaterCastAt = 1.0f;
    public const float SplitLands = 6.21f;
    public const float RedCentreAt = 9.19f;
    public const float InfernoCastAt = 10.3f;
    public const float BlueSideAt = 13.0f;
    public const float InfernoLands = 15.3f;
    public const float AlleyOopCastAt = 15.21f;
    public const float ConesLand = 20.82f;
    public const float RepeatLands = 23.40f;
    public const float SteamAfter = 4.59f;
    public const float FreakyCastAt = 23.22f;
    public const float TakeOffCastAt = 23.40f;
    public const float BlueWallAt = 27.37f;
    public const float FreakyLands = 28.40f;
    public const float SwellLands = 36.46f;
    public const float SlabLands = 39.05f;
    public const float FinalSteam = 40.74f;
    public const float End = 41.5f;

    public const float BlueX = 12f;
    public const float SplitHalfWidth = 4f;
    public const float FireAfter = 1.2f;
    public const float InfernoRadius = 5f;
    public const float FreakyRadius = 6f;
    public const float SteamRadius = 9f;
    public const float ConeLength = 60f;
    public const float LaneHalfWidth = 7.5f;
    public const float SwellPush = 10f;
    public const float HalfWidth = 20f;

    private const float InfernoCast = 4.4f;
    private const float SwellCast = 6.4f;
    private static readonly float FirstHalfAngle = MathF.PI / 12f;
    private static readonly float RepeatHalfAngle = MathF.PI / 24f;
    private static readonly float ReverseOffset = MathF.PI / 8f;
    private static readonly ushort[] KnockbackImmunity = [160, 1209, 2663];

    public static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
    public static readonly PartyRole[] Supports = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer];

    private SimWorld world = null!;
    private Rolls<M10sArenaSplitRolls> rolls = null!;
    private SimEnemy? redHot;
    private SimEnemy? deepBlue;
    private SimEnemy? swell;
    private M10sFx fx = null!;

    public void Run(SimWorld worldParam, Rolls<M10sArenaSplitRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        fx = new M10sFx(world);
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sArenaSplitRolls>>)AiStrats[idx]).Run(rolls, world);

        var blue = new Vector2(rolls.BlueEast ? BlueX : -BlueX, 0f);
        var swellX = rolls.SwellEast ? HalfWidth : -HalfWidth;

        world.Events.Add(0.00f, () =>
        {
            redHot = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.RedHot,
                NameId: BNpcNameId.RedHot,
                Level: Level,
                Targetable: true,
                Placement: new Placement(new Vector3(0f, 0f, -HalfWidth), 0f)));
            deepBlue = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.DeepBlue,
                NameId: BNpcNameId.DeepBlue,
                Level: Level,
                Targetable: true,
                Placement: new Placement(new Vector3(-3f, 0f, 10f), MathF.PI)));
        });
        world.Events.Add(SwellCastAt, () => deepBlue?.Cast(ActionId.SickSwellCast, animationLock: 1.1f));
        world.Events.Add(BlueWallAt, () =>
        {
            var at = new Vector3(rolls.SwellEast ? HalfWidth : -HalfWidth, 0f, rolls.Lane);
            swell = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.SickSwell,
                Level: Level,
                EnemyList: EnemyListMode.Never,
                Placement: new Placement(at, MathF.Atan2(-at.X, 0f))));
            world.Tether(deepBlue, swell, TetherId.SickSwell, SwellLands - BlueWallAt);
        });
        world.Events.Add(FloaterCastAt, () => redHot?.Cast(ActionId.FlameFloaterSplitCast, animationLock: 1.1f));
        world.Events.Add(SplitLands, () =>
        {
            redHot?.CastFromHelper(M10sActions.FlameFloaterSplit, at: new Placement(new Vector3(0f, 0f, -HalfWidth), 0f));
            fx.DropFloor(FireFloor.Line, new Vector3(0f, 0f, -HalfWidth), 0f);
            foreach (var member in Alive().Where(m => MathF.Abs(m.Position.X) <= SplitHalfWidth))
                member.Die(ActionId.FlameFloaterSplit, "Flame Floater burns down the middle: light party 1 west, light party 2 east");
        });
        world.Events.Add(RedCentreAt, () => M10sFx.Jump(world, redHot, new Placement(Vector3.Zero, 0f)));
        world.Events.Add(InfernoCastAt, () => redHot?.Cast(ActionId.AlleyOopInfernoCast, animationLock: 1.1f));
        world.Events.Add(InfernoLands - InfernoCast, () =>
        {
            M10sFx.Marker(Alive(), IconId.FireSpread);
            foreach (var member in Alive())
                redHot?.CastFromHelper(M10sActions.AlleyOopInferno, member);
        });
        world.Events.Add(BlueSideAt, () => M10sFx.Jump(world, deepBlue, Facing(blue, Vector2.Zero)));

        var infernoFire = new List<Vector2>();
        var freakyFire = new List<Vector2>();
        world.Events.Add(InfernoLands, () =>
        {
            foreach (var member in Alive())
            {
                infernoFire.Add(Flat(member));
                fx.DropFloor(FireFloor.Puddle5, Flat(member));
            }
        });
        for (var t = SplitLands + FireAfter; t <= End; t += 0.25f)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive())
                {
                    var at = Flat(member);
                    if (MathF.Abs(at.X) <= SplitHalfWidth)
                        member.Die(ActionId.FlameFloaterSplit, "the line Flame Floater burned stays on fire: never cross the middle");
                    else if (now >= InfernoLands + FireAfter && infernoFire.Any(f => Vector2.Distance(f, at) <= InfernoRadius))
                        member.Die(ActionId.AlleyOopInferno, "Alley-oop Inferno leaves fire under everyone: drop it against the wall with your role partner and step out");
                    else if (now >= FreakyLands + FireAfter && freakyFire.Any(f => Vector2.Distance(f, at) <= FreakyRadius))
                        member.Die(ActionId.FreakyPyrotation, "Freaky Pyrotation leaves fire where each pair stacked: step out together");
                }
            });
        }

        var triggered = new HashSet<int>();
        var firstSteam = new List<Vector2>();
        var repeatSteam = new List<Vector2>();
        var lines = new List<float>();
        world.Events.Add(AlleyOopCastAt, () => deepBlue?.Cast(rolls.Reverse ? ActionId.ReverseAlleyOopCast : ActionId.AlleyOopDoubleDipCast, animationLock: 1.1f));
        world.Events.Add(ConesLand, () =>
        {
            foreach (var member in Alive())
            {
                var to = Flat(member) - blue;
                var line = MathF.Atan2(to.X, to.Y);
                lines.Add(line);
                deepBlue?.CastFromHelper(rolls.Reverse ? M10sActions.ReverseAlleyOopFirst : M10sActions.AlleyOopDoubleDipFirst, at: Facing(blue, line));
                Steam(blue, line, FirstHalfAngle, infernoFire, triggered, firstSteam);
            }
            foreach (var point in firstSteam) fx.Steam(point, SteamAfter);
        });
        world.Events.Add(RepeatLands, () =>
        {
            foreach (var line in lines)
            {
                if (rolls.Reverse)
                    foreach (var turned in new[] { line + ReverseOffset, line - ReverseOffset })
                    {
                        deepBlue?.CastFromHelper(M10sActions.ReverseAlleyOopRepeat, at: Facing(blue, turned));
                        Steam(blue, turned, RepeatHalfAngle, infernoFire, triggered, repeatSteam);
                    }
                else
                {
                    deepBlue?.CastFromHelper(M10sActions.AlleyOopDoubleDipRepeat, at: Facing(blue, line));
                    Steam(blue, line, FirstHalfAngle, infernoFire, triggered, repeatSteam);
                }
            }
            foreach (var point in repeatSteam) fx.Steam(point, SteamAfter);
        });
        world.Events.Add(ConesLand + SteamAfter, () => Burst(firstSteam));
        world.Events.Add(RepeatLands + SteamAfter, () => Burst(repeatSteam));

        world.Events.Add(FreakyCastAt, () =>
        {
            redHot?.Cast(ActionId.FreakyPyrotationCast, animationLock: 1.1f);
            M10sFx.Marker((rolls.FreakyOnDps ? Dps : Supports).Select(world.Party.Get).OfType<SimCharacter>(), IconId.FreakyPyrotation);
        });
        world.Events.Add(TakeOffCastAt, () =>
        {
            deepBlue?.Cast(ActionId.SickestTakeOffCast, animationLock: 1.1f);
            deepBlue?.AddStatus(StatusId.Orbs, statusParam: OrbParam.HealerStacks);
        });
        world.Events.Add(FreakyLands, () =>
        {
            foreach (var member in (rolls.FreakyOnDps ? Dps : Supports).Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()))
            {
                freakyFire.Add(Flat(member));
                fx.DropFloor(FireFloor.Puddle6, Flat(member));
                redHot?.CastFromHelper(M10sActions.FreakyPyrotation, member);
            }
        });

        var wall = new Vector2(swellX, rolls.Lane);
        var inward = MathF.Atan2(-swellX, 0f);
        world.Events.Add(BlueWallAt, () => deepBlue?.TeleportTo(new Placement(new Vector3(wall.X, 0f, wall.Y), inward)));
        world.Events.Add(SwellLands - SwellCast, () =>
        {
            deepBlue?.CastFromHelper(M10sActions.SickSwell, at: new Placement(new Vector3(wall.X, 0f, wall.Y), inward));
            deepBlue?.CastFromHelper(M10sActions.SickestTakeOff, at: new Placement(new Vector3(wall.X, 0f, wall.Y), inward));
        });
        world.Events.Add(SwellLands, () =>
        {
            swell?.Despawn();
            foreach (var member in Alive())
            {
                if (MathF.Abs(member.Position.Z - rolls.Lane) <= LaneHalfWidth)
                    member.Die(ActionId.SickestTakeOff, "Sickest Take-off runs down Deep Blue's lane: see which lane he surfs from and leave it");
                else if (!KnockbackImmunity.Any(member.HasStatus))
                    member.Push(inward, SwellPush, 0.5f);
            }
        });
        world.Events.Add(SlabLands, () =>
        {
            deepBlue?.RemoveStatus(StatusId.Orbs);
            foreach (var role in new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer })
                if (world.Party.Get(role) is { } healer && healer.IsAlive())
                    deepBlue?.CastFromHelper(M10sActions.AwesomeSlab, healer);
        });
        world.Events.Add(FinalSteam - M10sFx.SteamBurstCast, () =>
        {
            foreach (var point in FinalSteamPoints()) fx.Steam(point, M10sFx.SteamBurstCast);
        });
        world.Events.Add(FinalSteam, () =>
        {
            Burst(FinalSteamPoints());
            fx.FadeFloors();
        });

        List<Vector2> FinalSteamPoints() => [.. infernoFire, .. freakyFire, Vector2.Zero, new Vector2(0f, rolls.Lane)];
        world.Events.Add(SplitLands, () => world.EnforceArenaBoundary(new AnoMech.Core.Map.RectArena(-HalfWidth, HalfWidth, -HalfWidth, HalfWidth), "Went past the arena's edge."));
    }

    private static void Steam(Vector2 apex, float rotation, float halfAngle, List<Vector2> fire, HashSet<int> triggered, List<Vector2> into)
    {
        var axis = new Vector2(MathF.Sin(rotation), MathF.Cos(rotation));
        for (var i = 0; i < fire.Count; i++)
        {
            var to = fire[i] - apex;
            var dist = to.Length();
            if (triggered.Contains(i) || dist > ConeLength + InfernoRadius) continue;
            var off = MathF.Acos(Math.Clamp(Vector2.Dot(to / dist, axis), -1f, 1f));
            if (off <= halfAngle + MathF.Asin(MathF.Min(1f, InfernoRadius / dist)))
            {
                triggered.Add(i);
                into.Add(fire[i]);
            }
        }
        if (axis.X * apex.X < 0f)
        {
            var t = -apex.X / axis.X;
            var z = apex.Y + t * axis.Y;
            if (t <= ConeLength && MathF.Abs(z) <= HalfWidth)
                into.Add(new Vector2(0f, z));
        }
    }

    private void Burst(IEnumerable<Vector2> points)
    {
        foreach (var point in points.ToList())
        {
            foreach (var member in Alive().Where(m => Vector2.Distance(Flat(m), point) <= SteamRadius))
                member.Die(ActionId.SteamBurst, "Deep Blue's water turns any fire it touches to steam, bursting 9 around it a few seconds later: get well clear of the fire his attacks crossed");
        }
    }

    private static Placement Facing(Vector2 from, Vector2 to) =>
        new(new Vector3(from.X, 0f, from.Y), MathF.Atan2(to.X - from.X, to.Y - from.Y));

    private static Placement Facing(Vector2 from, float rotation) => new(new Vector3(from.X, 0f, from.Y), rotation);

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
