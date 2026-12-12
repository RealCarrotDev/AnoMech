using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M3s.FusesOfFury.M3sFusesOfFuryScenario;

namespace AnoMech.Scenarios.M3s.FusesOfFury;

public sealed class M3sFusesOfFuryAi : IScenarioAi<Rolls<M3sFusesOfFuryRolls>>
{
    public string Name => "Wait out both sets of bombs in the middle, then stand behind Brute Bomber where only your own clone reaches";

    private const float Margin = 1.5f;
    private const float Reach = 13f;
    private const float Step = 0.5f;
    private const float MistHalfAngle = MathF.PI / 4f;

    public void Run(Rolls<M3sFusesOfFuryRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var first = Enumerable.Range(0, 2).Select(c => Scenario.FirstLariat(rolls, c)).ToArray();
        var second = Enumerable.Range(0, 2).Select(c => Scenario.SecondLariat(rolls, c)).ToArray();
        var mist = Vector3.Normalize(-Scenario.BothHitCorner(rolls));

        ai.Move(Scenario.BombsAppear + 0.5f, () => ByRole(_ => Vector3.Zero), jitter: 0.2f);
        ai.Move(Scenario.LongGoesOff + 0.3f, () => ByRole(role =>
        {
            var own = rolls.ChainedToFirst(role) ? 0 : 1;
            return Best(p => InMist(mist, p) && Inside(first[own], M3sLariatCombo.FirstLength, p) && Outside(first[1 - own], M3sLariatCombo.FirstLength, p), (int)role);
        }), jitter: 0.1f);
        ai.Move(Scenario.FirstLariatAt + Scenario.FirstLariatCast + 0.2f, () => ByRole(role =>
            Best(p => second.All(box => Outside(box, M3sLariatCombo.SecondLength, p)), (int)role)), jitter: 0.2f, sprint: true);
    }

    private static bool InMist(Vector3 rear, Vector3 p) => Ring(p).All(q => q.Length() > 0.5f
        && MathF.Acos(Math.Clamp(Vector3.Dot(Vector3.Normalize(q), rear), -1f, 1f)) < MistHalfAngle);

    private static bool Inside(Placement box, float length, Vector3 p)
        => Ring(p).All(q => M3sLariatCombo.Hits(box, length, q));

    private static bool Outside(Placement box, float length, Vector3 p)
        => Ring(p).All(q => !M3sLariatCombo.Hits(box, length, q));

    private static Vector3[] Ring(Vector3 p) =>
        [p, p + new Vector3(Margin, 0f, 0f), p - new Vector3(Margin, 0f, 0f), p + new Vector3(0f, 0f, Margin), p - new Vector3(0f, 0f, Margin)];

    private static Vector3? Best(Func<Vector3, bool> ok, int slot)
    {
        var spots = new List<Vector3>();
        for (var x = -Reach; x <= Reach; x += Step)
            for (var z = -Reach; z <= Reach; z += Step)
                if (ok(new Vector3(x, 0f, z))) spots.Add(new Vector3(x, 0f, z));
        if (spots.Count == 0) return null;
        var centre = spots.Aggregate(Vector3.Zero, (a, b) => a + b) / spots.Count;
        return spots.OrderBy(s => Vector3.Distance(s, centre)).First();
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
