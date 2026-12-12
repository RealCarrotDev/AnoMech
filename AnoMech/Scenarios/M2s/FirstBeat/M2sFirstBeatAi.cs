using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M2s.StageCombo;
using Scenario = AnoMech.Scenarios.M2s.FirstBeat.M2sFirstBeatScenario;

namespace AnoMech.Scenarios.M2s.FirstBeat;

public sealed class M2sFirstBeatAi : IScenarioAi<Rolls<M2sFirstBeatRolls>>
{
    public string Name => "Fewest hearts take each tower, four on two hearts share Heartsick";

    private const float OutOfLoveseeker = 13f;
    private const float StackDistance = 13f;

    public void Run(Rolls<M2sFirstBeatRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        M2sStageComboAi.Dodge(ai, rolls.FirstCombo, Scenario.FirstComboAt);
        ai.Move(Scenario.FirstComboAt + M2sStageComboScenario.LastHitAfter + 0.3f, () => Everyone(Vector3.Zero));

        foreach (var (wave, soakers) in TowerSoakers(rolls))
        {
            var castAt = Scenario.TowerWavesAt[wave];
            ai.Move(castAt + 0.2f, () => ByRole(role => soakers.TryGetValue(role, out var tower) ? tower : null), sprint: true);
        }

        ai.Move(Scenario.LoveseekerAt + 0.2f, () => ByRole(role => ClockSpot(role, OutOfLoveseeker)), sprint: true);
        ai.Move(Scenario.HeartsickMarkedAt + 0.2f, () => HeartsickStack(world, rolls), sprint: true);
        M2sStageComboAi.Dodge(ai, rolls.SecondCombo, Scenario.SecondComboAt);
    }

    private static List<(int Wave, Dictionary<PartyRole, Vector3> Soakers)> TowerSoakers(Rolls<M2sFirstBeatRolls> rolls)
    {
        var hearts = Enum.GetValues<PartyRole>().ToDictionary(r => r, r => rolls.StartingHearts[(int)r]);
        var previous = new HashSet<PartyRole>();
        var plan = new List<(int, Dictionary<PartyRole, Vector3>)>();
        for (var wave = 0; wave < Scenario.TowerWaves.Length; wave++)
        {
            var soakers = new Dictionary<PartyRole, Vector3>();
            foreach (var tower in Scenario.Towers(rolls.TowersMirrored, wave))
            {
                var soaker = hearts.Keys
                    .Where(r => !previous.Contains(r) && !soakers.ContainsKey(r))
                    .OrderBy(r => hearts[r])
                    .ThenBy(r => (int)r)
                    .First();
                soakers[soaker] = tower;
                hearts[soaker]++;
            }
            previous = [.. soakers.Keys];
            plan.Add((wave, soakers));
        }
        return plan;
    }

    private static IAiMove HeartsickStack(SimWorld world, Rolls<M2sFirstBeatRolls> rolls)
    {
        var target = Scenario.HeartsickTarget(world, rolls.HeartsickPick);
        var targetRole = (target as ISimPartyMember)?.Role;
        var stackers = world.Party.ActiveMembers()
            .Where(m => m.IsAlive() && M2sHearts.Of(m) <= 2 && m != target)
            .OrderBy(m => M2sHearts.Of(m))
            .ThenBy(m => (m as ISimPartyMember)?.Role)
            .Take(3)
            .Select(m => (m as ISimPartyMember)?.Role)
            .Append(targetRole)
            .ToHashSet();
        return ByRole(role => stackers.Contains(role) ? new Vector3(0f, 0f, -StackDistance) : new Vector3(0f, 0f, StackDistance));
    }

    private static Vector3 ClockSpot(PartyRole role, float radius)
    {
        var theta = (int)role * MathF.PI / 4f;
        return new Vector3(MathF.Sin(theta), 0f, -MathF.Cos(theta)) * radius;
    }

    private static IAiMove Everyone(Vector3 spot) => ByRole(_ => spot);

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
