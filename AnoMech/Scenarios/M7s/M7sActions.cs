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

    // UNVERIFIED: the hole's radius.
    public static readonly EnemyAction BrutishSwingDonut = new(ActionId.BrutishSwingDonut)
    {
        Area = new() { Size = 10f },
        Effects = [Damage(Lethal)],
        DeathExplanation = "Brutish Swing with this weapon is a donut: get in",
    };

    public static readonly EnemyAction BrutalSmash = new(ActionId.BrutalSmash)
    {
        Effects = [Damage(split: Exactly(2))],
        DeathExplanation = "Brutal Smash is shared by the two tanks, on the nearest (Here) or furthest (There) player",
    };
}
