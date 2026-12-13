using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M11s.OrbitalOmen.M11sOrbitalOmenScenario;

namespace AnoMech.Scenarios.M11s.OrbitalOmen;

public sealed class M11sOrbitalOmenAi : IScenarioAi<Rolls<M11sOrbitalOmenRolls>>
{
    public string Name => "Wait to the Tyrant's side, off the first row and column; once Fire and Fury lands, run into the first intersection and stay";

    private const float Margin = 0.8f;
    private const float LeaveAfter = 0.1f;

    public void Run(Rolls<M11sOrbitalOmenRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var first = new Vector2(rolls.ColumnX(0), rolls.RowZ(0));
        var wait = WaitSpot(rolls, first);
        ai.Move(0.5f, () => Everyone(wait), jitter: 0.2f, sprint: true);
        ai.Move(Scenario.FuryLands + LeaveAfter, () => Everyone(first), jitter: 0.2f, sprint: true);
    }

    private static Vector2 WaitSpot(Rolls<M11sOrbitalOmenRolls> rolls, Vector2 first)
    {
        var best = Vector2.Zero;
        var bestDistance = float.MaxValue;
        for (var x = -19f; x <= 19f; x += 0.5f)
        for (var z = -19f; z <= 19f; z += 0.5f)
        {
            var at = new Vector2(x, z);
            if (MathF.Abs(x) - MathF.Abs(z) < 2f) continue;
            if (InSet(rolls, 0, at)) continue;
            if (!PathClear(rolls, at, first)) continue;
            var distance = Vector2.Distance(at, first);
            if (distance >= bestDistance) continue;
            best = at;
            bestDistance = distance;
        }
        return best;
    }

    private static bool PathClear(Rolls<M11sOrbitalOmenRolls> rolls, Vector2 from, Vector2 to)
    {
        var leave = Scenario.FuryLands + LeaveAfter;
        for (var set = 1; set < Scenario.SetLands.Length; set++)
        {
            var travelled = (Scenario.SetLands[set] - leave) * AiManager.SprintSpeed;
            var distance = Vector2.Distance(from, to);
            var at = travelled >= distance ? to : from + (to - from) * (travelled / distance);
            if (InSet(rolls, set, at)) return false;
        }
        return true;
    }

    private static bool InSet(Rolls<M11sOrbitalOmenRolls> rolls, int set, Vector2 at) =>
        MathF.Abs(at.X - rolls.ColumnX(set)) < Scenario.HalfWidth + Margin || MathF.Abs(at.Y - rolls.RowZ(set)) < Scenario.HalfWidth + Margin;

    private static IAiMove Everyone(Vector2 at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)at).ToArray()).NaturalOrder();
}
