using System;
using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M8s.M8sConstants;

namespace AnoMech.Scenarios.M8s;

public static class M8sActions
{
    public static readonly EnemyAction CentrePuddle = Puddle(ActionId.CentrePuddle);
    public static readonly EnemyAction HeadPuddleA = Puddle(ActionId.HeadPuddleA);
    public static readonly EnemyAction HeadPuddleB = Puddle(ActionId.HeadPuddleB);
    public static readonly EnemyAction EminentHeadPuddle = Puddle(ActionId.EminentHeadPuddle);
    public static readonly EnemyAction RevolutionaryHeadPuddle = Puddle(ActionId.RevolutionaryHeadPuddle);

    public static readonly EnemyAction EminentDash = Dash(ActionId.EminentDash);
    public static readonly EnemyAction RevolutionaryDash = Dash(ActionId.RevolutionaryDash);

    private static EnemyAction Puddle(uint id) => new(id)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the wolf heads and the middle each erupt before the dash: stand clear of all four",
    };

    private static EnemyAction Dash(uint id) => new(id)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Howling Blade dashes from the glowing wolf head straight across the arena",
    };

    // UNVERIFIED: the cone's width.
    public static readonly EnemyAction EminentCleave = new(ActionId.EminentCleave)
    {
        Area = new() { Size = MathF.PI / 3f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Eminent Reign cleaves back toward the wolf head it came from: stay beside or behind the boss",
    };

    public static readonly EnemyAction RevolutionaryBurst = new(ActionId.RevolutionaryBurst)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Revolutionary Reign bursts around the boss where it lands: get far away",
    };

    public static readonly EnemyAction ReignsEnd = new(ActionId.ReignsEnd)
    {
        Effects = [Damage(VulnerableTo(StatusId.PhysicalVulnerabilityUp), TankBuster), ApplyStatus(StatusId.PhysicalVulnerabilityUp, 1f)],
        DeathExplanation = "Reign's End cleaves the two players nearest the boss: tanks, apart from each other and the party",
    };

    // UNVERIFIED: the cone's width, and that it follows the healers.
    public static readonly EnemyAction SovereignScar = new(ActionId.SovereignScar)
    {
        Area = new() { Size = MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(3)), ApplyStatus(StatusId.MagicVulnerabilityUp, 1f)],
        DeathExplanation = "Sovereign Scar is a light-party stack cone on each healer: three in each, not both",
    };
}
