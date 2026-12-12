using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s;

public static class M3sActions
{
    // -- Lariat: a late circle (or, while the boss burns, a donut) and a narrow cone at each target --

    public static readonly EnemyAction OctupleLariatCircle = Out(ActionId.OctupleLariatCircle);
    public static readonly EnemyAction QuadrupleLariatCircle = Out(ActionId.QuadrupleLariatCircle);
    public static readonly EnemyAction OctupleLariatDonut = In(ActionId.OctupleLariatDonut);
    public static readonly EnemyAction QuadrupleLariatDonut = In(ActionId.QuadrupleLariatDonut);

    private static EnemyAction Out(uint actionId) => new(actionId)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the Lariat's late circle: stand out of melee range",
    };

    // UNVERIFIED: the donut's hole.
    private static EnemyAction In(uint actionId) => new(actionId)
    {
        Area = new() { Size = 6f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "the burning Lariat is a donut: stand in melee range",
    };

    // UNVERIFIED: the cones' width.
    public static readonly EnemyAction OctupleBlazingLariat = new(ActionId.OctupleBlazingLariat)
    {
        Area = new() { Size = System.MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Octuple Lariat aims a cone at everyone: spread so no cone crosses another player",
    };

    public static readonly EnemyAction QuadrupleBlazingLariat = new(ActionId.QuadrupleBlazingLariat)
    {
        Area = new() { Size = System.MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), split: Stack(2)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Quadruple Lariat aims a shared cone at one role group: stand behind your partner, away from the other cones",
    };

    // -- Dive: Brute Bomber lands on a wall, then a circle on everyone (Octo) or on one role group (Quadro) --

    // UNVERIFIED: how close to the landing the proximity damage kills.
    public static readonly EnemyAction OctoboomDiveProximity = Proximity(ActionId.OctoboomDiveProximity);
    public static readonly EnemyAction QuadroboomDiveProximity = Proximity(ActionId.QuadroboomDiveProximity);

    private static EnemyAction Proximity(uint actionId) => new(actionId)
    {
        Effects = [Damage(split: Falloff(15f))],
        DeathExplanation = "the Dive's landing: get to the far side of the arena",
    };

    public static readonly EnemyAction OctoboomDiveboom = new(ActionId.OctoboomDiveboom)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Octoboom Dive's Diveboom is a spread",
    };

    public static readonly EnemyAction QuadroboomDiveboom = new(ActionId.QuadroboomDiveboom)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), split: Stack(2)), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 10f)],
        DeathExplanation = "Quadroboom Dive's Diveboom is a partner stack",
    };

    // -- Final Fusedown --

    public static readonly EnemyAction SelfDestructShort = SelfDestruct(ActionId.SelfDestructShort);
    public static readonly EnemyAction SelfDestructLong = SelfDestruct(ActionId.SelfDestructLong);

    private static EnemyAction SelfDestruct(uint actionId) => new(actionId)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a Lit Fuse's Self-destruct",
    };

    public static readonly EnemyAction FuseExplosionShort = FuseExplosion(ActionId.FuseExplosionShort);
    public static readonly EnemyAction FuseExplosionLong = FuseExplosion(ActionId.FuseExplosionLong);

    private static EnemyAction FuseExplosion(uint actionId) => new(actionId)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 3f)],
        DeathExplanation = "players whose fuse goes off spread; the others stack in the middle",
    };
}
