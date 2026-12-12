using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M1s.Soulshade;

public sealed class M1sSoulshadeAi : IScenarioAi<Rolls<M1sSoulshadeRolls>>
{
    public string Name => "Dodge to the shared safe corner, then spread stacks into the opposite one";

    private const float FirstSwipeLands = 5.85f;
    private const float SafeMargin = 1.5f;
    private const float SecondSwipeLands = 8.85f;
    private const float PairOffset = 5f;
    private const float LightPartyOffset = 6f;
    private const float StackClamp = 12f;
    private const float CandidateReach = 18f;

    private static readonly PartyRole[] FirstLightParty =
        [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    private Rolls<M1sSoulshadeRolls> rolls = null!;

    public void Run(Rolls<M1sSoulshadeRolls> rollsParam, SimWorld world)
    {
        rolls = rollsParam;
        var ai = new AiManager(world);
        var bossSide = rolls.Paw.LeftFirst ? 1f : -1f;
        ai.Move(0.5f, () => Everyone(new Vector3(-6f * bossSide, 0f, 0f)));
        ai.Move(M1sSoulshadeScenario.BossPawAt + FirstSwipeLands, () => Everyone(new Vector3(6f * bossSide, 0f, 0f)));

var (firstSpot, secondSpot) = SafeSpots();
        var stacks = StackSpotsAround(secondSpot);
        ai.Move(21f, () => Everyone(firstSpot));
        ai.Move(M1sSoulshadeScenario.ShadePawAt + FirstSwipeLands, () => Everyone(secondSpot), sprint: true);
        ai.Move(M1sSoulshadeScenario.ShadePawAt + SecondSwipeLands, () => ByRole(role => stacks[StackOf(role)]), jitter: 0.2f);
    }

    private float FirstSide => rolls.Paw.LeftFirst ? MathF.PI / 2f : -MathF.PI / 2f;

    private IEnumerable<Placement> Shades =>
    [
        M1sSoulshadeScenario.ShadePlacement(rolls.CardinalShadeBearing, M1sSoulshadeScenario.CardinalShadeRadius, rolls.CardinalShadeFacingBearing),
        M1sSoulshadeScenario.ShadePlacement(rolls.IntercardinalShadeBearing, M1sSoulshadeScenario.IntercardinalShadeRadius, rolls.IntercardinalShadeFacingBearing),
    ];

    private static IEnumerable<Vector3> Candidates()
    {
        for (var x = -CandidateReach; x <= CandidateReach; x += 1f)
        for (var z = -CandidateReach; z <= CandidateReach; z += 1f)
            yield return new Vector3(x, 0f, z);
    }

    private bool SafeFromShades(Vector3 spot, float side)
        => Shades.All(shade =>
        {
            var angle = shade.Rotation + side;
            return Vector3.Dot(spot - shade.Position, new Vector3(MathF.Sin(angle), 0f, MathF.Cos(angle))) < -SafeMargin;
        });

    private (Vector3 First, Vector3 Second) SafeSpots()
    {
        var firstSafe = Candidates().Where(p => SafeFromShades(p, FirstSide)).ToList();
        var secondSafe = Candidates().Where(p => SafeFromShades(p, -FirstSide)).ToList();
        return firstSafe.SelectMany(f => secondSafe.Select(s => (First: f, Second: s)))
            .MinBy(pair => Vector3.DistanceSquared(pair.First, pair.Second));
    }

    private List<Vector3> StackSpotsAround(Vector3 spot)
    {
        var centre = new Vector3(Math.Clamp(spot.X, -StackClamp, StackClamp), 0f, Math.Clamp(spot.Z, -StackClamp, StackClamp));
        return rolls.SwipeTargets.Length == 2
            ? [centre + new Vector3(-LightPartyOffset, 0f, 0f), centre + new Vector3(LightPartyOffset, 0f, 0f)]
            : [centre + new Vector3(-PairOffset, 0f, -PairOffset), centre + new Vector3(PairOffset, 0f, -PairOffset),
               centre + new Vector3(PairOffset, 0f, PairOffset), centre + new Vector3(-PairOffset, 0f, PairOffset)];
    }
    private int StackOf(PartyRole role)
    {
        var targets = rolls.SwipeTargets;
        var own = Array.IndexOf(targets, role);
        if (own >= 0) return own;
        if (targets.Length == 2)
            return FirstLightParty.Contains(role) ? 0 : 1;
        return (int)role % 4;
    }

    private static IAiMove Everyone(Vector3 spot) => ByRole(_ => spot);

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
