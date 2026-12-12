using System;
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
}