using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.IonCluster;

// M4S Ion Cluster: everyone takes three stacks of Positron or Negatron. Wicked Thunder's cannon pounds
// three of the four columns and breaks them, then from the middle of the last one she fires Electron
// Stream: positron one way along it and negatron the other. Each player must stand in the opposite
// charge's stream, behind their tank, which takes the brunt. The streams leave each side a current
// that cones the nearest or farthest player, a collider that must take a current, and two conductors
// that burst round themselves, a little circle or a donut. Three times.
public sealed class M4sIonClusterScenario : IScenario<M4sIonClusterRolls>
{
    public string Name => "Ion Cluster";
    public IPhase Phase => M4sZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sIonClusterAi()];

    public const float ClusterAt = 2.00f;
    public const float ChargesAt = 4.98f;
    public const float ToNorthWall = 9.55f;
    public const float AimAt = 16.66f;
    public const float FirstPound = 19.06f;
    public const float PoundInterval = 1.07f;
    public const float Broken = 26.03f;
    public const float ToColumn = 28.88f;
    public static readonly float[] StreamsLand = [36.22f, 49.35f, 62.52f];
    public const float CurrentsAfter = 5.12f;
    public const float Restored = 70.0f;
    public const float ColumnCentre = 15f;

    private const float CastShortfall = 0.3f;

    private SimWorld world = null!;
    private Rolls<M4sIonClusterRolls> rolls = null!;
    private SimEnemy? witch;
    private readonly HashSet<SimCharacter> struck = [];

    public void Run(SimWorld worldParam, Rolls<M4sIonClusterRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sIonClusterRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => witch = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.WickedThunder,
            NameId: BNpcNameId.WickedThunder,
            Level: Level,
            Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -7f), 0f))));
        world.Events.Add(ClusterAt, () => witch?.Cast(ActionId.IonCluster, animationLock: 1.1f));
        world.Events.Add(ChargesAt, Charge);
        world.Events.Add(ToNorthWall, () => witch?.TeleportTo(new Placement(new Vector3(0f, 0f, -FirstArenaHalfWidth), 0f)));
        world.Events.Add(AimAt, () => witch?.Cast(rolls.AimRight ? ActionId.AimRight : ActionId.AimLeft, animationLock: 1.1f));
        var pounded = new Placement(new Vector3(rolls.AimRight ? -5f : 5f, 0f, -FirstArenaHalfWidth), 0f);
        for (var i = 0; i < 5; i++)
            world.Events.Add(FirstPound + i * PoundInterval, () => witch?.CastFromHelper(M4sActions.StampedingThunder, at: pounded));
        world.Events.Add(Broken - 7.3f + CastShortfall, () => witch?.CastFromHelper(M4sActions.StampedingThunderFinish, at: pounded));
        world.Events.Add(Broken + 0.1f, () =>
        {
            var x = Column(rolls);
            world.EnforceArenaBoundary(new RectArena(x - 5f, x + 5f, -FirstArenaHalfWidth, FirstArenaHalfWidth), "fell off the broken floor");
        });
        world.Events.Add(ToColumn, () => witch?.TeleportTo(new Placement(new Vector3(Column(rolls), 0f, 0f), 0f)));
        for (var s = 0; s < StreamsLand.Length; s++)
        {
            var stream = s;
            world.Events.Add(StreamsLand[s] - 6f + CastShortfall, () => Stream(stream));
            world.Events.Add(StreamsLand[s] + 0.05f, () => GiveJobs(stream));
            world.Events.Add(StreamsLand[s] + CurrentsAfter, () => Currents(stream));
            world.Events.Add(StreamsLand[s] + CurrentsAfter + 0.3f, () => PunishColliders(stream));
        }
        world.Events.Add(Restored, () => world.EnforceArenaBoundary(new SquareArena(FirstArenaHalfWidth)));
    }

    public static float Column(Rolls<M4sIonClusterRolls> rolls) => rolls.AimRight ? ColumnCentre : -ColumnCentre;

    public void OnActionResolved(ActionResolved resolved)
    {
        if (resolved.Action == M4sActions.AxeCurrent)
        {
            foreach (var hit in resolved.Hits)
                struck.Add(hit);
            return;
        }
        var positron = resolved.Action == M4sActions.PositronStream;
        if (!positron && resolved.Action != M4sActions.NegatronStream) return;
        var same = positron ? StatusId.Positron : StatusId.Negatron;
        var other = positron ? StatusId.Negatron : StatusId.Positron;
        var boss = witch?.Position ?? Vector3.Zero;
        var hits = resolved.Hits.Where(h => h.IsAlive()).OrderBy(h => Vector3.Distance(h.Position, boss)).ToList();
        foreach (var hit in hits)
        {
            if (hit.HasStatus(same))
                hit.Die(resolved.Action.ActionId, "an Electron Stream of your own charge: stand in the opposite one");
            else
                hit.RemoveStatus(other, 1);
        }
        if (hits.FirstOrDefault() is { } front && !IsTank(front))
            front.Die(resolved.Action.ActionId, "the Electron Stream's full force hits the nearest player: hide behind your tank");
    }

    private bool IsTank(SimCharacter member)
        => world.Party.Get(PartyRole.MainTank) == member || world.Party.Get(PartyRole.OffTank) == member;

    private void Charge()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            world.Party.Get(role)?.AddStatus(rolls.Positron(role) ? StatusId.Positron : StatusId.Negatron, Restored - ChargesAt, 3);
    }

    private void Stream(int stream)
    {
        var x = Column(rolls);
        var north = new Placement(new Vector3(x, 0f, 0f), MathF.PI);
        var south = new Placement(new Vector3(x, 0f, 0f), 0f);
        var positronNorth = rolls.PositronNorth(stream);
        witch?.Cast(positronNorth ? ActionId.ElectronStreamPositronNorth : ActionId.ElectronStreamPositronSouth, animationLock: 1.1f);
        witch?.CastFromHelper(M4sActions.PositronStream, at: positronNorth ? north : south);
        witch?.CastFromHelper(M4sActions.NegatronStream, at: positronNorth ? south : north);
    }

    private void GiveJobs(int stream)
    {
        struck.Clear();
        foreach (var role in Enum.GetValues<PartyRole>())
            if (world.Party.Get(role) is { } member && member.IsAlive())
                member.AddStatus(Status(stream, rolls.Job(stream, role)), CurrentsAfter);
    }

    private ushort Status(int stream, IonJob job) => job switch
    {
        IonJob.Current => rolls.Remote(stream) ? StatusId.RemoteCurrent : StatusId.ProximateCurrent,
        IonJob.Collider => StatusId.ColliderConductor,
        _ => rolls.Roundhouse(stream) ? StatusId.RoundhouseConductor : StatusId.SpinningConductor,
    };

    private void Currents(int stream)
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        foreach (var role in Enum.GetValues<PartyRole>())
        {
            if (world.Party.Get(role) is not { } member || !member.IsAlive()) continue;
            switch (rolls.Job(stream, role))
            {
                case IonJob.Current:
                    var others = living.Where(m => m != member).OrderBy(m => Vector3.Distance(m.Position, member.Position)).ToList();
                    if (others.Count == 0) break;
                    var target = rolls.Remote(stream) ? others[^1] : others[0];
                    witch?.CastFromHelper(M4sActions.AxeCurrent, at: new Placement(member.Position, 0f).Face(target.Position));
                    break;
                case IonJob.Conductor:
                    witch?.CastFromHelper(rolls.Roundhouse(stream) ? M4sActions.RoundhouseCurrent : M4sActions.SpinningCurrent, member, at: member.Placement());
                    break;
            }
        }
    }

    private void PunishColliders(int stream)
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (rolls.Job(stream, role) == IonJob.Collider && world.Party.Get(role) is { } member && member.IsAlive() && !struck.Contains(member))
                witch?.CastFromHelper(M4sActions.ColliderCurrent, member, at: member.Placement());
    }
}
