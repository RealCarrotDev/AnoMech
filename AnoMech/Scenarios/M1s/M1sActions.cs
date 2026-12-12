using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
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
}
