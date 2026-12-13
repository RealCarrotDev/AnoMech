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

namespace AnoMech.Scenarios.M12s.LindwurmII;

// Lindwurm II, Snaking Kick into Double Sobat: he turns to a random player and kicks the half in
// front. Later Double Sobat kicks the front half as a buster both tanks share, he turns (or not)
// and kicks again 4.6 s later, then Esoteric Finisher drops a 10y buster on each tank.
// Timings from cactbot r12s. UNVERIFIED: which way each Double Sobat variant turns, that the first
// kick kills a lone tank (no invuln is simulated), and that the
// second kick kills.
public sealed class M12sLindwurmIIScenario : IScenario<M12sLindwurmIIRolls>
{
    public string Name => "Lindwurm II: Snaking Kick and Double Sobat";
    public IPhase Phase => M12sZone.LindwurmII;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sLindwurmIIAi()];

    public const float KickTurnAt = 4.0f;
    public const float KickLands = 8.7f;
    public const float SobatCastAt = 25.4f;
    public const float SobatLands = 30.7f;
    public const float RepeatLands = 35.3f;
    public const float FinisherLands = 37.7f;

    private const float RepeatCast = 4.6f;
    private const float CastShortfall = 0.3f;

    private SimWorld world = null!;
    private Rolls<M12sLindwurmIIRolls> rolls = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sLindwurmIIRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sLindwurmIIRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LindwurmII,
            NameId: BNpcNameId.LindwurmII,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(KickTurnAt, () =>
        {
            if (world.Party.Get(rolls.KickTarget) is not { } target || !target.IsAlive()) return;
            lindwurm?.TeleportTo(new Placement(Vector3.Zero, Toward(target)));
            lindwurm?.CastFromHelper(M12sActions.SnakingKick, at: new Placement(Vector3.Zero, Toward(target)));
        });

        var facing = 0f;
        world.Events.Add(SobatCastAt, () => lindwurm?.Cast(ActionId.DoubleSobatCast, animationLock: 1.1f));
        world.Events.Add(SobatLands, () =>
        {
            if (world.Party.Get(PartyRole.MainTank) is not { } tank || !tank.IsAlive()) return;
            facing = Toward(tank);
            lindwurm?.TeleportTo(new Placement(Vector3.Zero, facing));
            lindwurm?.CastFromHelper(M12sActions.DoubleSobatBuster, at: new Placement(Vector3.Zero, facing));
            var front = new Vector2(MathF.Sin(facing), MathF.Cos(facing));
            var inFront = Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>()
                .Where(m => m.IsAlive() && Vector2.Dot(new Vector2(m.Position.X, m.Position.Z), front) > 0f).ToList();
            var tanksShare = inFront.Count(m => m is ISimPartyMember p && p.Role.IsTank()) == 2;
            foreach (var member in inFront)
                if (member is ISimPartyMember p && (!p.Role.IsTank() || !tanksShare))
                    member.Die(ActionId.DoubleSobatBuster, "Double Sobat: the first kick is a buster both tanks share, in front; everyone else behind");
        });
        world.Events.Add(SobatLands + CastShortfall, () =>
        {
            var turned = facing - rolls.Turn;
            lindwurm?.TeleportTo(new Placement(Vector3.Zero, turned));
            lindwurm?.CastFromHelper(M12sActions.DoubleSobatRepeat, at: new Placement(Vector3.Zero, turned));
        });
        world.Events.Add(FinisherLands, () =>
        {
            foreach (var role in new[] { PartyRole.MainTank, PartyRole.OffTank })
                if (world.Party.Get(role) is { } tank && tank.IsAlive())
                    lindwurm?.CastFromHelper(M12sActions.EsotericFinisher, tank);
        });
    }

    private static float Toward(SimCharacter member) => MathF.Atan2(member.Position.X, member.Position.Z);
}
