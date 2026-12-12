using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s.SnapTwist;

// Flip to A-side or B-side records the stacks played after the next Twist & Drop the Needle. The
// snaps all sweep the half Dancing Green faces, Drop the Needle sweeps the other half, then the
// record plays: a cone stack per role (A) or a line stack per light party (B).
public sealed class M5sSnapTwistScenario : IScenario<M5sSnapTwistRolls>
{
    public string Name => "Twist & Drop the Needle";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sSnapTwistAi()];

    public const float TwistAt = 8.17f;
    public const float SweepsStart = 13.23f;
    public const float RecordPlays = 18.43f;

    private SimWorld world = null!;
    private Rolls<M5sSnapTwistRolls> rolls = null!;
    private SimEnemy? dancer;

    public void Run(SimWorld worldParam, Rolls<M5sSnapTwistRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sSnapTwistRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnDancer);
        world.Events.Add(2.00f, () => dancer?.Cast(rolls.Record.Flip, animationLock: 1.1f));
        world.Events.Add(TwistAt, StartTwist);
        world.Events.Add(SweepsStart, Sweeps);
        world.Events.Add(17.27f, () => dancer?.Cast(rolls.Record.PlayCast));
        world.Events.Add(RecordPlays, PlayRecord);
    }

    private void SpawnDancer()
    {
        dancer = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.DancingGreen,
            NameId: BNpcNameId.DancingGreen,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private static Placement Facing(float bearing) => new(Vector3.Zero, MathF.PI - bearing);

    private void StartTwist()
    {
        dancer?.SetRotation(MathF.PI - rolls.SnapBearing);
        dancer?.Cast(rolls.SnapCount.BossCast, animationLock: 1.1f);
    }

    private void Sweeps()
    {
        var hits = rolls.SnapCount.Hits;
        for (var i = 0; i < hits.Length; i++)
        {
            var needle = i == hits.Length - 1;
            dancer?.CastFromHelper(hits[i], at: Facing(rolls.SnapBearing + (needle ? MathF.PI : 0f)));
        }
    }

    private void PlayRecord()
    {
        if (rolls.Record.Roles)
        {
            AimAt(PartyRole.MainTank, M5sActions.PlayASideTanks);
            AimAt(PartyRole.RegenHealer, M5sActions.PlayASideHealers);
            AimAt(PartyRole.MeleeDpsA, M5sActions.PlayASideDps);
        }
        else
        {
            AimAt(PartyRole.RegenHealer, M5sActions.PlayBSide);
            AimAt(PartyRole.ShieldHealer, M5sActions.PlayBSide);
        }
    }

    private void AimAt(PartyRole role, EnemyAction action)
    {
        if (world.Party.Get(role) is not { } target || !target.IsAlive()) return;
        var p = target.Position;
        dancer?.CastFromHelper(action, target, at: new Placement(Vector3.Zero, MathF.Atan2(p.X, p.Z)));
    }
}
