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

namespace AnoMech.Scenarios.M12s.Replication2;

// Lindwurm II, Replication 2 up to the Snaking Kick. Staging tethers each player to a clone of themselves
// at one of the eight compass points; by the guide's pickups that fixes each player's tether: north takes
// Lindwurm's own (Firefall Splash), north-east and north-west a cone clone, east and west a stack clone,
// south-east and south-west a defamation clone, and south nothing. Firefall Splash: Lindwurm jumps onto the
// north player (5y), fires thin cones at the four nearest others, and Mana Burst (20y) hits both
// defamations and the untethered player. Then each stack clone slams its player (shared), each cone clone
// makes its player fire a 45° cone the way they face, and Lindwurm Snaking Kicks a random player's half.
// Timings from FFLogs vD268VxTrPX9dFKf fight 12 and shapes from the VBM module.
// UNVERIFIED: picking up the tethers is not simulated (everyone is given the guide's tether), and the
// Reenactment that follows is not modelled.
public sealed class M12sReplication2Scenario : IScenario<M12sReplication2Rolls>
{
    public string Name => "Lindwurm II: Replication 2 tethers";
    public IPhase Phase => M12sZone.LindwurmII;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sReplication2Ai()];

    public enum Clone { N, NE, E, SE, S, SW, W, NW }

    public const float FirefallCastAt = 0f;
    public const float JumpAt = 5.91f;
    public const float WavesAt = 6.53f;
    public const float BurstsAt = 7.95f;
    public const float SlamsAt = 13.46f;
    public const float ProjectionsAt = 15.29f;
    public const float KickLands = 19.02f;

    public static readonly float WaveHalfAngle = 5f * MathF.PI / 180f;
    public static readonly float ProjectionHalfAngle = 22.5f * MathF.PI / 180f;
    public const float ConeLength = 50f;
    private const float KickCast = 5.0f, CastShortfall = 0.3f;

    public static PartyRole Holder(Rolls<M12sReplication2Rolls> rolls, Clone clone) => rolls.Clones[(int)clone];

    public static Clone CloneOf(Rolls<M12sReplication2Rolls> rolls, PartyRole role) => (Clone)rolls.Clones.ToList().IndexOf(role);

    private SimWorld world = null!;
    private Rolls<M12sReplication2Rolls> rolls = null!;
    private SimEnemy? lindwurm;
    private Vector2 boss;

    public void Run(SimWorld worldParam, Rolls<M12sReplication2Rolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sReplication2Rolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LindwurmII, NameId: BNpcNameId.LindwurmII, Level: Level, Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(FirefallCastAt, () => lindwurm?.Cast(ActionId.FirefallSplashCast, animationLock: 1.1f));

        world.Events.Add(JumpAt, () =>
        {
            if (Get(Clone.N) is not { } north) return;
            boss = Flat(north);
            lindwurm?.TeleportTo(new Placement(new Vector3(boss.X, 0f, boss.Y), MathF.PI));
            lindwurm?.CastFromHelper(M12sActions.FirefallSplash, north);
        });
        world.Events.Add(WavesAt, () =>
        {
            var jumper = Get(Clone.N);
            var targets = Alive().Where(m => m != jumper).OrderBy(m => Vector2.Distance(Flat(m), boss)).Take(4).ToList();
            var killed = new HashSet<SimCharacter>();
            foreach (var target in targets)
            {
                var dir = Vector2.Normalize(Flat(target) - boss);
                lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.ScaldingWaves), at: new Placement(new Vector3(boss.X, 0f, boss.Y), MathF.Atan2(dir.X, dir.Y)));
                foreach (var other in Alive().Where(m => m != target && m != jumper && InCone(Flat(m), boss, dir, WaveHalfAngle)))
                    killed.Add(other);
            }
            foreach (var member in killed)
                member.Die(ActionId.ScaldingWaves, "Scalding Waves: after the jump Lindwurm fires thin cones at the four nearest players: those four keep out of each other's lines");
        });
        world.Events.Add(BurstsAt, () =>
        {
            foreach (var clone in new[] { Clone.SE, Clone.SW, Clone.S })
                if (Get(clone) is { } target)
                    lindwurm?.CastFromHelper(M12sActions.ManaBurst, target);
        });
        world.Events.Add(SlamsAt, () =>
        {
            foreach (var clone in new[] { Clone.E, Clone.W })
                if (Get(clone) is { } target)
                    lindwurm?.CastFromHelper(M12sActions.HeavySlam, target);
        });
        world.Events.Add(ProjectionsAt, () =>
        {
            var killed = new HashSet<SimCharacter>();
            foreach (var clone in new[] { Clone.NE, Clone.NW })
            {
                if (Get(clone) is not { } owner) continue;
                var dir = new Vector2(MathF.Sin(owner.Rotation), MathF.Cos(owner.Rotation));
                lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.CloneProjection), at: new Placement(owner.Position, owner.Rotation));
                foreach (var other in Alive().Where(m => m != owner && InCone(Flat(m), Flat(owner), dir, ProjectionHalfAngle)))
                    killed.Add(other);
            }
            foreach (var member in killed)
                member.Die(ActionId.CloneProjection, "the cone clones make their players fire a wide cone the way they face: stand at the front of your stack and face Lindwurm");
        });
        world.Events.Add(KickLands - KickCast + CastShortfall, () =>
        {
            if (world.Party.Get(rolls.KickTarget) is not { } target || !target.IsAlive()) return;
            var off = Flat(target) - boss;
            var facing = MathF.Atan2(off.X, off.Y);
            lindwurm?.TeleportTo(new Placement(new Vector3(boss.X, 0f, boss.Y), facing));
            lindwurm?.CastFromHelper(M12sActions.SnakingKick, at: new Placement(new Vector3(boss.X, 0f, boss.Y), facing));
        });
    }

    private static bool InCone(Vector2 p, Vector2 apex, Vector2 dir, float halfAngle)
    {
        var off = p - apex;
        var len = off.Length();
        return len > 0.01f && len <= ConeLength && Vector2.Dot(off / len, dir) >= MathF.Cos(halfAngle);
    }

    private SimCharacter? Get(Clone clone) => world.Party.Get(Holder(rolls, clone)) is SimCharacter c && c.IsAlive() ? c : null;

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
