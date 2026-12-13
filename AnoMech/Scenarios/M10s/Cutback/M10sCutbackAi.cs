using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M10s.Cutback.M10sCutbackScenario;

namespace AnoMech.Scenarios.M10s.Cutback;

public sealed class M10sCutbackAi : IScenarioAi<Rolls<M10sCutbackRolls>>
{
    public string Name => "Stack between the fire corner and Red Hot to aim the safe cone at the opposite corner, run through him into it, then take each Pyrotation a step further down the cone";

    private static readonly float[] Steps = [1f, -6f, -13f, -20f];

    public void Run(Rolls<M10sCutbackRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var corner = Scenario.Toward(rolls.FireCorner);
        ai.Move(0.5f, () => Everyone(corner * 12f), jitter: 0.2f, sprint: true);
        ai.Move(Scenario.CutbackLands + 0.1f, () => Everyone(corner * Steps[0]), jitter: 0.2f, sprint: true);
        for (var i = 1; i < Steps.Length; i++)
        {
            var at = corner * Steps[i];
            ai.Move(Scenario.PyrotationHits[i - 1] + 0.1f, () => Everyone(at), jitter: 0.2f, sprint: true);
        }
    }

    private static IAiMove Everyone(Vector3 at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)new Vector2(at.X, at.Z)).ToArray()).NaturalOrder();
}
