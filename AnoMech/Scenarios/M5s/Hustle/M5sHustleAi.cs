using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M5s.Hustle.M5sHustleScenario;

namespace AnoMech.Scenarios.M5s.Hustle;

public sealed class M5sHustleAi : IScenarioAi<Rolls<M5sHustleRolls>>
{
    public string Name => "Run to each safe cardinal, then off Dancing Green's side; supports bait the first Back-Up Dance and DPS the second, the others wait on the middle line";

    private const float WedgeRadius = 12f;
    private const float DoritoTurn = 22.5f * MathF.PI / 180f;
    private const float InsideBaitAlong = 8f;
    private const float InsideBaitAcross = 3.5f;
    private const float InsideWait = 2.5f;
    private const float OutsideBaitAcross = 11f;
    private const float OutsideWaitAcross = 11.5f;
    private const float OutsideWaitAlong = 0.5f;

    private static readonly Dictionary<PartyRole, (float Along, float Across)> FrogCorner = new()
    {
        [PartyRole.MainTank] = (-1f, -1f), [PartyRole.OffTank] = (1f, -1f), [PartyRole.RegenHealer] = (-1f, 1f), [PartyRole.ShieldHealer] = (1f, 1f),
        [PartyRole.MeleeDpsA] = (-1f, -1f), [PartyRole.MeleeDpsB] = (1f, -1f), [PartyRole.PhysRangedDps] = (-1f, 1f), [PartyRole.CasterDps] = (1f, 1f),
    };

    public void Run(Rolls<M5sHustleRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(Scenario.FrogtourageAt + 3f, () => ByRole(_ => Scenario.OnBearing(rolls.FirstSafe, WedgeRadius)), jitter: 0.3f, sprint: true);
        ai.Move(Scenario.HustleLands[0] + 0.2f, () => ByRole(_ => Scenario.OnBearing(rolls.SecondSafe, WedgeRadius)), jitter: 0.3f, sprint: true);
        ai.Move(Scenario.HustleLands[1] + 0.2f, () => ByRole(_ => Scenario.OnBearing(rolls.BossFaces + MathF.PI, WedgeRadius)), jitter: 0.3f, sprint: true);
        ai.Move(Scenario.BossHustleLands + 0.5f, () => ByRole(role => BackUp(rolls, role, 0)), jitter: 0.2f);
        ai.Move(Scenario.Baits[0] + 0.3f, () => ByRole(role => BackUp(rolls, role, 1)), jitter: 0.2f, sprint: true);
        var dorito = rolls.FinalSafe + (rolls.FinalBossFaces > rolls.FinalSafe ? -DoritoTurn : DoritoTurn);
        ai.Move(Scenario.Baits[1] + 0.3f, () => ByRole(_ => Scenario.OnBearing(dorito, WedgeRadius)), jitter: 0.3f, sprint: true);
    }

    private static Vector3 BackUp(Rolls<M5sHustleRolls> rolls, PartyRole role, int floor)
    {
        var baits = role.IsDps() == (floor == 1);
        var (along, across) = FrogCorner[role];
        if (rolls.MiddleBurned(floor))
            return baits
                ? Scenario.Floor(rolls.Rows, along * Scenario.BackUpFrogOffset, across * OutsideBaitAcross)
                : Scenario.Floor(rolls.Rows, along * OutsideWaitAlong, across * OutsideWaitAcross);
        return baits
            ? Scenario.Floor(rolls.Rows, along * InsideBaitAlong, across * InsideBaitAcross)
            : Scenario.Floor(rolls.Rows, 0f, across * InsideWait + along * 0.5f);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
