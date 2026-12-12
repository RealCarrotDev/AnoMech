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
using static AnoMech.Scenarios.M6s.M6sConstants;
using static AnoMech.Scenarios.M6s.Wingmark.M6sWingmarkLayout;

namespace AnoMech.Scenarios.M6s.Wingmark;

// M6S Wingmark, Color Clash, Double Style. Wingmark throws every player 34 forward along their facing
// when it runs out, then stuns them for three seconds. Color Clash fires two shots (a four-player
// stack on each healer) or four (a pair stack on each support), resolving after the landing.
// Double Style summons two of: a succubus (r30 around it), a morbol (a wide cone across the arena),
// a paint bomb (r15 where it sits) and a winged bomb (flies 16 forward, then r15). Together they
// leave one corner open, which the party has to be thrown into.
// UNVERIFIED: the summons' positions, Wingmark's flight time.
public sealed class M6sWingmarkScenario : IScenario<M6sWingmarkRolls>
{
    public string Name => "Wingmark, Color Clash and Double Style";
    public IPhase Phase => M6sZone.SugarRiot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M6sWingmarkAi()];

    public const float WingmarkAt = 1.00f;
    public const float WingmarkGained = 5.90f;
    public const float ClashCastAt = 8.10f;
    public const float DoubleStyleAt = 15.50f;
    public const float SummonsAppear = 18.50f;
    public const float Thrown = 26.94f;
    public const float FlightSeconds = 1.0f;
    public const float StunSeconds = 3f;
    public const float HeavenBombJumps = 29.50f;
    public const float SummonsHit = 31.54f;
    public const float ClashLands = 32.04f;

    private SimWorld world = null!;
    private Rolls<M6sWingmarkRolls> rolls = null!;
    private SimEnemy? riot;
    private readonly List<(Summon Summon, SimEnemy Enemy)> summons = [];

    public void Run(SimWorld worldParam, Rolls<M6sWingmarkRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M6sWingmarkRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => riot = Spawn(BNpcBaseId.SugarRiot, BNpcNameId.SugarRiot, new Placement(Vector3.Zero, MathF.PI), true));
        world.Events.Add(WingmarkAt, () => riot?.Cast(ActionId.Wingmark, animationLock: 1.1f));
        world.Events.Add(WingmarkGained, () =>
        {
            foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()))
                member.AddStatus(StatusId.Wingmark, Thrown - WingmarkGained);
        });
        world.Events.Add(ClashCastAt, () => riot?.Cast(rolls.Pairs ? ActionId.ColorClashPairs : ActionId.ColorClashParty, animationLock: 1.1f));
        world.Events.Add(DoubleStyleAt, () => riot?.Cast(ActionId.DoubleStyleAdds, animationLock: 1.1f));
        world.Events.Add(SummonsAppear, () =>
        {
            foreach (var s in M6sWingmarkLayout.Summons(rolls.Summons, rolls.SafeCorner.RadiansFromNorth))
                if (Spawn(BaseId(s.Kind), NameId(s.Kind), new Placement(s.At, MathF.Atan2(s.Facing.X, s.Facing.Z)), false) is { } enemy)
                    summons.Add((s, enemy));
        });
        world.Events.Add(Thrown, () =>
        {
            foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()))
            {
                member.Push(member.Rotation, LaunchDistance, FlightSeconds);
                member.AddStatus(StatusId.Stun, StunSeconds);
            }
        });
        world.Events.Add(HeavenBombJumps, () =>
        {
            foreach (var (s, enemy) in summons.Where(x => x.Summon.Kind == Kind.HeavenBomb))
                enemy.TeleportTo(new Placement(s.At + s.Facing * HeavenBombFlight, enemy.Rotation));
        });
        world.Events.Add(SummonsHit, () =>
        {
            foreach (var (s, enemy) in summons)
            {
                var action = s.Kind switch
                {
                    Kind.Succubus => M6sActions.DarkMist,
                    Kind.Morbol => M6sActions.BadBreath,
                    Kind.PaintBomb => M6sActions.PaintBombBurst,
                    _ => M6sActions.HeavenBombBurst,
                };
                enemy.CastFromHelper(action, at: enemy.Placement());
            }
        });
        world.Events.Add(ClashLands, () =>
        {
            var targets = rolls.Pairs
                ? new[] { PartyRole.MainTank, PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.ShieldHealer }
                : new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer };
            foreach (var role in targets)
                if (world.Party.Get(role) is { } target && target.IsAlive())
                    riot?.CastFromHelper(rolls.Pairs ? M6sActions.ColorClashPairs : M6sActions.ColorClashParty, target);
        });
    }

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at, bool boss) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: boss,
        EnemyList: boss ? EnemyListMode.Always : EnemyListMode.Never,
        Placement: at));
}
