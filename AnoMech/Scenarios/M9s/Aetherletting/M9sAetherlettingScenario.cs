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
using static AnoMech.Scenarios.M9s.M9sConstants;

namespace AnoMech.Scenarios.M9s.Aetherletting;

// Aetherletting, on the Finale Fatale ring: Vamp Fatale in the middle fires 45° cones in opposite
// pairs, four times two seconds apart, turning 45° each time. Meanwhile two players at a time are
// marked (6y spread); each mark leaves a puddle that bursts 14.4 s later into a cross, 10 wide.
// UNVERIFIED: the pairs' order and timing, the order the roles are marked in (tanks, healers,
// melee, ranged here), and which puddles drop plus or X crosses (alternating pairs here).
public sealed class M9sAetherlettingScenario : IScenario<M9sAetherlettingRolls>
{
    public string Name => "Aetherletting";
    public IPhase Phase => M9sZone.VampFataleRing;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M9sAetherlettingAi()];

    public const float BossCastAt = 1.00f;
    public const float FirstConeLands = 10.00f;
    public const float FirstSpreadLands = 12.00f;
    public const float Interval = 2.00f;
    public const float CrossDelay = 14.40f;
    public const int Waves = 4;

    public static readonly PartyRole[][] MarkOrder =
    [
        [PartyRole.MainTank, PartyRole.OffTank],
        [PartyRole.RegenHealer, PartyRole.ShieldHealer],
        [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB],
        [PartyRole.PhysRangedDps, PartyRole.CasterDps],
    ];

    private const float ConeCast = 9.0f;
    private const float SpreadCast = 5.0f;
    private const float CrossCast = 14.0f;
    private const float CastShortfall = 0.3f;

    public static float ConeLands(int wave) => FirstConeLands + wave * Interval;
    public static float SpreadLands(int set) => FirstSpreadLands + set * Interval;
    public static float SliceBearing(int slice) => slice * MathF.PI / 4f;

    private SimWorld world = null!;
    private Rolls<M9sAetherlettingRolls> rolls = null!;
    private SimEnemy? vamp;

    public void Run(SimWorld worldParam, Rolls<M9sAetherlettingRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M9sAetherlettingRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => vamp = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.VampFatale,
            NameId: BNpcNameId.VampFatale,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(BossCastAt, () => vamp?.Cast(ActionId.AetherlettingBoss, animationLock: 1.1f));

        for (var wave = 0; wave < Waves; wave++)
        {
            var slice = ((rolls.FirstSlice + wave * rolls.Turn) % 4 + 4) % 4;
            world.Events.Add(ConeLands(wave) - ConeCast + CastShortfall, () =>
            {
                foreach (var bearing in new[] { SliceBearing(slice), SliceBearing(slice + 4) })
                    vamp?.CastFromHelper(M9sActions.AetherlettingCone, at: new Placement(Vector3.Zero, MathF.PI - bearing));
            });
        }

        for (var set = 0; set < MarkOrder.Length; set++)
        {
            var roles = MarkOrder[set];
            var cross = rolls.PlusOnSet(set) ? M9sActions.AetherlettingPlus : M9sActions.AetherlettingX;
            var puddles = new List<Vector3>();
            world.Events.Add(SpreadLands(set) - SpreadCast + CastShortfall, () =>
            {
                foreach (var member in Marked(roles))
                    vamp?.CastFromHelper(M9sActions.AetherlettingSpread, member);
            });
            world.Events.Add(SpreadLands(set), () => puddles.AddRange(Marked(roles).Select(m => new Vector3(m.Position.X, 0f, m.Position.Z))));
            world.Events.Add(SpreadLands(set) + CrossDelay - CrossCast + CastShortfall, () =>
            {
                foreach (var puddle in puddles)
                    vamp?.CastFromHelper(cross, at: new Placement(puddle, 0f));
            });
        }
    }

    private IEnumerable<SimCharacter> Marked(PartyRole[] roles) =>
        world.Party.ActiveMembers().Where(m => m.IsAlive() && m is ISimPartyMember p && roles.Contains(p.Role));
}
