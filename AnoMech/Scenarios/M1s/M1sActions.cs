using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Core.EnemyActions.Targets;
using static AnoMech.Scenarios.M1s.M1sConstants;

namespace AnoMech.Scenarios.M1s;

public static class M1sActions
{
    // Retail gives Damage Down and leaves the tile cracked; the sim calls any hit a failure.
    public static readonly EnemyAction MouserHit = new(ActionId.MouserHit)
    {
        Effects = [Damage(Lethal)],
        Timing = new() { ImpactDelay = 0.6f },
        DeathExplanation = "stood on a tile Mouser hit; read the telegraphs and step off each tile before its turn",
    };

    // The uppercut throws its target a tile's length the way they face. UNVERIFIED: push speed.
    public static readonly EnemyAction ElevateAndEviscerateLaunchHit = new(ActionId.ElevateAndEviscerateLaunchHit)
    {
        Effects = [Damage(), Push(10f, 25f)],
        Timing = new() { ImpactDelay = 0.3f },
    };

    public static readonly EnemyAction ElevateAndEviscerateSmashHit = new(ActionId.ElevateAndEviscerateSmashHit)
    {
        Effects = [Damage()],
        Timing = new() { ImpactDelay = 0.5f },
    };

    // The plus over the target's row and column; the target itself is spared.
    public static readonly EnemyAction CloneShockwave = new(ActionId.CloneShockwave)
    {
        Effects = [On(ExceptOriginator, Damage(Lethal))],
        DeathExplanation = "stood in the Elevate and Eviscerate target's row or column",
    };

    public static readonly EnemyAction ImpactLaunch = new(ActionId.ImpactLaunch) { Effects = [Damage()] };

    public static readonly EnemyAction ImpactSmash = new(ActionId.ImpactSmash) { Effects = [Damage()] };

    // UNVERIFIED: distance and speed; no Knockback row is known for it.
    public static readonly EnemyAction ShockwaveKnockback = new(ActionId.ShockwaveKnockback)
    {
        Effects = [Damage(), Push(15f, 20f)],
        Timing = new() { ImpactDelay = 0.5f },
    };

    public static readonly EnemyAction GrimalkinGale = new(ActionId.GrimalkinGale)
    {
        Effects = [On(OnlyCastTarget, Damage()), On(ExceptCastTarget, Damage(Lethal))],
        DeathExplanation = "overlapped another player's Grimalkin Gale",
    };

    // -- Quadruple Crossing --

    private const float CrossingHalfAngle = MathF.PI / 8f;

    public static readonly EnemyAction QuadrupleCrossingCone = new(ActionId.QuadrupleCrossingCone)
    {
        Area = new() { Size = CrossingHalfAngle },
        Effects = [Damage(VulnerableTo(StatusId.SlashingResistanceDown)), ApplyStatus(StatusId.SlashingResistanceDown, 30f)],
        Timing = new() { ImpactDelay = 0.6f },
        DeathExplanation = "took a second Quadruple Crossing cone while still under Slashing Resistance Down",
    };

    public static readonly EnemyAction QuadrupleCrossingLateCone = QuadrupleCrossingCone with { ActionId = ActionId.QuadrupleCrossingLateCone };

    // -- One-two Paw: half-room cleaves to the caster's left or right. UNVERIFIED: which paw action hits
    // which side, beyond the first-hit side cactbot calls for each cast.

    private const float LeftOfFacing = MathF.PI / 2f;

    private static EnemyAction Cleave(uint actionId, float side) => new(actionId)
    {
        Area = new() { Size = MathF.PI / 2f, Rotation = side },
        Effects = [Damage(Lethal)],
        Timing = new() { ImpactDelay = 0.6f },
        DeathExplanation = "stood on the side One-two Paw swiped",
    };

    public static readonly EnemyAction OneTwoPawRightFirst = Cleave(ActionId.OneTwoPawRightFirst, -LeftOfFacing);
    public static readonly EnemyAction OneTwoPawLeftSecond = Cleave(ActionId.OneTwoPawLeftSecond, LeftOfFacing);
    public static readonly EnemyAction OneTwoPawLeftFirst = Cleave(ActionId.OneTwoPawLeftFirst, LeftOfFacing);
    public static readonly EnemyAction OneTwoPawRightSecond = Cleave(ActionId.OneTwoPawRightSecond, -LeftOfFacing);
    public static readonly EnemyAction SoulshadeOneTwoPawRightFirst = Cleave(ActionId.SoulshadeOneTwoPawRightFirst, -LeftOfFacing);
    public static readonly EnemyAction SoulshadeOneTwoPawLeftSecond = Cleave(ActionId.SoulshadeOneTwoPawLeftSecond, LeftOfFacing);
    public static readonly EnemyAction SoulshadeOneTwoPawLeftFirst = Cleave(ActionId.SoulshadeOneTwoPawLeftFirst, LeftOfFacing);
    public static readonly EnemyAction SoulshadeOneTwoPawRightSecond = Cleave(ActionId.SoulshadeOneTwoPawRightSecond, -LeftOfFacing);

    // -- Swipes --

