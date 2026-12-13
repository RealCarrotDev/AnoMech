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

namespace AnoMech.Scenarios.M12s.Act1;

// Grotesquerie: Act 1 on the 40x30 arena: every player carries a cell that will fire a 30° cone
// forward, left, right or back of their facing; four players of one role (supports or DPS) will
// burst (6y spread) and one of the other role shares a stack with its other three. Phagocyte
// Spotlight drops under everyone four times; Lindwurm's arm swings to one side and Ravenous Reach
// then cleaves 120° across from there. The cells, spreads and stack go off together right after.
// Positions and timings from FFLogs vD268VxTrPX9dFKf fight 5.
// Then the flesh left behind grows into five 12y puddles while a healer gets a stack and both tanks
// a 6y buster: the party stacks in the small gap on the arm's side and the tanks share the far one.
// UNVERIFIED: that a cone spares players standing right on its owner.
// UNVERIFIED: that the puddles always fall where they did in the log (mirrored by side).
public sealed class M12sAct1Scenario : IScenario<M12sAct1Rolls>
{
    public string Name => "Grotesquerie: Act 1 and Ravenous Reach";
    public IPhase Phase => M12sZone.LindwurmAct1;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sAct1Ai()];

    public const float ActAt = 0.0f;
    public static readonly float[] SpotlightLands = [12.2f, 14.2f, 16.2f, 18.2f];
    public const float ReachCastAt = 9.2f;
    public const float ReachLands = 20.86f;
    public const float CellsLand = 21.2f;
    public const float ReachSource = 10f;
    public const float CellHalfAngle = MathF.PI / 12f;
    public const float CellIgnoreWithin = 1f;
    public const float BurstLands = 29.84f;
    public const float BustersLand = 30.42f;
    public const float BusterRadius = 6f;
    private const float BurstCast = 2.5f;

    // Where the flesh fell in the log when the arm went west; mirrored for east.
    private static readonly Vector2[] BurstSpots = [new(-17.66f, 13.53f), new(-5.98f, 8.53f), new(12.5f, 5.69f), new(7.02f, -7.81f), new(-11.58f, -10.81f)];

    public static Vector2 BurstAt(Rolls<M12sAct1Rolls> rolls, int i) => new(-rolls.Side * BurstSpots[i].X, BurstSpots[i].Y);

    private const float SpotlightCast = 3.0f;
    private const float ReachCast = 10.6f;
    private const float CastShortfall = 0.3f;

    public static float SpotlightMarked(int set) => SpotlightLands[set] - SpotlightCast + CastShortfall;

    public static bool Spreads(PartyRole role, bool supportsSpread) => role.IsDps() != supportsSpread;

    private SimWorld world = null!;
    private Rolls<M12sAct1Rolls> rolls = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sAct1Rolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sAct1Rolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Lindwurm,
            NameId: BNpcNameId.Lindwurm,
            Level: Level,
            Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f))));
        world.Events.Add(ActAt, () => lindwurm?.Cast(ActionId.GrotesquerieActOne, animationLock: 1.1f));
        for (var set = 0; set < SpotlightLands.Length; set++)
            world.Events.Add(SpotlightMarked(set), () =>
            {
                foreach (var member in Alive())
                    lindwurm?.CastFromHelper(M12sActions.PhagocyteSpotlight, at: member.Placement());
            });

        var side = rolls.Side;
        world.Events.Add(ReachCastAt, () => lindwurm?.Cast(ActionId.RavenousReachBoss, animationLock: 1.1f));
        world.Events.Add(ReachLands - ReachCast + CastShortfall, () =>
            lindwurm?.CastFromHelper(M12sActions.RavenousReachCone, at: new Placement(new Vector3(side * ReachSource, 0f, 0f), -side * MathF.PI / 2f)));

        world.Events.Add(CellsLand, Resolve);
        world.Events.Add(BurstLands - BurstCast + CastShortfall, () =>
        {
            for (var i = 0; i < BurstSpots.Length; i++)
            {
                var at = BurstAt(rolls, i);
                lindwurm?.CastFromHelper(M12sActions.Burst, at: new Placement(new Vector3(at.X, 0f, at.Y), 0f));
            }
        });
        world.Events.Add(BustersLand, Busters);
    }

    private void Resolve()
    {
        var living = Alive();
        var stackRole = Enum.GetValues<PartyRole>().Where(r => !Spreads(r, rolls.SupportsSpread)).ElementAt(rolls.StackOn);
        foreach (var member in living)
        {
            if (member is not ISimPartyMember slot) continue;
            if (Spreads(slot.Role, rolls.SupportsSpread))
                lindwurm?.CastFromHelper(M12sActions.DramaticLysis, member);
            else if (slot.Role == stackRole)
                lindwurm?.CastFromHelper(M12sActions.FourthWallFusion, member);
        }

        var killed = new HashSet<SimCharacter>();
        foreach (var owner in living)
        {
            if (owner is not ISimPartyMember slot) continue;
            var rotation = owner.Rotation + rolls.CellOffset((int)slot.Role);
            lindwurm?.CastFromHelper(M12sActions.HemorrhagicProjection, at: new Placement(owner.Position, rotation));
            var axis = new Vector2(MathF.Sin(rotation), MathF.Cos(rotation));
            foreach (var other in living.Where(o => o != owner))
            {
                var off = new Vector2(other.Position.X - owner.Position.X, other.Position.Z - owner.Position.Z);
                if (off.Length() <= CellIgnoreWithin) continue;
                if (Vector2.Dot(Vector2.Normalize(off), axis) >= MathF.Cos(CellHalfAngle)) killed.Add(other);
            }
        }
        foreach (var member in killed)
            member.Die(ActionId.HemorrhagicProjection, "Directed Grotesquerie fires a cone forward, left, right or back of where you face: aim it away from everyone");
    }

    private void Busters()
    {
        var living = Alive();
        var tanks = living.Where(m => m is ISimPartyMember { Role: PartyRole.MainTank or PartyRole.OffTank }).ToList();
        foreach (var tank in tanks)
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.VisceralBurst), at: tank.Placement());
        foreach (var member in living.Except(tanks).Where(m => tanks.Any(t => Vector3.Distance(t.Position, m.Position) <= BusterRadius)).ToList())
            member.Die(ActionId.VisceralBurst, "Visceral Burst hits round both tanks: keep clear of them (the tanks can share theirs)");
        var healer = world.Party.Get(rolls.FusionOnRegen ? PartyRole.RegenHealer : PartyRole.ShieldHealer);
        if (healer is SimCharacter h && h.IsAlive())
            lindwurm?.CastFromHelper(M12sActions.Act1FourthWallFusion, h);
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
