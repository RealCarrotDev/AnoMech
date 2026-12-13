using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M12s.Act1.M12sAct1Scenario;

namespace AnoMech.Scenarios.M12s.Act1;

public sealed class M12sAct1Ai : IScenarioAi<Rolls<M12sAct1Rolls>>
{
    public string Name => "Walk the spotlights across toward the arm's side, then get behind its cleave: the stacking role in the north corner with cells aimed out, the spreading role down the wall with cells aimed at it. Then the party stacks in the small gap by that wall and the tanks share the far wall's gap";

    private static readonly float[] WalkX = [-12f, -5f, 2f, 9f];
    private const float WalkZ = -6f;

    private static readonly Vector2 StackSpot = new(17f, -12f);
    private static readonly Vector2[] SpreadSpots = [new(17f, -3.5f), new(17f, 4f), new(17f, 11.5f), new(11f, 8f)];
    private static readonly Vector2 StackAim = new(1f, -1f);
    private static readonly Vector2[] SpreadAims = [new(1f, 0f), new(1f, 0f), new(1f, 0f), new(0f, 1f)];
    private static readonly Vector2 PartyGap = new(19.5f, -0.3f);
    private static readonly Vector2 TankGap = new(19.3f, -11.5f);

    public void Run(Rolls<M12sAct1Rolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var side = rolls.Side;
        ai.Move(0.5f, () => Everyone(new Vector2(side * WalkX[0], WalkZ)), jitter: 0.2f, sprint: true);
        for (var set = 0; set < Scenario.SpotlightLands.Length - 1; set++)
        {
            var next = new Vector2(side * WalkX[set + 1], WalkZ);
            ai.Move(Scenario.SpotlightMarked(set) + 0.1f, () => Everyone(next), jitter: 0.2f, sprint: true);
        }

        foreach (var role in Enum.GetValues<PartyRole>())
        {
            var r = role;
            var spreads = Scenario.Spreads(role, rolls.SupportsSpread);
            var rank = Enum.GetValues<PartyRole>().Where(o => Scenario.Spreads(o, rolls.SupportsSpread) == spreads).ToList().IndexOf(role);
            var spot = spreads ? SpreadSpots[rank] : StackSpot;
            var aim = spreads ? SpreadAims[rank] : StackAim;
            var at = new Vector2(side * spot.X, spot.Y);
            var aimRotation = MathF.Atan2(side * aim.X, aim.Y);
            var facing = aimRotation - rolls.CellOffset((int)role);
            ai.Move(Scenario.SpotlightMarked(Scenario.SpotlightLands.Length - 1) + 0.1f,
                () => AiMove.Create(Enum.GetValues<PartyRole>().Select(o => o == r ? (Vector2?)at : null).ToArray()).NaturalOrder(),
                jitter: 0.2f, sprint: true, facing: facing);
        }

        var party = new Vector2(side * PartyGap.X, PartyGap.Y);
        var tankSpot = new Vector2(-side * TankGap.X, TankGap.Y);
        ai.Move(Scenario.CellsLand + 0.2f, () => AiMove.Create(Enum.GetValues<PartyRole>()
            .Select(o => (Vector2?)(o is PartyRole.MainTank or PartyRole.OffTank ? tankSpot : party)).ToArray()).NaturalOrder(), jitter: 0.2f, sprint: true);
    }

    private static IAiMove Everyone(Vector2 at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)at).ToArray()).NaturalOrder();
}
