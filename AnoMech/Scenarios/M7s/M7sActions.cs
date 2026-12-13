using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M7s.M7sConstants;

namespace AnoMech.Scenarios.M7s;

public static class M7sActions
{
    public static readonly EnemyAction BrutishSwingCircle = new(ActionId.BrutishSwingCircle)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Brutish Swing with this weapon is a circle: get out",
    };

    public static readonly EnemyAction BrutishSwingDonut = new(ActionId.BrutishSwingDonut)
    {
        Area = new() { Size = 9f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Brutish Swing with this weapon is a donut: get in",
    };

    public static readonly EnemyAction BrutalSmash = new(ActionId.BrutalSmash)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "Brutal Smash is shared by the two tanks, on the nearest (Here) or furthest (There) player",
    };

    // -- Explosion and Pulp Smash --

    public static readonly EnemyAction Explosion = new(ActionId.Explosion) { Effects = [Damage()] };

    public static readonly EnemyAction PulpSmashStack = new(ActionId.PulpSmashStack)
    {
        Effects = [Damage(split: Stack(8))],
        DeathExplanation = "Pulp Smash: the whole party stacks on the marked healer",
    };

    public static readonly EnemyAction ItCameFromTheDirt = new(ActionId.ItCameFromTheDirt)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the boss lands on the stack and the ground erupts under it: step out",
    };

    public static readonly EnemyAction TheUnpotted = new(ActionId.TheUnpotted)
    {
        Area = new() { Size = 15f * System.MathF.PI / 180f },
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp)), ApplyStatus(StatusId.MagicVulnerabilityUp, 1f)],
        DeathExplanation = "The Unpotted: a narrow cone at every player from where the boss landed; spread to your own clock spot",
    };

    // -- Stoneringers --

    public static readonly EnemyAction P3SwingOut = new(ActionId.P3SwingOut)
    {
        Area = new() { Size = System.MathF.PI / 2f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "the club's Brutish Swing sweeps half the arena 25 out from his wall: go to the far side",
    };

    public static readonly EnemyAction P3SwingIn = new(ActionId.P3SwingIn)
    {
        Area = new() { Size = 21.712f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "the sword's Brutish Swing is a donut: stay within about 21 of his wall",
    };

    public static readonly EnemyAction LariatRight = new(ActionId.LariatRight)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Lashing Lariat sweeps all but a strip on the side of the weapon he just used",
    };

    public static readonly EnemyAction LariatLeft = LariatRight with { ActionId = ActionId.LariatLeft };

    public static readonly EnemyAction GlowerPower = new(ActionId.P3GlowerPower)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Glower Power is a wide line straight out of his wall",
    };

    public static readonly EnemyAction ElectrogeneticForce = new(ActionId.ElectrogeneticForce)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Electrogenetic Force hits everyone: spread six apart",
    };

    public static readonly EnemyAction Slaminator = new(ActionId.Slaminator)
    {
        Effects = [Damage(split: Stack(8))],
        DeathExplanation = "Slaminator: the whole party soaks the tower in the middle",
    };

    // -- Sinister Seeds --

    public static readonly EnemyAction SinisterSeedsSpread = new(ActionId.SinisterSeedsSpread)
    {
        Effects = [Damage(split: Exactly(1))],
        DeathExplanation = "Sinister Seeds: each marked player drops a seed alone",
    };

    public static readonly EnemyAction SinisterSeedsChase = new(ActionId.SinisterSeedsChase)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "the chasing puddles land where you stood three seconds ago: keep moving, away from the others' paths",
    };

    public static readonly EnemyAction RootsOfEvil = new(ActionId.RootsOfEvil)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Roots of Evil grows 12 out of every puddle that chased you: get far from where they fell",
    };

    public static readonly EnemyAction TendrilsOfTerror = new(ActionId.TendrilsOfTerror)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Tendrils of Terror runs out from each seed along the cardinals and the diagonals",
    };

    public static readonly EnemyAction Impact = new(ActionId.Impact)
    {
        Effects = [Damage(VulnerableTo(StatusId.MagicVulnerabilityUp), split: Stack(4)), ApplyStatus(StatusId.MagicVulnerabilityUp, 1f)],
        DeathExplanation = "Impact: a four-player stack on each healer, never both",
    };
}
