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
using static AnoMech.Scenarios.M8s.M8sConstants;

namespace AnoMech.Scenarios.M8s.Fangs;

// M8S Windfang / Stonefang, then Tracking Tremors. A cross (6 wide) on the cardinals or the
// intercardinals, with a donut (safe within 8) for Windfang or a circle (r9) for Stonefang; as it
// lands a narrow cone (25 degrees) fires at every player. Windfang's cones are shared in support and
// DPS pairs; Stonefang's are taken alone. Tracking Tremors then stacks the whole party eight times
// on one marked player.
public sealed class M8sFangsScenario : IScenario<M8sFangsRolls>
{
    public string Name => "Windfang / Stonefang and Tracking Tremors";
    public IPhase Phase => M8sZone.HowlingBlade;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M8sFangsAi()];

    public const float FangCastAt = 1.00f;
    public const float FangLands = 6.70f;
    public const float ProteansLand = 6.80f;
    public const float TremorsCastAt = 10.00f;
    public static readonly float[] TremorsLand = Enumerable.Range(0, 8).Select(i => 15.90f + i * 1.07f).ToArray();

    private const float FangCast = 6f;
    private const float CastShortfall = 0.3f;
    private const float ProteanHalfAngle = 12.5f * MathF.PI / 180f;
    private const float ProteanRange = 40f;

    private SimWorld world = null!;
    private Rolls<M8sFangsRolls> rolls = null!;
    private SimEnemy? wolf;

    public void Run(SimWorld worldParam, Rolls<M8sFangsRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M8sFangsRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => wolf = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HowlingBlade,
            NameId: BNpcNameId.HowlingBlade,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(FangCastAt, () =>
        {
            var cross = (rolls.Windfang, rolls.CrossOnCardinals) switch
            {
                (true, true) => M8sActions.WindfangCards,
                (true, false) => M8sActions.WindfangIntercards,
                (false, true) => M8sActions.StonefangCards,
                _ => M8sActions.StonefangIntercards,
            };
            wolf?.Cast(cross);
        });
        world.Events.Add(FangLands - FangCast + CastShortfall,
            () => wolf?.CastFromHelper(rolls.Windfang ? M8sActions.WindfangDonut : M8sActions.StonefangCircle, at: new Placement(Vector3.Zero, MathF.PI)));
        world.Events.Add(ProteansLand, Proteans);
        world.Events.Add(TremorsCastAt, () => wolf?.Cast(ActionId.TrackingTremorsVisual, animationLock: 1.1f));
        foreach (var at in TremorsLand)
            world.Events.Add(at, () =>
            {
                if (world.Party.Get(rolls.TremorsOn) is { } target && target.IsAlive())
                    wolf?.CastFromHelper(M8sActions.TrackingTremors, target);
            });
    }

    private void Proteans()
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).OfType<ISimPartyMember>().ToList();
        foreach (var target in living)
        {
            var d = ((SimCharacter)target).Position;
            wolf?.CastFromHelper(rolls.Windfang ? M8sActions.WindfangProtean : M8sActions.StonefangProtean, (SimCharacter)target,
                at: new Placement(Vector3.Zero, MathF.Atan2(d.X, d.Z)));
        }
        foreach (var member in living)
        {
            var hitBy = living.Where(other => InCone(((SimCharacter)member).Position, ((SimCharacter)other).Position)).ToList();
            var ok = rolls.Windfang
                ? hitBy.Count == 2 && hitBy.Count(o => IsSupport(o.Role) != IsSupport(member.Role)) == 1
                : hitBy.Count == 1;
            if (!ok)
                ((SimCharacter)member).Die(rolls.Windfang ? ActionId.WindfangProtean : ActionId.StonefangProtean, rolls.Windfang
                    ? "Windfang's cones are shared by a support and a DPS: exactly one partner of the other role in yours"
                    : "Stonefang's cones are taken alone: no one in line with you from the boss");
        }
    }

    private static bool IsSupport(PartyRole role) => role is PartyRole.MainTank or PartyRole.OffTank or PartyRole.RegenHealer or PartyRole.ShieldHealer;

    private static bool InCone(Vector3 p, Vector3 aim)
    {
        if (new Vector2(p.X, p.Z).Length() > ProteanRange) return false;
        var diff = MathF.Atan2(p.X, p.Z) - MathF.Atan2(aim.X, aim.Z);
        diff = MathF.IEEERemainder(diff, 2f * MathF.PI);
        return MathF.Abs(diff) < ProteanHalfAngle;
    }
}
