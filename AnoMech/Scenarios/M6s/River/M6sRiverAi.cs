using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M6s.River.M6sRiverScenario;

namespace AnoMech.Scenarios.M6s.River;

public sealed class M6sRiverAi : IScenarioAi<Rolls<M6sRiverRolls>>
{
    public string Name => "Fire: melee and light party 1 supports in the middle pool, the rest in the southwest branch; Thunder: spread on dry land near your clock spot";

    private static readonly Dictionary<PartyRole, float> ClockBearing = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 90f, [PartyRole.ShieldHealer] = 180f, [PartyRole.RegenHealer] = 270f,
        [PartyRole.MeleeDpsB] = 135f, [PartyRole.MeleeDpsA] = 225f, [PartyRole.CasterDps] = 45f, [PartyRole.PhysRangedDps] = 315f,
    };

    private static readonly PartyRole[] MiddleStack = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.MeleeDpsB];

    private const float SpreadGap = 8f;

    public void Run(Rolls<M6sRiverRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => OnBearing(ClockBearing[role], 7f)), jitter: 0.3f);
        var spots = rolls.Fire ? FireStacks() : ThunderSpreads();
        ai.Move(Scenario.DoubleStyleAt + 0.5f, () => ByRole(role => spots[role]), jitter: 0.2f);
    }

    private static Dictionary<PartyRole, Vector2> FireStacks()
    {
        var branch = M6sRiver.Along(M6sRiver.SouthwestBranchCentre, 215f, 30.45f);
        return Enum.GetValues<PartyRole>().ToDictionary(role => role, role => MiddleStack.Contains(role) ? Vector2.Zero : branch);
    }

    private static Dictionary<PartyRole, Vector2> ThunderSpreads()
    {
        var spots = new Dictionary<PartyRole, Vector2>();
        foreach (var role in Enum.GetValues<PartyRole>())
            spots[role] = NearestDryLand(ClockBearing[role], spots.Values);
        return spots;
    }

    private static Vector2 NearestDryLand(float bearing, IEnumerable<Vector2> taken)
    {
        var others = taken.ToList();
        var candidates =
            from radius in Enumerable.Range(0, 17).Select(i => 10f + i * 0.5f)
            from turn in Enumerable.Range(-12, 25).Select(i => i * 3f)
            let p = OnBearing(bearing + turn, radius)
            where DryWithMargin(p) && others.All(o => Vector2.Distance(o, p) >= SpreadGap)
            orderby MathF.Abs(turn), radius
            select p;
        return candidates.First();
    }

    private static bool DryWithMargin(Vector2 p) =>
        new[] { Vector2.Zero, new(1.2f, 0f), new(-1.2f, 0f), new(0f, 1.2f), new(0f, -1.2f) }.All(d => !M6sRiver.InWater(p + d));

    private static Vector2 OnBearing(float degrees, float radius)
    {
        var rad = degrees * MathF.PI / 180f;
        return new Vector2(MathF.Sin(rad) * radius, -MathF.Cos(rad) * radius);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
