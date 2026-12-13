using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M10s.WateryGrave.M10sWateryGraveScenario;

namespace AnoMech.Scenarios.M10s.WateryGrave;

public sealed class M10sWateryGraveAi : IScenarioAi<Rolls<M10sWateryGraveRolls>>
{
    public string Name => "Healers soak the tower. Everyone else waits on Red Hot's side, away from Deep Blue; the fire tether runs Red Hot's wave through the middle, the water tether runs Deep Blue's down his own side, both stretched to the far wall";

    private static readonly Vector2[] Waiting = [new(8f, -14f), new(11f, -12f), new(14f, -10f), new(9f, -9f), new(12f, -7f), new(15f, -5f)];
    private static readonly Vector2 FirstFire = new(-4f, -18f);
    private const float FireReach = 18.5f;
    private const float WaterLane = -11f;
    private const float WaterReach = 16f;
    private const float WaveLead = 5.1f;

    public void Run(Rolls<M10sWateryGraveRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var spots = Enum.GetValues<PartyRole>().ToDictionary(role => role, role => Scenario.Free.Contains(role)
            ? Waiting[Array.IndexOf(Scenario.Free, role)]
            : new Vector2(role == PartyRole.RegenHealer ? -0.8f : 0.8f, 0f));
        ai.Move(0.5f, () => ByRole(rolls, role => spots[role]), jitter: 0.1f, sprint: true);

        var red = Scenario.RedStart;
        var blue = Scenario.BlueStart;
        for (var wave = 0; wave < Scenario.WavesLand.Length; wave++)
        {
            var fire = wave == 0 ? FirstFire : -Vector2.Normalize(red) * FireReach;
            var water = new Vector2(WaterLane, -MathF.Sign(blue.Y) * WaterReach);
            var fireRole = Scenario.FireTarget(rolls, wave);
            var waterRole = Scenario.WaterTarget(rolls, wave);
            ai.Move(Scenario.WavesLand[wave] - WaveLead, () => ByRole(rolls, role => role == fireRole ? fire : role == waterRole ? water : spots[role]), jitter: 0.1f, sprint: true);
            red = Scenario.EndOf(red, fire);
            blue = Scenario.EndOf(blue, water);
        }
    }

    private static IAiMove ByRole(Rolls<M10sWateryGraveRolls> rolls, Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)Scenario.Frame(rolls, at(role))).ToArray()).NaturalOrder();
}
