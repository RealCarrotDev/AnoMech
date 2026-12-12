using AnoMech.Core.EnemyActions;
using static AnoMech.Core.EnemyActions.EnemyActionEffects;
using static AnoMech.Core.EnemyActions.Severity;
using static AnoMech.Core.EnemyActions.Distribution;
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s;

public static class M5sActions
{
    // Every snap sweeps one half of the floor; Drop the Needle sweeps the other half.
    private static EnemyAction Snap(uint actionId) => new(actionId)
    {
        Effects = [Damage(Lethal)],
        DeathExplanation = "Twist & Drop the Needle: dodge the snaps, then cross over for the last sweep",
    };

    public static readonly EnemyAction[] TwoSnap = [Snap(ActionId.TwoSnapFirst), Snap(ActionId.TwoSnapNeedle)];

    public static readonly EnemyAction[] ThreeSnap =
        [Snap(ActionId.ThreeSnapFirst), Snap(ActionId.ThreeSnapSecond), Snap(ActionId.ThreeSnapNeedle)];

    public static readonly EnemyAction[] FourSnap =
        [Snap(ActionId.FourSnapFirst), Snap(ActionId.FourSnapSecond), Snap(ActionId.FourSnapThird), Snap(ActionId.FourSnapNeedle)];

    // UNVERIFIED: that A-side is one cone per role and B-side one line per light party, aimed at a
    // player of each.
    public static readonly EnemyAction PlayASideTanks = PlayASide(2);
    public static readonly EnemyAction PlayASideHealers = PlayASide(2);
    public static readonly EnemyAction PlayASideDps = PlayASide(4);

    private static EnemyAction PlayASide(int stack) => new(ActionId.PlayASide)
    {
        Effects = [Damage(split: Exactly(stack))],
        DeathExplanation = "Play A-side is a cone stack per role: tanks, healers and DPS apart",
    };

    public static readonly EnemyAction PlayBSide = new(ActionId.PlayBSide)
    {
        Effects = [Damage(split: Exactly(4))],
        DeathExplanation = "Play B-side is a line stack per light party",
    };
}
