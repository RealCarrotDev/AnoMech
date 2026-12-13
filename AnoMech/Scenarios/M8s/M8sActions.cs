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
        DeathExplanation = "Reign's End cleaves at the first and second in aggro: tanks, apart from each other and the party",
    };

    // UNVERIFIED: the cone's width.
    public static readonly EnemyAction SovereignScar = new(ActionId.SovereignScar)
    {
        Area = new() { Size = MathF.PI / 12f },
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(3)), ApplyStatus(StatusId.MagicVulnerabilityUp, 1f)],
        DeathExplanation = "Sovereign Scar is a light-party stack cone on each healer: three in each, not both",
    };

    // -- Terrestrial Titans --

    public static readonly EnemyAction GreatDivide = new(ActionId.GreatDivide)
    {
        Effects = [Damage(TankBuster, split: Stack(2))],
        DeathExplanation = "Great Divide is a line on the main tank that both tanks share",
    };

    public static readonly EnemyAction TerrestrialTitans = new(ActionId.TerrestrialTitans)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the pillars land where they appear",
    };

    public static readonly EnemyAction TitanicPursuit = new(ActionId.TitanicPursuit) { Effects = [Damage()] };

    public static readonly EnemyAction Towerfall = new(ActionId.Towerfall)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Towerfall: each pillar falls the way it was cut",
    };

    public static readonly EnemyAction FangedCrossing = new(ActionId.FangedCrossing)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Fanged Crossing: the plus-shaped bit cuts off one corner; the safe one is beside the X-shaped bit",
    };

    public static readonly EnemyAction FangedCrossingX = FangedCrossing with { Area = new() { Rotation = MathF.PI / 4f } };

    // -- Windfang and Stonefang --

    public static readonly EnemyAction WindfangCards = Cross(ActionId.WindfangCards, 0f);
    public static readonly EnemyAction WindfangIntercards = Cross(ActionId.WindfangIntercards, MathF.PI / 4f);
    public static readonly EnemyAction StonefangCards = Cross(ActionId.StonefangCards, 0f);
    public static readonly EnemyAction StonefangIntercards = Cross(ActionId.StonefangIntercards, MathF.PI / 4f);

    public static readonly EnemyAction WindfangDonut = new(ActionId.WindfangDonut)
    {
        Area = new() { Size = 8f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Windfang is a donut: stay within 8 of the boss",
    };

    public static readonly EnemyAction StonefangCircle = new(ActionId.StonefangCircle)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Stonefang is a circle: get 9 out",
    };

    public static readonly EnemyAction WindfangProtean = Protean(ActionId.WindfangProtean);
    public static readonly EnemyAction StonefangProtean = Protean(ActionId.StonefangProtean);

    public static readonly EnemyAction TrackingTremors = new(ActionId.TrackingTremors)
    {
        Effects = [Damage(split: Stack(8))],
        DeathExplanation = "Tracking Tremors hits the marked player eight times: the whole party stays in the stack",
    };

    private static EnemyAction Cross(uint id, float rotation) => new(id)
    {
        Area = new() { Rotation = rotation },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Windfang and Stonefang carry a cross: stand between its arms",
    };

    // The cones' damage is judged by the scenario: pairs for Windfang, alone for Stonefang.
    private static EnemyAction Protean(uint id) => new(id)
    {
        Area = new() { Size = 12.5f * MathF.PI / 180f },
        Effects = [Damage()],
    };
}
