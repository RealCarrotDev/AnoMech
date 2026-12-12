using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M2s.Venom;
using Scenario = AnoMech.Scenarios.M2s.PoisonSting.M2sPoisonStingScenario;

namespace AnoMech.Scenarios.M2s.PoisonSting;

public sealed class M2sPoisonStingAi : IScenarioAi<Rolls<M2sPoisonStingRolls>>
{
    public string Name => "Supports north in the box and drop north, DPS south; cross the lanes between charges";

    private static readonly Vector3 SupportBox = new(0f, 0f, -3.5f);
    private static readonly Vector3 DpsBox = new(0f, 0f, 3.5f);
    private static readonly Vector3 NorthPocket = new(0f, 0f, -17.5f);
    private static readonly Vector3 SouthPocket = new(0f, 0f, 17.5f);

    public void Run(Rolls<M2sPoisonStingRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(1f, () => ByRole(role => Box(role)));
        for (var round = 0; round < Scenario.PoisonMarkedAt.Length; round++)
        {
            var targets = rolls.PoisonTargets(round);
            var leaveAt = round == 0 ? Scenario.PoisonMarkedAt[0] + 0.2f : Scenario.ChargesResolveAt[round - 1] + 0.1f;
            ai.Move(leaveAt, () => ByRole(role => targets.Contains(role) ? (role.IsDps() ? SouthPocket : NorthPocket) : null), sprint: true);
            ai.Move(Scenario.ChargesResolveAt[round] + 0.1f, () => ByRole(role => targets.Contains(role) ? Box(role) : null), sprint: true);
        }

        ai.Move(Scenario.ChargesResolveAt[^1] + 0.1f, () => ByRole(role => M2sVenomAi.BusterSpot(rolls.KillerSting, role)), jitter: 0.2f);
        var resolves = Scenario.PatternAt + Scenario.PatternResolvesAfter;
        ai.Move(resolves - M2sVenomAi.MoveInBefore, () => ByRole(role => M2sVenomAi.SafeFrom(rolls.Pattern == SpearPattern.Twist, role)), jitter: 0.2f);
        ai.Move(resolves + M2sVenomAi.MoveOutAfter, () => ByRole(role => M2sVenomAi.ReleaseSpot(rolls.Venom.OnEveryone, role)), jitter: 0.2f, sprint: true);
    }

    private static Vector3 Box(PartyRole role) => role.IsDps() ? DpsBox : SupportBox;

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
