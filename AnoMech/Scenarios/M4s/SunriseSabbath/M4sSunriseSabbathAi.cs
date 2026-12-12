using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.SunriseSabbath.M4sSunriseSabbathScenario;

namespace AnoMech.Scenarios.M4s.SunriseSabbath;

public sealed class M4sSunriseSabbathAi : IScenarioAi<Rolls<M4sSunriseSabbathRolls>>
{
    public string Name => "Due charges hug the cannon of the other charge on the side away from the towers; the rest pair up in the towers";

    private const float BaitRadius = 14.6f;
    private const float BaitSlide = 0.25f;
    private const float SoakRadius = 12.5f;

    private static readonly float[] SetupAt = [18.0f, 33.0f];
    private const float GatherAt = 6.0f;
    private const float DodgeAt = 25.4f;

    public void Run(Rolls<M4sSunriseSabbathRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(GatherAt, () => ByRole(_ => Vector3.Zero), jitter: 0.3f);
        for (var r = 0; r < 2; r++)
        {
            var spots = Spots(rolls, r);
            ai.Move(SetupAt[r], () => ByRole(role => spots[role]), jitter: 0.1f, sprint: true);
        }
        var dodge = rolls.SidesCleaved ? Vector3.Zero : new Vector3(12f, 0f, 0f);
        ai.Move(DodgeAt, () => ByRole(_ => dodge), jitter: 0.3f, sprint: true);
    }

    private static Dictionary<PartyRole, Vector3> Spots(Rolls<M4sSunriseSabbathRolls> rolls, int round)
    {
        var spots = new Dictionary<PartyRole, Vector3>();
        var roles = Enum.GetValues<PartyRole>();
        var due = roles.Where(r => rolls.Charges.TryGet(r, out var c) && c.Short == (round == 0)).ToList();
        foreach (var positron in new[] { true, false })
        {
            var baiters = due.Where(r => rolls.Charges.TryGet(r, out var c) && c.Positron == positron).ToList();
            var cannons = Enumerable.Range(0, 4).Where(i => rolls.CannonPositron(round, i) != positron).ToList();
            for (var k = 0; k < baiters.Count && k < cannons.Count; k++)
                spots[baiters[k]] = BaitSpot(Scenario.Cannons[cannons[k]], rolls.TowersAcross(round));
        }
        var towers = Scenario.TowerSpots(rolls, round);
        var soakers = roles.Where(r => !due.Contains(r)).ToList();
        for (var k = 0; k < soakers.Count; k++)
            spots[soakers[k]] = towers[k / 2] * (SoakRadius / Scenario.ArenaRadius);
        return spots;
    }

    private static Vector3 BaitSpot(Vector3 cannon, bool towersAcross)
    {
        var free = towersAcross ? new Vector3(0f, 0f, MathF.Sign(cannon.Z)) : new Vector3(MathF.Sign(cannon.X), 0f, 0f);
        return Vector3.Normalize(Vector3.Normalize(cannon) + free * BaitSlide) * BaitRadius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