    public static readonly EnemyAction QuadrupleSwipeStack = new(ActionId.QuadrupleSwipeStack)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "Quadruple Swipe is taken in pairs: exactly two in each circle",
    };

    public static readonly EnemyAction DoubleSwipeStack = new(ActionId.DoubleSwipeStack)
    {
        Effects = [Damage(split: Stack(4))],
        DeathExplanation = "Double Swipe is taken by a light party of four",
    };

    public static readonly EnemyAction ShadeQuadrupleSwipeStack = QuadrupleSwipeStack with { ActionId = ActionId.ShadeQuadrupleSwipeStack };
    public static readonly EnemyAction ShadeDoubleSwipeStack = DoubleSwipeStack with { ActionId = ActionId.ShadeDoubleSwipeStack };

    // -- Leaping: the same cones and cleaves, ten yalms to the caster's left or right --

    public static readonly EnemyAction LeapingQuadrupleCrossingCone = QuadrupleCrossingCone with { ActionId = ActionId.LeapingQuadrupleCrossingCone };
    public static readonly EnemyAction LeapingQuadrupleCrossingLateCone = QuadrupleCrossingCone with { ActionId = ActionId.LeapingQuadrupleCrossingLateCone };
    public static readonly EnemyAction ShadeLeapingQuadrupleCrossingCone = QuadrupleCrossingCone with { ActionId = ActionId.ShadeLeapingQuadrupleCrossingCone };
    public static readonly EnemyAction ShadeLeapingQuadrupleCrossingLateCone = QuadrupleCrossingCone with { ActionId = ActionId.ShadeLeapingQuadrupleCrossingLateCone };

    public static readonly EnemyAction LeapingOneTwoPawRightFirst = Cleave(ActionId.LeapingOneTwoPawCleaveRightFirst, -LeftOfFacing);
    public static readonly EnemyAction LeapingOneTwoPawLeftSecond = Cleave(ActionId.LeapingOneTwoPawCleaveLeftSecond, LeftOfFacing);
    public static readonly EnemyAction LeapingOneTwoPawLeftFirst = Cleave(ActionId.LeapingOneTwoPawCleaveLeftFirst, LeftOfFacing);
    public static readonly EnemyAction LeapingOneTwoPawRightSecond = Cleave(ActionId.LeapingOneTwoPawCleaveRightSecond, -LeftOfFacing);
    public static readonly EnemyAction ShadeLeapingOneTwoPawRightFirst = Cleave(ActionId.ShadeLeapingOneTwoPawCleaveRightFirst, -LeftOfFacing);
    public static readonly EnemyAction ShadeLeapingOneTwoPawLeftSecond = Cleave(ActionId.ShadeLeapingOneTwoPawCleaveLeftSecond, LeftOfFacing);
    public static readonly EnemyAction ShadeLeapingOneTwoPawLeftFirst = Cleave(ActionId.ShadeLeapingOneTwoPawCleaveLeftFirst, LeftOfFacing);
    public static readonly EnemyAction ShadeLeapingOneTwoPawRightSecond = Cleave(ActionId.ShadeLeapingOneTwoPawCleaveRightSecond, -LeftOfFacing);

    // A line from Black Cat through each healer, shared by their light party.
    public static readonly EnemyAction TempestuousTearLine = new(ActionId.TempestuousTearLine)
    {
        Effects = [Damage(split: Stack(4))],
        DeathExplanation = "Tempestuous Tear is a line stack: the healer's light party lines up behind them",
    };

    public static readonly EnemyAction NailchipperSpread = new(ActionId.NailchipperSpread)
    {
        Effects = [On(OnlyCastTarget, Damage()), On(ExceptCastTarget, Damage(Lethal))],
        DeathExplanation = "stood in another player's Nailchipper",
    };

    // -- Mouser 2 --

    public static readonly EnemyAction OvershadowLine = new(ActionId.OvershadowLine)
    {
        Effects = [Damage(split: Stack(6))],
        DeathExplanation = "Overshadow is a line stack for everyone not being launched",
    };

    // UNVERIFIED: the cone's width and how long its vulnerability lasts.
    public static readonly EnemyAction SplinteringNailsCone = new(ActionId.SplinteringNailsCone)
    {
        Area = new() { Size = MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.SlashingResistanceDown)), ApplyStatus(StatusId.SlashingResistanceDown, 3f)],
        DeathExplanation = "took two Splintering Nails cones: each role stands apart, looking out from Black Cat",
    };

    // -- Raining Cats --

    // UNVERIFIED: the cone's width and how long its vulnerability lasts.
    public static readonly EnemyAction RainingCatsCone = new(ActionId.RainingCatsCone)
    {
        Area = new() { Size = 35f * MathF.PI / 180f },
        Effects = [Damage(VulnerableTo(StatusId.SlashingResistanceDown)), ApplyStatus(StatusId.SlashingResistanceDown, 30f)],
        DeathExplanation = "took a second Raining Cats tether cone; each player takes the tether once",
    };

    public static readonly EnemyAction RainingCatsStack = new(ActionId.RainingCatsStack)
    {
        Effects = [Damage(split: Stack(3))],
        DeathExplanation = "the stacks fall on whoever is nearest and furthest from Black Cat; three share each",
    };

    // -- Predaceous Pounce --

    public static readonly EnemyAction PredaceousPounceFirstImpact = new(ActionId.PredaceousPounceFirstImpact)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "stood where Copy Cat landed",
    };

    public static readonly EnemyAction PredaceousPounceImpact = PredaceousPounceFirstImpact with { ActionId = ActionId.PredaceousPounceImpact };

    public static readonly IReadOnlyList<EnemyAction> PounceChargesA = PounceCharges(PouncePathA);
    public static readonly IReadOnlyList<EnemyAction> PounceChargesB = PounceCharges(PouncePathB);

    private static List<EnemyAction> PounceCharges(Vector2[] path)
    {
        var charges = new List<EnemyAction>();
        var from = PounceStart;
        foreach (var to in path)
        {
            charges.Add(new(charges.Count == 0 ? ActionId.PredaceousPounceFirstCharge : ActionId.PredaceousPounceCharge)
            {
                Area = new() { Size = Vector2.Distance(from, to) },
                Effects = [Damage(Lethal)],
                DeathExplanation = "stood in Copy Cat's path between two landings",
            });
            from = to;
        }
        return charges;
    }
}
