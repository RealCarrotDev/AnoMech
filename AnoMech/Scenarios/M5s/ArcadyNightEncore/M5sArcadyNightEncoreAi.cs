using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using GetDown = AnoMech.Scenarios.M5s.M5sGetDown;
using Scenario = AnoMech.Scenarios.M5s.ArcadyNightEncore.M5sArcadyNightEncoreScenario;

namespace AnoMech.Scenarios.M5s.ArcadyNightEncore;

public sealed class M5sArcadyNightEncoreAi : IScenarioAi<Rolls<M5sArcadyNightEncoreRolls>>
{
    public string Name => "Supports north, DPS south; out and in by turns; whoever the cone took steps onto a same-role neighbour; then hug the middle on the far side of each sweep";

    private const float Out = 8f;
    private const float In = 3f;
    private const float AfterBeat = 0.25f;
    private const float DanceSide = 3f;

    public void Run(Rolls<M5sArcadyNightEncoreRolls> rolls, SimWorld world)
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
        ai.Move(GetDown.Proteans[^1] + GetDown.RepeatAfter + AfterBeat, () => ByRole(_ => DanceSpot(rolls, 0)), jitter: 0.2f, sprint: true);
        for (var c = 1; c < Scenario.Cleaves; c++)
        {
            var cleave = c;
            ai.Move(Scenario.Cleave(c - 1) + 0.1f, () => ByRole(_ => DanceSpot(rolls, cleave)), jitter: 0.2f, sprint: true);
        }
    }

    private static Vector3 DanceSpot(Rolls<M5sArcadyNightEncoreRolls> rolls, int cleave) =>
        GetDown.OnBearing(rolls.CleaveBearing(cleave) + MathF.PI, DanceSide);

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
