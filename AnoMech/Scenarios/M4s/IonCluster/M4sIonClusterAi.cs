using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.IonCluster.M4sIonClusterScenario;

namespace AnoMech.Scenarios.M4s.IonCluster;

public sealed class M4sIonClusterAi : IScenarioAi<Rolls<M4sIonClusterRolls>>
{
    public string Name => "Sprint to the spared column; for each stream stand behind your tank in the other charge, then take the static debuff spots";

    public void Run(Rolls<M4sIonClusterRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var x = Scenario.Column(rolls);
        ai.Move(Scenario.ChargesAt + 0.5f, () => ByRole(_ => new Vector3(0f, 0f, 3f)), jitter: 0.2f);
        ai.Move(Scenario.AimAt + 0.2f, () => ByRole(role => new Vector3(x, 0f, rolls.Positron(role) ? -4f : 4f)), jitter: 0.2f, sprint: true);

        for (var s = 0; s < Scenario.StreamsLand.Length; s++)
        {
            var stream = s;
            var before = s == 0 ? Scenario.ToColumn + 0.3f : Scenario.StreamsLand[s - 1] + Scenario.CurrentsAfter + 0.3f;
            ai.Move(before, () => ByRole(role => StreamSpot(rolls, stream, role, x)), jitter: 0.1f);
            ai.Move(Scenario.StreamsLand[s] + 0.2f, () => ByRole(role => JobSpot(rolls, stream, role, x)), jitter: 0.05f);
        }
    }

    private static Vector3 StreamSpot(Rolls<M4sIonClusterRolls> rolls, int stream, PartyRole role, float x)
    {
        var d = rolls.Side(stream, role);
        var group = rolls.Group(rolls.Positron(role)).Where(r => !r.IsTank()).ToList();
        if (role.IsTank()) return new Vector3(x, 0f, 2f * d);
        return group.IndexOf(role) switch
        {
            0 => new Vector3(x - 2.5f, 0f, 5f * d),
            1 => new Vector3(x + 2.5f, 0f, 5f * d),
            _ => new Vector3(x, 0f, 7f * d),
        };
    }

    private static Vector3 JobSpot(Rolls<M4sIonClusterRolls> rolls, int stream, PartyRole role, float x)
    {
        var d = rolls.Side(stream, role);
        switch (rolls.Job(stream, role))
        {
            case IonJob.Current: return new Vector3(x, 0f, 5f * d);
            case IonJob.Collider: return new Vector3(x, 0f, 6f * d);
        }
        var conductors = rolls.Group(rolls.Positron(role)).Where(r => rolls.Job(stream, r) == IonJob.Conductor).ToList();
        return new Vector3(x + (conductors.IndexOf(role) == 0 ? -2.5f : 2.5f), 0f, 2.5f * d);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
