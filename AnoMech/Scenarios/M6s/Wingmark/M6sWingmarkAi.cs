using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M6s.Wingmark.M6sWingmarkScenario;

namespace AnoMech.Scenarios.M6s.Wingmark;

public sealed class M6sWingmarkAi : IScenarioAi<Rolls<M6sWingmarkRolls>>
{
    public string Name => "Face the open corner 34 out from your Color Clash spot: light parties on the two walls, or pairs with the OT pair deepest, MT pair inside and healers on the walls";

    public void Run(Rolls<M6sWingmarkRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var corner = rolls.SafeCorner.RadiansFromNorth;
        var rotation = M6sWingmarkLayout.Launch(Vector3.Zero, corner).Rotation;
        ai.Move(0.5f, () => ByRole(role => Flat(new Vector3(MathF.Sin((int)role * MathF.PI / 4f), 0f, -MathF.Cos((int)role * MathF.PI / 4f)) * 6f)), jitter: 0.2f);
        ai.Move(Scenario.SummonsAppear + 0.5f,
            () => ByRole(role => Flat(M6sWingmarkLayout.Launch(M6sWingmarkLayout.Landing(role, rolls.Pairs, corner), corner).From)),
            jitter: 0.2f, sprint: true, facing: rotation);
    }

    private static Vector2 Flat(Vector3 v) => new(v.X, v.Z);

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
