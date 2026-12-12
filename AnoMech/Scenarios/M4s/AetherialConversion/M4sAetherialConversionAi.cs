using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.AetherialConversion.M4sAetherialConversionScenario;

namespace AnoMech.Scenarios.M4s.AetherialConversion;

public sealed class M4sAetherialConversionAi : IScenarioAi<Rolls<M4sAetherialConversionRolls>>
{
    public string Name => "Fire: north, away from the first tail, then across; water: beside the first dot toward the middle, ride across and back";

    private const float FireX = 5f;
    private const float FireZ = -12f;
    private const float BesideDot = 2f;

    public void Run(Rolls<M4sAetherialConversionRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var first = rolls.FirstSide;
        var fire = rolls.Fire;
        ai.Move(Scenario.TailThrustAt, () => All(fire ? new Vector3(-first * FireX, 0f, FireZ) : new Vector3(first * (Scenario.DotOffset - BesideDot), 0f, 0f)), jitter: 0.1f);
        ai.Move(Scenario.FirstSwitch + 1.7f, () => All(fire ? new Vector3(first * FireX, 0f, FireZ) : new Vector3(-first * (Scenario.DotOffset - BesideDot), 0f, 0f)), jitter: 0.1f);
    }

    private static IAiMove All(Vector3 at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)new Vector2(at.X, at.Z)).ToArray()).NaturalOrder();
}
