using System;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s;

// Brutal Impact and Knuckle Sandwich: the cast is the first hit, the rest follow every 1.1s. Each
// Doping Draught adds two hits (four, six, eight). Knuckle Sandwich lands on the main tank.
public static class M3sMultiHit
{
    public const float CastTime = 5.0f;
    public const float Every = 1.1f;

    public static float LastHitAt(float castAt, int hits) => castAt + CastTime + (hits - 1) * Every;

    public static void BrutalImpact(SimWorld world, Func<SimEnemy?> bomber, float castAt, int hits)
    {
        world.Events.Add(castAt, () => bomber()?.Cast(M3sActions.BrutalImpact));
        for (var i = 1; i < hits; i++)
            world.Events.Add(castAt + CastTime + i * Every, () => bomber()?.CastFromHelper(M3sActions.BrutalImpactHit));
    }

    public static void KnuckleSandwich(SimWorld world, Func<SimEnemy?> bomber, float castAt, int hits)
    {
        world.Events.Add(castAt - 0.1f, () => world.Party.Get(PartyRole.MainTank)?.AttachLockonVfx(LockonId.KnuckleSandwich));
        world.Events.Add(castAt, () =>
        {
            if (world.Party.Get(PartyRole.MainTank) is { } tank && tank.IsAlive())
                bomber()?.Cast(M3sActions.KnuckleSandwich, tank);
        });
        for (var i = 1; i < hits; i++)
            world.Events.Add(castAt + CastTime + i * Every, () =>
            {
                if (world.Party.Get(PartyRole.MainTank) is { } tank && tank.IsAlive())
                    bomber()?.CastFromHelper(M3sActions.KnuckleSandwichHit, tank, at: tank.Placement());
            });
    }
}
