using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.TwilightSabbath.M4sTwilightSabbathScenario;

namespace AnoMech.Scenarios.M4s.TwilightSabbath;

public sealed class M4sTwilightSabbathAi : IScenarioAi<Rolls<M4sTwilightSabbathRolls>>
{
    public string Name => "Bait Wicked Fire together in the middle, run to the quarter the first replicas spare, then to the second quarter's side or middle";

    private const float BaitAt = 9.5f;
    private const float LeaveAt = 13.6f;
    private const float SecondAt = 17.4f;
    private const float QuarterRadius = 12.5f;

    public void Run(Rolls<M4sTwilightSabbathRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(BaitAt, () => All(Vector3.Zero), jitter: 0.3f);
        ai.Move(LeaveAt, () => All(Scenario.SafeQuarter(rolls, 0) * QuarterRadius), jitter: 0.1f, sprint: true);
        ai.Move(SecondAt, () => All(SecondSpot(rolls)), jitter: 0.1f);
    }

    private static Vector3 SecondSpot(Rolls<M4sTwilightSabbathRolls> rolls)
    {
        var q = Scenario.SafeQuarter(rolls, 1);
        var x = MathF.Sign(q.X);
        var z = MathF.Sign(q.Z);
        return rolls.SidesCleaved ? new Vector3(x * 2.5f, 0f, z * 11f) : new Vector3(x * 12f, 0f, z * 5f);
    }

    private static IAiMove All(Vector3 at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)new Vector2(at.X, at.Z)).ToArray()).NaturalOrder();
}
