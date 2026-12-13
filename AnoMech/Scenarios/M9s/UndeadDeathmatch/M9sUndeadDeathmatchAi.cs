using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M9s.UndeadDeathmatch.M9sUndeadDeathmatchScenario;

namespace AnoMech.Scenarios.M9s.UndeadDeathmatch;

public sealed class M9sUndeadDeathmatchAi : IScenarioAi<Rolls<M9sUndeadDeathmatchRolls>>
{
    public string Name => "Light party 1 north, light party 2 south; after each Sanguine Scratch step 22.5° on with the bat, then onto the bat for the donut or onto the boss for the circle";

    public void Run(Rolls<M9sUndeadDeathmatchRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var turn = rolls.Turn;
        ai.Move(0.5f, () => ByRole(role => Spot(role, turn, 1)), jitter: 0.2f, sprint: true);
        for (var set = 0; set < Scenario.ScratchSets - 1; set++)
        {
            var next = set + 2;
            ai.Move(Scenario.ScratchLands(set) + 0.1f, () => ByRole(role => Spot(role, turn, next)), jitter: 0.2f);
        }
        if (!rolls.Donut)
            ai.Move(Scenario.ScratchLands(Scenario.ScratchSets - 1) + 0.1f, () => ByRole(_ => Vector3.Zero), jitter: 0.3f, sprint: true);
    }

    private static Vector3 Spot(PartyRole role, float turn, int steps) =>
        Scenario.AtBearing(Home(role) + turn * steps * Scenario.Step, Scenario.PathRadius);

    private static float Home(PartyRole role) => role is PartyRole.MainTank or PartyRole.RegenHealer or PartyRole.MeleeDpsA or PartyRole.PhysRangedDps ? 0f : MathF.PI;

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
