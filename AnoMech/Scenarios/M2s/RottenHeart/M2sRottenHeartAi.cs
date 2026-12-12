using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M2s.Venom;
using Scenario = AnoMech.Scenarios.M2s.RottenHeart.M2sRottenHeartScenario;

namespace AnoMech.Scenarios.M2s.RottenHeart;

public sealed class M2sRottenHeartAi : IScenarioAi<Rolls<M2sRottenHeartRolls>>
{
    public string Name => "Clock spots; each pair meets in the middle seven seconds before its debuffs run out";

    private const float ClockRadius = 12f;
    private const float MeetBefore = 7.2f;
    private const float StayFor = 0.5f;

    public void Run(Rolls<M2sRottenHeartRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(1f, () => ByRole(role => M2sVenomAi.BusterSpot(rolls.KillerSting, role)), jitter: 0.2f);
        ai.Move(Scenario.BusterHitsAt + 0.3f, () => ByRole(role => Clock(role)));
        for (var pair = 0; pair < Scenario.Durations.Length; pair++)
        {
            var (a, b) = rolls.Pair(pair);
            var meetAt = Scenario.DebuffsAt + Scenario.Durations[pair] - MeetBefore;
            ai.Move(meetAt - 3f, () => ByRole(role => role == a || role == b ? Vector3.Zero : null), jitter: 0f, arrivalTime: meetAt);
            ai.Move(meetAt + StayFor, () => ByRole(role => role == a || role == b ? Clock(role) : null));
        }
    }

    private static Vector3 Clock(PartyRole role)
    {
        var r = (int)role * MathF.PI / 4f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * ClockRadius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
