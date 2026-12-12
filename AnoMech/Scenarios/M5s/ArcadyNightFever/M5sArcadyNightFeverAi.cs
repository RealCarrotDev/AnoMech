using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using GetDown = AnoMech.Scenarios.M5s.M5sGetDown;
using Scenario = AnoMech.Scenarios.M5s.ArcadyNightFever.M5sArcadyNightFeverScenario;

namespace AnoMech.Scenarios.M5s.ArcadyNightFever;

public sealed class M5sArcadyNightFeverAi : IScenarioAi<Rolls<M5sArcadyNightFeverRolls>>
{
    public string Name => "Supports north, DPS south; out and in by turns; whoever the cone took steps onto a same-role neighbour; then line up by Wavelength timer and cross the middle";

    private const float Out = 8f;
    private const float In = 3f;
    private const float AfterBeat = 0.25f;
    private const float DanceSide = 3f;

    public void Run(Rolls<M5sArcadyNightFeverRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => GetDown.OnBearing(GetDown.SlotBearing(role), Out)), jitter: 0.2f);
        for (var k = 1; k <= GetDown.Proteans.Length; k++)
        {
            var next = k;
            var radius = k % 2 == 0 ? Out : In;
            var dodger = rolls.Target(k - 1);
            ai.Move(GetDown.Proteans[k - 1] + AfterBeat, () => ByRole(role => GetDown.OnBearing(
                role == dodger ? GetDown.NeighbourBearing(role) : GetDown.SlotBearing(role),
                next == GetDown.Proteans.Length ? In : radius)), jitter: 0.2f, sprint: true);
        }
        ai.Move(GetDown.Proteans[^1] + GetDown.RepeatAfter + AfterBeat, () => ByRole(role => DanceSpot(rolls, role, 0)), jitter: 0.2f, sprint: true);
        for (var c = 1; c < Scenario.Cleaves; c++)
        {
            var cleave = c;
            ai.Move(Scenario.Cleave(c - 1) + 0.15f, () => ByRole(role => DanceSpot(rolls, role, cleave)), jitter: 0.2f, sprint: true);
        }
    }

    private static Vector3 DanceSpot(Rolls<M5sArcadyNightFeverRolls> rolls, PartyRole role, int cleave)
    {
        var hit = Enumerable.Range(0, 8).First(h => rolls.Target(h) == role);
        var row = -7.5f + 5f * Scenario.Pair(hit);
        return new Vector3(rolls.CleaveEast(cleave) ? -DanceSide : DanceSide, 0f, row);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
