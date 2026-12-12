using System;
using System.Collections.Generic;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s;

// Stinging Slash cleaves both tanks in cones from Honey; Killer Sting is one circle the tanks share
// (UNVERIFIED: that it always marks the main tank).
public static class M2sTankBuster
{
    public static void Schedule(SimWorld world, Func<SimEnemy?> honey, bool killerSting, float castAt, float hitsAt)
    {
        world.Events.Add(castAt - 0.1f, () =>
        {
            foreach (var tank in Targets(world, killerSting))
                tank.AttachLockonVfx(killerSting ? LockonId.KillerSting : LockonId.StingingSlash);
        });
        world.Events.Add(castAt, () => honey()?.Cast(killerSting ? ActionId.KillerSting : ActionId.StingingSlash, animationLock: 1.1f));
        world.Events.Add(hitsAt, () =>
        {
            if (honey() is not { } boss) return;
            foreach (var tank in Targets(world, killerSting))
                if (killerSting) boss.CastFromHelper(M2sActions.KillerStingStack, tank, at: tank.Placement());
                else boss.CastFromHelper(M2sActions.StingingSlashCone, tank, at: boss.Placement());
        });
    }

    private static IEnumerable<SimCharacter> Targets(SimWorld world, bool killerSting)
    {
        PartyRole[] roles = killerSting ? [PartyRole.MainTank] : [PartyRole.MainTank, PartyRole.OffTank];
        foreach (var role in roles)
            if (world.Party.Get(role) is { } tank && tank.IsAlive())
                yield return tank;
    }
}
