using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;
using Scenario = AnoMech.Scenarios.M4s.MustardBomb.M4sMustardBombScenario;

namespace AnoMech.Scenarios.M4s.MustardBomb;

public sealed class M4sMustardBombAi : IScenarioAi<Rolls<M4sMustardBombRolls>>
{
    public string Name => "Tanks step into the tethers near the boss, everyone else spreads; tanks carry the bombs down the middle to the two the Cauldron missed";

    private static readonly Dictionary<PartyRole, Vector3> Spot = new()
    {
        [PartyRole.MainTank] = new(-8f, 0f, -9f), [PartyRole.OffTank] = new(8f, 0f, -9f),
        [PartyRole.RegenHealer] = new(-17f, 0f, -2f), [PartyRole.ShieldHealer] = new(17f, 0f, -2f),
        [PartyRole.MeleeDpsA] = new(-8f, 0f, 4f), [PartyRole.MeleeDpsB] = new(8f, 0f, 4f),
        [PartyRole.PhysRangedDps] = new(-16f, 0f, 11f), [PartyRole.CasterDps] = new(16f, 0f, 11f),
    };

    private static readonly float[] GrabAt = [2.3f, 3.8f, 5.3f, 6.8f];
    private const float TanksHome = 8.2f;
    private const float ToMiddle = 11.1f;
    private const float ToTaker = 13.6f;
    private const float ClearOut = 17.0f;
    private const float GrabShare = 0.35f;

    public void Run(Rolls<M4sMustardBombRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        foreach (var at in GrabAt)
            ai.Move(at, () => ByRole(role => role.IsTank() ? GrabSpot(world, role) : Spot[role]), jitter: 0.1f, sprint: true);
        ai.Move(TanksHome, () => ByRole(role => role.IsTank() ? Spot[role] : null), jitter: 0.1f, sprint: true);
        ai.Move(ToMiddle, () => ByRole(role => role.IsTank() && Taker(world, role) is { } taker ? new Vector3(0f, 0f, taker.Z) : null), sprint: true);
        ai.Move(ToTaker, () => ByRole(role => role.IsTank() ? Taker(world, role) : null), sprint: true);
        ai.Move(ClearOut, () => ByRole(role => role.IsTank() && Taker(world, role) is { } taker ? new Vector3(0f, 0f, taker.Z) : null), sprint: true);
    }

    private static Vector3 GrabSpot(SimWorld world, PartyRole tank)
    {
        var tethers = world.Children.OfType<SimTether>().Where(t => t.IsActive && t.TetherId == TetherId.MustardBomb).ToList();
        var tanks = new[] { PartyRole.MainTank, PartyRole.OffTank };
        var holding = tanks.Where(t => tethers.Any(x => x.A is { } a && a == world.Party.Get(t))).ToList();
        if (holding.Contains(tank)) return Spot[tank];
        var loose = tethers.Where(t => t.A is { } a && !holding.Any(h => world.Party.Get(h) == a)).OrderBy(t => t.A!.Position.X).ToList();
        var free = tanks.Where(t => !holding.Contains(t)).ToList();
        if (loose.Count == 0) return Spot[tank];
        SimTether? mine;
        if (free.Count == 2 && loose.Count == 1)
            mine = (loose[0].A!.Position.X < 0f) == (tank == PartyRole.MainTank) ? loose[0] : null;
        else
            mine = loose.ElementAtOrDefault(free.IndexOf(tank));
        if (mine?.A is not { } holder) return Spot[tank];
        return holder.Position + (Scenario.BossAt - holder.Position) * GrabShare;
    }

    private static Vector3? Taker(SimWorld world, PartyRole tank)
    {
        var takers = Spot.Keys.Where(r => !r.IsTank() && world.Party.Get(r) is { } m && m.IsAlive() && !m.HasStatus(StatusId.MagicVulnerabilityUp))
            .OrderBy(r => Spot[r].X).ToList();
        var index = tank == PartyRole.MainTank ? 0 : 1;
        return index < takers.Count ? Spot[takers[index]] : null;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? (Vector2?)new Vector2(p.X, p.Z) : null).ToArray()).NaturalOrder();
}
