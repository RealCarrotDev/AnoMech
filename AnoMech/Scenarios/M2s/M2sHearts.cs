using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M2s;

// The Heart Gauge of a Honey B. Live beat: one status per count, swapped as hearts are gained. The
// fourth heart turns its holder into a Drone, which the sim counts as a death.
public static class M2sHearts
{
    private static readonly ushort[] StatusIds = [3922, 3923, 3924, 3925, 3926];

    public const int DroneAt = 4;

    public static int Of(SimCharacter member)
    {
        for (var hearts = 0; hearts < StatusIds.Length; hearts++)
            if (member.HasStatus(StatusIds[hearts])) return hearts;
        return 0;
    }

    public static void Set(SimCharacter member, int hearts)
    {
        foreach (var id in StatusIds)
            if (member.HasStatus(id)) member.RemoveStatus(id);
        member.AddStatus(StatusIds[hearts]);
    }

    public static void Clear(SimCharacter member)
    {
        foreach (var id in StatusIds)
            if (member.HasStatus(id)) member.RemoveStatus(id);
    }

    // Each one hit gains `hearts`.
    public static IEnemyActionEffect Gain(int hearts) => new GainEffect(hearts, split: false);

    // `hearts` shared out among those hit, the remainder going to the first of them.
    public static IEnemyActionEffect Share(int hearts) => new GainEffect(hearts, split: true);

    private sealed class GainEffect(int hearts, bool split) : IEnemyActionEffect
    {
        public void Apply(EnemyActionContext ctx, IReadOnlyList<SimCharacter> hits)
        {
            var living = hits.Where(h => !ctx.IsKilled(h) && h.IsAlive()).ToList();
            for (var i = 0; i < living.Count; i++)
            {
                var gained = split ? hearts / living.Count + (i < hearts % living.Count ? 1 : 0) : hearts;
                var total = Of(living[i]) + gained;
                if (total >= DroneAt)
                {
                    ctx.Kill(living[i], "reached four hearts and became a Drone");
                    continue;
                }
                foreach (var id in StatusIds)
                    if (living[i].HasStatus(id)) ctx.RemoveStatus(living[i], id);
                ctx.AddStatus(living[i], StatusIds[total]);
            }
        }
    }
}
