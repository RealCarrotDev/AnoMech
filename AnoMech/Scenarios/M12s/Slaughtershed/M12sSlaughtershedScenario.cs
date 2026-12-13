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

namespace AnoMech.Scenarios.M12s.Slaughtershed;

// Slaughtershed, the enrage sequence (done three times). Four players of one role are marked to spread
// and one of the other role to stack while five 12y Burst puddles grow, leaving one corner open and a
// small gap in the other north corner. Lindwurm then raises two arms, one side first. Arms mean Raptor
// Knuckles: a 30y knockback from the first arm's north-side shoulder, then from the other. Heads mean
// Serpentine Scourge: a half-room cleave on the first head's side, then the other. Timings and spots
// from FFLogs vD268VxTrPX9dFKf fight 5; knockback distance from the VBM module.
// UNVERIFIED: the mirrored puddle layout.
public sealed class M12sSlaughtershedScenario : IScenario<M12sSlaughtershedRolls>
{
    public string Name => "Slaughtershed: Raptor Knuckles and Serpentine Scourge";
    public IPhase Phase => M12sZone.LindwurmAct1;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sSlaughtershedAi()];

    private static readonly Vector2[] BurstSpots = [new(-10.75f, -3.5f), new(-13.5f, 5.9f), new(2.5f, 6.4f), new(18.5f, 6.16f), new(0.8f, -8f)];
    private static readonly ushort[] KnockbackImmunity = [160, 1209, 2663];

    public const float CastAt = 0f;
    public const float RaidwideAt = 5.47f;
    public const float ArmsShown = 7.12f;
    public const float SpreadsAt = 14.13f;
    public const float BurstLands = 14.62f;
    public static readonly float[] KnucklesAt = [20.49f, 25.11f];
    public static readonly float[] ScourgeAt = [20.75f, 25.37f];

    public const float BurstRadius = 12f;
    public const float KnuckleX = 18f, KnuckleZ = -11f, KnucklePush = 30f;
    private const float BurstCast = 2.5f, CastShortfall = 0.3f, KnuckleCast = 0.8f, ScourgeCast = 1.0f;

    public static bool Spreads(Rolls<M12sSlaughtershedRolls> rolls, PartyRole role) => role.IsDps() != rolls.SupportsSpread;

    public static Vector2 BurstAt(Rolls<M12sSlaughtershedRolls> rolls, int i) =>
        rolls.Mirrored ? new Vector2(-BurstSpots[i].X, BurstSpots[i].Y) : BurstSpots[i];

    private SimWorld world = null!;
    private Rolls<M12sSlaughtershedRolls> rolls = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sSlaughtershedRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sSlaughtershedRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Lindwurm, NameId: BNpcNameId.Lindwurm, Level: Level, Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f))));
        world.Events.Add(CastAt, () => lindwurm?.Cast(ActionId.SlaughtershedBoss, animationLock: 1.1f));
        world.Events.Add(RaidwideAt, () => lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.SlaughtershedRaidwide), at: Place(Vector2.Zero, 0f)));
        world.Events.Add(ArmsShown, () =>
        {
            var westFirst = rolls.First < 0f;
            var cue = rolls.Knuckles
                ? (westFirst ? ActionId.RaptorKnucklesWestEast : ActionId.RaptorKnucklesEastWest)
                : (westFirst ? ActionId.SerpentineScourgeWestEast : ActionId.SerpentineScourgeEastWest);
            lindwurm?.CastFromHelper(M12sActions.Visual(cue), at: Place(new Vector2(rolls.First * 10f, -15f), 0f));
        });

        world.Events.Add(SpreadsAt, () =>
        {
            var living = Alive();
            var stackRole = Enum.GetValues<PartyRole>().Where(r => !Spreads(rolls, r)).ElementAt(rolls.StackOn);
            foreach (var member in living)
            {
                if (member is not ISimPartyMember slot) continue;
                if (Spreads(rolls, slot.Role))
                    lindwurm?.CastFromHelper(M12sActions.SlaughtershedLysis, member);
                else if (slot.Role == stackRole)
                    lindwurm?.CastFromHelper(M12sActions.SlaughtershedFusion, member);
            }
        });
        world.Events.Add(BurstLands - BurstCast + CastShortfall, () =>
        {
            for (var i = 0; i < BurstSpots.Length; i++)
                lindwurm?.CastFromHelper(M12sActions.Burst, at: Place(BurstAt(rolls, i), 0f));
        });

        for (var k = 0; k < 2; k++)
        {
            var arm = k == 0 ? rolls.First : -rolls.First;
            if (rolls.Knuckles)
            {
                var source = new Vector2(arm * KnuckleX, KnuckleZ);
                world.Events.Add(KnucklesAt[k] - KnuckleCast + CastShortfall,
                    () => lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.RaptorKnucklesKnockback), at: Place(source, 0f)));
                world.Events.Add(KnucklesAt[k], () =>
                {
                    foreach (var member in Alive().Where(m => !KnockbackImmunity.Any(m.HasStatus)))
                        member.Push(new Vector3(source.X, 0f, source.Y), KnucklePush, 0.5f);
                });
            }
            else
            {
                world.Events.Add(ScourgeAt[k] - ScourgeCast + CastShortfall,
                    () => lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.SerpentineScourgeRect), at: Place(new Vector2(arm * 10f, -15f), 0f)));
                world.Events.Add(ScourgeAt[k], () =>
                {
                    foreach (var member in Alive().Where(m => m.Position.X * arm >= 0f))
                        member.Die(ActionId.SerpentineScourgeRect, "Serpentine Scourge: heads mean half-room cleaves, the first head's side then the other: start opposite the first head and cross after it");
                });
            }
        }
    }

    private static Placement Place(Vector2 at, float rotation) => new(new Vector3(at.X, 0f, at.Y), rotation);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
