using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M2s.Venom;
using Scenario = AnoMech.Scenarios.M2s.SecondBeat.M2sSecondBeatScenario;

namespace AnoMech.Scenarios.M2s.SecondBeat;

public sealed class M2sSecondBeatAi : IScenarioAi<Rolls<M2sSecondBeatRolls>>
{
    public string Name => "No hearts stack together and walk the puddles clockwise; one heart wait south, then spread or soak";

    private const float PathRadius = 15f;
    private static readonly float[] PathBearings = [270f, 300f, 330f, 0f, 30f];
    private static readonly Vector3 OneHeartWait = new(0f, 0f, 10f);
    private static readonly Vector3 NoHeartsAfterPuddles = new(13f, 0f, -6f);
    private static readonly Vector3[] HeartsoreSpots = [new(-10f, 0f, 10f), new(10f, 0f, 10f)];
    private const float SoakAt = 38.5f;

    public void Run(Rolls<M2sSecondBeatRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var noHearts = rolls.NoHearts;
        var heartsore = rolls.HeartsoreTargets.ToList();
        var soakers = rolls.TowerSoakers.ToList();
        var towers = Scenario.Towers(rolls.TowersNorthSouth);

        ai.Move(Scenario.HeartsAt + 0.5f, () => ByRole(role => noHearts.Contains(role) ? PathSpot(0) : OneHeartWait), sprint: true);
        for (var step = 1; step < PathBearings.Length; step++)
        {
            var spot = PathSpot(step);
            ai.Move(Scenario.PuddlesAt[step - 1] + 0.1f, () => ByRole(role => noHearts.Contains(role) ? spot : null), sprint: true);
        }
        ai.Move(Scenario.PuddlesAt[^1] + 0.1f, () => ByRole(role => noHearts.Contains(role) ? NoHeartsAfterPuddles : null), sprint: true);

        ai.Move(Scenario.HeartsoreMarkedAt + 0.2f, () => ByRole(role => heartsore.IndexOf(role) is var i and >= 0 ? HeartsoreSpots[i] : null));
        ai.Move(SoakAt, () => ByRole(role => soakers.IndexOf(role) is var i and >= 0 ? towers[i] : null), sprint: true);

        var resolves = Scenario.PatternAt + Scenario.PatternResolvesAfter;
        ai.Move(resolves - M2sVenomAi.MoveInBefore, () => ByRole(role => M2sVenomAi.SafeFrom(rolls.Twist, role)), jitter: 0.2f, sprint: true);
        ai.Move(resolves + M2sVenomAi.MoveOutAfter, () => ByRole(role => M2sVenomAi.ReleaseSpot(!rolls.DropOfLove, role)), jitter: 0.2f, sprint: true);
    }

    private static Vector3 PathSpot(int step)
    {
        var r = PathBearings[step] * MathF.PI / 180f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * PathRadius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
