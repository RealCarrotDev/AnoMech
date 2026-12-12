using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M3s.TagTeam.M3sTagTeamScenario;

namespace AnoMech.Scenarios.M3s.TagTeam;

public sealed class M3sTagTeamAi : IScenarioAi<Rolls<M3sTagTeamRolls>>
{
    public string Name => "Stand where only your own clone's Lariat reaches, then in the quarter both first Lariats hit";

    private const float Margin = 2f;
    private const float Reach = 13f;
    private const float Step = 1f;

    public void Run(Rolls<M3sTagTeamRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var first = Enumerable.Range(0, 2).Select(c => M3sLariatCombo.First(Scenario.CloneSpot(rolls, c), Scenario.RightFist(rolls, c))).ToArray();
        var second = Enumerable.Range(0, 2).Select(c => M3sLariatCombo.Second(Scenario.CloneSpot(rolls, c), Scenario.RightFist(rolls, c))).ToArray();

        ai.Move(Scenario.ChainsAt + 0.5f, () => ByRole(role =>
        {
            var own = rolls.ChainedToFirst(role) ? 0 : 1;
            return Best(p => Inside(first[own], M3sLariatCombo.FirstLength, p) && Outside(first[1 - own], M3sLariatCombo.FirstLength, p), (int)role);
        }), jitter: 0.2f);
        ai.Move(Scenario.FirstLariatAt + Scenario.FirstLariatCast + 0.2f, () => ByRole(role =>
            Best(p => second.All(box => Outside(box, M3sLariatCombo.SecondLength, p)), (int)role)), jitter: 0.2f, sprint: true);
    }

    private static bool Inside(AnoMech.Core.Game.Placement box, float length, Vector3 p)
        => Ring(p).All(q => M3sLariatCombo.Hits(box, length, q));

    private static bool Outside(AnoMech.Core.Game.Placement box, float length, Vector3 p)
        => Ring(p).All(q => !M3sLariatCombo.Hits(box, length, q));

    private static Vector3[] Ring(Vector3 p) =>
        [p, p + new Vector3(Margin, 0f, 0f), p - new Vector3(Margin, 0f, 0f), p + new Vector3(0f, 0f, Margin), p - new Vector3(0f, 0f, Margin)];

    private static Vector3? Best(Func<Vector3, bool> ok, int slot)
    {
        var spots = new System.Collections.Generic.List<Vector3>();
        for (var x = -Reach; x <= Reach; x += Step)
            for (var z = -Reach; z <= Reach; z += Step)
                if (ok(new Vector3(x, 0f, z))) spots.Add(new Vector3(x, 0f, z));
        if (spots.Count == 0) return null;
        var centre = spots.Aggregate(Vector3.Zero, (a, b) => a + b) / spots.Count;
        var angle = slot * MathF.PI / 4f;
        var spread = centre + new Vector3(MathF.Sin(angle), 0f, MathF.Cos(angle)) * 1.5f;
        return spots.OrderBy(s => Vector3.Distance(s, spread)).First();
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
