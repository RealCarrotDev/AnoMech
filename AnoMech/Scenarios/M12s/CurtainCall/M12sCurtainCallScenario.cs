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

namespace AnoMech.Scenarios.M12s.CurtainCall;

// Grotesquerie: Curtain Call, on the plus-shaped floor Act 3 leaves after cardinal platforms. One role
// gets Rotting Flesh, which only Ravenous Reach cleanses; the other Bursting Grotesquerie, which must not
// be hit by it. Phagocyte Spotlight drops under everyone five times while the arm moves to one side, then
// the 120° cleave goes across. Right after, everyone bursts for 6. Then everyone is chained to a player
// of the other role and must be more than 20 away (breaking bursts 4 round both ends), and five 12y Burst
// puddles leave two opposite corners safe. Timings and puddle spots from FFLogs vD268VxTrPX9dFKf fight 5.
// UNVERIFIED: when an unbroken chain kills, the mirrored puddle layout, and the X-shaped floor after
// intercardinal platforms (not modelled: no log of it).
public sealed class M12sCurtainCallScenario : IScenario<M12sCurtainCallRolls>
{
    public string Name => "Grotesquerie: Curtain Call";
    public IPhase Phase => M12sZone.LindwurmAct1;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sCurtainCallAi()];

    public static readonly PartyRole[] Supports = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer];
    public static readonly PartyRole[] Dps = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
    private static readonly Vector2[] BurstSpots = [new(-9f, 13f), new(15f, 0f), new(0f, 0f), new(-15f, 0f), new(10f, -13f)];

    public const float ActCastAt = 0f;
    public const float DebuffsAt = 3.0f;
    public static readonly float[] SpotlightLands = [7.0f, 8.97f, 10.98f, 12.99f, 14.94f];
    public const float ArmAt = 6.17f;
    public const float ReachLands = 17.8f;
    public const float SpreadsAt = 18.1f;
    public const float ChainsAt = 23.0f;
    public const float BurstLands = 30.79f;

    public const float ReachSource = 10f, ReachRadius = 35f;
    public static readonly float ReachHalfAngle = MathF.PI / 3f;
    public const float ChainLength = 20f;
    public const float BreakRadius = 4f;
    public const float BurstRadius = 12f;
    private const float SpotlightCast = 3.0f, ReachCast = 10.6f, BurstCast = 2.5f, CastShortfall = 0.3f;
    private const float Tick = 0.1f;

    public static float SpotlightMarked(int set) => SpotlightLands[set] - SpotlightCast + CastShortfall;

    public static bool Rots(Rolls<M12sCurtainCallRolls> rolls, PartyRole role) => Supports.Contains(role) == rolls.SupportsRot;

    public static PartyRole Partner(Rolls<M12sCurtainCallRolls> rolls, PartyRole role)
    {
        var s = Array.IndexOf(Supports, role);
        return s >= 0 ? Dps[rolls.Partners[s]] : Supports[rolls.Partners.ToList().IndexOf(Array.IndexOf(Dps, role))];
    }

    public static Vector2 BurstAt(Rolls<M12sCurtainCallRolls> rolls, int i) =>
        rolls.Mirrored ? new Vector2(-BurstSpots[i].X, BurstSpots[i].Y) : BurstSpots[i];

    public static bool InReach(Rolls<M12sCurtainCallRolls> rolls, Vector2 p)
    {
        var off = p - new Vector2(rolls.Side * ReachSource, 0f);
        var len = off.Length();
        return len <= ReachRadius && (len < 0.01f || Vector2.Dot(off / len, new Vector2(-rolls.Side, 0f)) >= MathF.Cos(ReachHalfAngle));
    }

    public static bool OnFloor(Vector2 p) => !(MathF.Abs(p.X) > 10f && MathF.Abs(p.Y) > 5f);

    private SimWorld world = null!;
    private Rolls<M12sCurtainCallRolls> rolls = null!;
    private SimEnemy? lindwurm;
    private readonly HashSet<PartyRole> broken = [];

    public void Run(SimWorld worldParam, Rolls<M12sCurtainCallRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sCurtainCallRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Lindwurm, NameId: BNpcNameId.Lindwurm, Level: Level, Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f))));
        world.Events.Add(ActCastAt, () => lindwurm?.Cast(ActionId.GrotesquerieCurtainCall, animationLock: 1.1f));
        world.Events.Add(DebuffsAt, () =>
        {
            foreach (var role in Enum.GetValues<PartyRole>())
            {
                var member = world.Party.Get(role);
                member?.AddStatus(Rots(rolls, role) ? StatusId.RottingFlesh : StatusId.BurstingGrotesquerie, SpreadsAt - DebuffsAt);
                member?.AddStatus(StatusId.BondsAlpha, ChainsAt - DebuffsAt);
            }
        });
        for (var set = 0; set < SpotlightLands.Length; set++)
            world.Events.Add(SpotlightMarked(set), () =>
            {
                foreach (var member in Alive())
                    lindwurm?.CastFromHelper(M12sActions.PhagocyteSpotlight, at: member.Placement());
            });

        var side = rolls.Side;
        world.Events.Add(ArmAt, () => lindwurm?.Cast(ActionId.RavenousReachBoss, animationLock: 1.1f));
        world.Events.Add(ReachLands - ReachCast + CastShortfall, () =>
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.RavenousReachCone), at: new Placement(new Vector3(side * ReachSource, 0f, 0f), -side * MathF.PI / 2f)));
        world.Events.Add(ReachLands, () =>
        {
            foreach (var member in Alive())
            {
                if (member is not ISimPartyMember slot) continue;
                var hit = InReach(rolls, Flat(member));
                if (Rots(rolls, slot.Role) && !hit)
                    member.Die(ActionId.RavenousReachCone, "Rotting Flesh only comes off if Ravenous Reach hits you: that role stands in the cleave");
                else if (!Rots(rolls, slot.Role) && hit)
                    member.Die(ActionId.RavenousReachCone, "Bursting Grotesquerie: that role must stay out of Ravenous Reach, behind the arm or past the cleave's edge");
            }
        });
        world.Events.Add(SpreadsAt, () =>
        {
            foreach (var member in Alive())
                if (member is ISimPartyMember slot)
                    lindwurm?.CastFromHelper(Rots(rolls, slot.Role) ? M12sActions.CellShedding : M12sActions.DramaticLysis, member);
        });

        for (var t = Tick; t <= BurstLands; t += Tick)
        {
            var now = t;
            world.Events.Add(now, () =>
            {
                foreach (var member in Alive().Where(m => !OnFloor(Flat(m))))
                    member.Die(ActionId.BringDownTheHouseLarge, "only a plus of floor is left: the corners are gone");
                if (now >= ChainsAt) Chains(now);
            });
        }

        world.Events.Add(BurstLands - BurstCast + CastShortfall, () =>
        {
            for (var i = 0; i < BurstSpots.Length; i++)
            {
                var at = BurstAt(rolls, i);
                lindwurm?.CastFromHelper(M12sActions.Burst, at: new Placement(new Vector3(at.X, 0f, at.Y), 0f));
            }
        });
        world.Events.Add(BurstLands, () =>
        {
            foreach (var support in Supports.Where(s => !broken.Contains(s)))
                foreach (var end in new[] { world.Party.Get(support), world.Party.Get(Partner(rolls, support)) })
                    if (end is SimCharacter c && c.IsAlive())
                        c.Die(ActionId.LysisBreak, "Bonds of Flesh chain you to a player of the other role: get more than 20 apart, supports one way and DPS the other");
        });
    }

    private void Chains(float now)
    {
        foreach (var support in Supports)
        {
            if (broken.Contains(support)) continue;
            var a = world.Party.Get(support);
            var b = world.Party.Get(Partner(rolls, support));
            if (a is not SimCharacter ca || b is not SimCharacter cb || !ca.IsAlive() || !cb.IsAlive()) { broken.Add(support); continue; }
            if (Vector2.Distance(Flat(ca), Flat(cb)) <= ChainLength) continue;
            broken.Add(support);
            foreach (var end in new[] { ca, cb })
            {
                lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.LysisBreak), at: end.Placement());
                foreach (var other in Alive().Where(m => m != ca && m != cb && Vector2.Distance(Flat(m), Flat(end)) <= BreakRadius))
                    other.Die(ActionId.LysisBreak, "a chain breaking bursts 4 round both ends: spread before you break it");
            }
        }
    }

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
