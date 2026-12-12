using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Scenarios.M6s.M6sConstants;

namespace AnoMech.Scenarios.M6s;

public static class M6sActions
{
    public static readonly EnemyAction SprayPain = new(ActionId.SprayPain)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "a cactus's Spray Pain: watch which five light up next",
    };
}
