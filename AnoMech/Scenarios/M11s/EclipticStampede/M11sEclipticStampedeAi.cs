using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M11s.EclipticStampede.M11sEclipticStampedeScenario;

namespace AnoMech.Scenarios.M11s.EclipticStampede;

public sealed class M11sEclipticStampedeAi : IScenarioAi<Rolls<M11sEclipticStampedeRolls>>
{
    public string Name => "Ranged north and healers south outside; prey drop along the north and south walls; the rest bait clockwise from under the boss; towers by the clockwise and counterclockwise groups; tethers stretch into a #";

    private static readonly Dictionary<PartyRole, Vector2> Outside = new()
    {
        [PartyRole.PhysRangedDps] = new(-12f, -12f), [PartyRole.CasterDps] = new(12f, -12f),
        [PartyRole.ShieldHealer] = new(-12f, 12f), [PartyRole.RegenHealer] = new(12f, 12f),
    };

    public void Run(Rolls<M11sEclipticStampedeRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var all = Enum.GetValues<PartyRole>();

        var furthest = Outside.Keys.OrderBy(r => (int)r).ToList();
        var prey = S.PreyCombos[rolls.PreyPick].Select(i => furthest[i]).ToList();
        var northPrey = prey.OrderBy(r => Outside[r].Y).ThenBy(r => (int)r).First();
        var southPrey = prey.First(r => r != northPrey);
        var sN = rolls.MeteorsNorthEast ? -1f : 1f;
        Vector2 Chain(PartyRole r, int k) => r == northPrey
            ? new Vector2(sN * (15f - 6f * k), -18f)
            : new Vector2(-sN * (15f - 6f * k), 18f);
        Vector2 Inward(PartyRole r) => r == northPrey ? new Vector2(-sN * 13f, -11f) : new Vector2(sN * 13f, 11f);

        var nonPrey = all.Where(r => !prey.Contains(r)).ToList();
        var ring = new List<Vector2> { Vector2.Zero };
        for (var k = 0; k < 5; k++)
        {
            var b = k * MathF.PI / 3f;
            ring.Add(new Vector2(MathF.Sin(b), -MathF.Cos(b)) * 7.5f);
        }

        var weighty = S.WeightyCombos[rolls.WeightyCorners];
        int[] cw = [0, 1, 2, 3], ccw = [3, 2, 1, 0];
        var towerOf = new Dictionary<PartyRole, int>
        {
            [PartyRole.MainTank] = cw.First(c => !weighty.Contains(c)),
            [PartyRole.OffTank] = ccw.First(c => !weighty.Contains(c)),
            [PartyRole.MeleeDpsA] = ccw.First(weighty.Contains),
            [PartyRole.MeleeDpsB] = ccw.First(weighty.Contains),
        };
        foreach (var r in Outside.Keys.Where(r => !prey.Contains(r)))
            towerOf[r] = cw.First(weighty.Contains);

        var tetheredTower = new Dictionary<PartyRole, int>();
        for (var c = 0; c < 4; c++)
        {
            var soakers = towerOf.Where(kv => kv.Value == c).Select(kv => kv.Key).OrderBy(r => (int)r).ToList();
            var pick = weighty.Contains(c) && !rolls.WeightyTetherFirst(Array.IndexOf(weighty, c)) ? 1 : 0;
            if (soakers.Count > 0)
                tetheredTower[soakers[Math.Min(pick, soakers.Count - 1)]] = c;
        }
        var inside = all.Where(r => !tetheredTower.ContainsKey(r)).OrderBy(r => (int)r).ToList();
        int StretchCorner(PartyRole r) => S.StretchCorner(tetheredTower[r], rolls.PortalTurn);
        Vector2 Diagonal(int corner, float distance) => Vector2.Normalize(S.CornerSigns[corner]) * distance;

        Move(ai, 0.5f, r => Outside.TryGetValue(r, out var spot) ? spot : Vector2.Zero, 0.3f);
        Move(ai, 7.4f, r => prey.Contains(r) ? Chain(r, 0) : Vector2.Zero, 0.3f);
        for (var k = 0; k < 5; k++)
        {
            var next = ring[k + 1];
            Move(ai, S.MeteorSnapshots[k] + 0.1f, r => nonPrey.Contains(r) ? next : null, 0.3f);
        }
        Move(ai, S.MeteorSnapshots[5] + 0.1f, r => nonPrey.Contains(r) ? Vector2.Zero : null, 0.3f);
        for (var k = 0; k < 5; k++)
        {
            var step = k + 1;
            Move(ai, S.AtomicDrops[k] + 0.05f, r => prey.Contains(r) ? Chain(r, step) : null, 0.1f);
        }
        Move(ai, S.AtomicDrops[5] + 0.08f, r => prey.Contains(r) ? Inward(r) : null, 0.2f);
        Move(ai, 25.95f, r => towerOf.TryGetValue(r, out var c) ? S.Tower(c) : null, 0.3f);

        Move(ai, S.FirePuddlesGone + 0.02f, r => tetheredTower.ContainsKey(r)
            ? S.FarCorner(StretchCorner(r))
            : Diagonal(inside.IndexOf(r), 3f), 0.2f);

        var eastTethers = tetheredTower.Keys.Where(r => S.CornerSigns[StretchCorner(r)].X > 0f).OrderBy(r => (int)r).ToList();
        var westTethers = tetheredTower.Keys.Where(r => S.CornerSigns[StretchCorner(r)].X < 0f).OrderBy(r => (int)r).ToList();
        Move(ai, S.MeteowrathLands + 0.13f, r =>
        {
            if (rolls.FourWay)
                return tetheredTower.ContainsKey(r) ? Diagonal(StretchCorner(r), 10f) : Diagonal(inside.IndexOf(r), 4.5f);
            if (eastTethers.Contains(r)) return new Vector2(8f + 2f * eastTethers.IndexOf(r), 0f);
            if (westTethers.Contains(r)) return new Vector2(-8f - 2f * westTethers.IndexOf(r), 0f);
            return inside.IndexOf(r) switch
            {
                0 => new Vector2(3f, 0f),
                1 => new Vector2(-3f, 0f),
                2 => new Vector2(6f, 0f),
                _ => new Vector2(-6f, 0f),
            };
        }, 0.15f);
    }

    private static void Move(AiManager ai, float at, Func<PartyRole, Vector2?> spot, float jitter) =>
        ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(spot).ToArray()).NaturalOrder(), jitter: jitter, sprint: true);
}
