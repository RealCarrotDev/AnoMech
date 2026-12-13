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
