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
using static AnoMech.Scenarios.M12s.M12sConstants;

namespace AnoMech.Scenarios.M12s.Replication1;

// Lindwurm II, Replication 1. Four clones stand 14 out at the cardinals: two opposite ones fire 30° cones
// both ways along their line (Winged Scourge), one drops Top-tier Slam (a 5y stack for its nearest player
// and one partner, leaving a fire vulnerability) and the last Mighty Magic (5y on its two nearest, leaving a
// dark vulnerability). Lindwurm then Snaking Kicks the half facing a random player. Each clone splits: one
// copy jumps 45° on to 7 out, the other to the far side 14 out, so the cones line one diagonal and fire and
// dark alternate along the other. They all go again, and a second hit of the same element kills.
// Timings and positions from FFLogs vD268VxTrPX9dFKf fight 12 (Winged Scourge north/south, slam west).
// UNVERIFIED: that the cones always run along the line their clones stand on.
public sealed class M12sReplication1Scenario : IScenario<M12sReplication1Rolls>
{
    public string Name => "Lindwurm II: Replication 1";
    public IPhase Phase => M12sZone.LindwurmII;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sReplication1Ai()];

    public static readonly Vector2[] FirstWinged = [new(0f, -14f), new(0f, 14f)];
    public static readonly Vector2 FirstFire = new(-14f, 0f), FirstDark = new(14f, 0f);
    public static readonly Vector2[] SecondWinged = [new(5f, -5f), new(-5f, 5f), new(9.9f, -9.9f), new(-9.9f, 9.9f)];
    public static readonly Vector2[] SecondFire = [new(-5f, -5f), new(9.9f, 9.9f)];
    public static readonly Vector2[] SecondDark = [new(5f, 5f), new(-9.9f, -9.9f)];
    public static readonly Vector2 ConeAxis = new(0f, 1f);

    public const float ReplicationAt = 0f;
    public const float FirstCastAt = 11.39f;
    public const float FirstFireLands = 14.63f, FirstConesLand = 15.34f, FirstDarkLands = 15.70f;
    public const float KickLands = 20.32f;
    public const float DashAt = 28.72f;
    public const float SecondCastAt = 32.85f;
    public const float SecondFireLands = 36.10f, SecondConesLand = 36.86f, SecondDarkLands = 37.17f;

    public static readonly float ConeHalfAngle = MathF.PI / 12f;
    public const float ConeLength = 50f;
    private const float KickCast = 5.0f, CastShortfall = 0.3f;

    public static Vector2 Place(Rolls<M12sReplication1Rolls> rolls, Vector2 canonical)
    {
        var p = rolls.Mirrored ? new Vector2(-canonical.X, canonical.Y) : canonical;
        for (var i = 0; i < rolls.Turn; i++) p = new Vector2(-p.Y, p.X);
        return p;
    }

    private SimWorld world = null!;
    private Rolls<M12sReplication1Rolls> rolls = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sReplication1Rolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sReplication1Rolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LindwurmII, NameId: BNpcNameId.LindwurmII, Level: Level, Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(ReplicationAt, () => lindwurm?.Cast(ActionId.Replication, animationLock: 1.1f));

        Set(FirstCastAt, FirstFireLands, FirstConesLand, FirstDarkLands, FirstWinged, [FirstFire], [FirstDark]);

        world.Events.Add(KickLands - KickCast + CastShortfall, () =>
        {
            if (world.Party.Get(rolls.KickTarget) is not { } target || !target.IsAlive()) return;
            var facing = MathF.Atan2(target.Position.X, target.Position.Z);
            lindwurm?.TeleportTo(new Placement(Vector3.Zero, facing));
            lindwurm?.CastFromHelper(M12sActions.SnakingKick, at: new Placement(Vector3.Zero, facing));
        });
        world.Events.Add(DashAt, () =>
        {
            foreach (var at in SecondWinged.Concat(SecondFire).Concat(SecondDark))
                lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.CloneDash), at: Spot(at));
        });

        Set(SecondCastAt, SecondFireLands, SecondConesLand, SecondDarkLands, SecondWinged, SecondFire, SecondDark);
    }

    private void Set(float castAt, float fireAt, float conesAt, float darkAt, Vector2[] winged, Vector2[] fires, Vector2[] darks)
    {
        world.Events.Add(castAt, () =>
        {
            foreach (var at in winged) lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.WingedScourgeVertical), at: Spot(at));
            foreach (var at in fires) lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.TopTierSlamCast), at: Spot(at));
            foreach (var at in darks) lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.MightyMagicCast), at: Spot(at));
        });
        world.Events.Add(fireAt, () =>
        {
            foreach (var at in fires)
            {
                var clone = Place(rolls, at);
                if (Alive().OrderBy(m => Vector2.Distance(Flat(m), clone)).FirstOrDefault() is not { } target) continue;
                lindwurm?.CastFromHelper(M12sActions.TopTierSlam, target);
                foreach (var hit in Alive().Where(m => Vector2.Distance(Flat(m), Flat(target)) <= 5f && m.HasStatus(StatusId.FireResistanceDown)).ToList())
                    hit.Die(ActionId.TopTierSlam, "a second Top-tier Slam on a fire vulnerability kills: whoever took fire takes dark next");
                foreach (var hit in Alive().Where(m => Vector2.Distance(Flat(m), Flat(target)) <= 5f))
                    hit.AddStatus(StatusId.FireResistanceDown, 60f);
            }
        });
        world.Events.Add(conesAt, () =>
        {
            var axis = Place(rolls, ConeAxis);
            foreach (var at in winged)
            {
                var source = Place(rolls, at);
                foreach (var dir in new[] { axis, -axis })
                {
                    lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.WingedScourge), at: new Placement(new Vector3(source.X, 0f, source.Y), MathF.Atan2(dir.X, dir.Y)));
                    foreach (var member in Alive())
                    {
                        var off = Flat(member) - source;
                        var len = off.Length();
                        if (len > 0.01f && len <= ConeLength && Vector2.Dot(off / len, dir) >= MathF.Cos(ConeHalfAngle))
                            member.Die(ActionId.WingedScourge, "Winged Scourge: those clones fire thin cones both ways along their line: stay off those lines");
                    }
                }
            }
        });
        world.Events.Add(darkAt, () =>
        {
            foreach (var at in darks)
            {
                var clone = Place(rolls, at);
                foreach (var target in Alive().OrderBy(m => Vector2.Distance(Flat(m), clone)).Take(2).ToList())
                {
                    lindwurm?.CastFromHelper(M12sActions.MightyMagic, target);
                    foreach (var hit in Alive().Where(m => Vector2.Distance(Flat(m), Flat(target)) <= 5f && m.HasStatus(StatusId.DarkResistanceDown)).ToList())
                        hit.Die(ActionId.MightyMagic, "a second Mighty Magic on a dark vulnerability kills: whoever took dark takes fire next");
                    foreach (var hit in Alive().Where(m => Vector2.Distance(Flat(m), Flat(target)) <= 5f))
                        hit.AddStatus(StatusId.DarkResistanceDown, 60f);
                }
            }
        });
    }

    private Placement Spot(Vector2 canonical)
    {
        var p = Place(rolls, canonical);
        return new Placement(new Vector3(p.X, 0f, p.Y), 0f);
    }

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
