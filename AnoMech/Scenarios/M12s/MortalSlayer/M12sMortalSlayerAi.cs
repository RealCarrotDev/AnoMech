using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M12s.MortalSlayer;

public sealed class M12sMortalSlayerAi : IScenarioAi<Rolls<M12sMortalSlayerRolls>>
{
    public string Name => "Role priority: tanks and healers on the purple side, DPS on the other, step in on your turn";

    private static readonly PartyRole[] PurpleBaiters = [PartyRole.MainTank, PartyRole.OffTank];
    private static readonly PartyRole[] DarkGreenBaiters = [PartyRole.ShieldHealer, PartyRole.RegenHealer];
    private static readonly PartyRole[] LightGreenBaiters = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];

    private static readonly Vector2[] BaitSpots = [new(4f, -12f), new(10f, -8f)];
    private static readonly Vector2[] OnDeckSpots = [new(8f, 0f), new(12f, 0f)];
    private static readonly Vector2 WaitSpot = new(12f, 10f);

    public void Run(Rolls<M12sMortalSlayerRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var waves = M12sMortalSlayerScenario.Waves;
        var baiters = BaitersByWave(rolls);

        for (var wave = 0; wave < waves.Length; wave++)
        {
            var now = baiters[wave];
            var next = wave + 1 < waves.Length ? baiters[wave + 1] : [];
            var moveAt = wave == 0 ? 3f : waves[wave - 1] + 1.1f;
            ai.Move(moveAt, () => ByRole(role => Spot(rolls, role, now, next)), jitter: 0.2f, sprint: true);
        }
        ai.Move(waves[^1] + 1.1f, () => ByRole(role => Mirror(WaitSpot, SideOfRole(rolls, role))), jitter: 0.2f);
    }

    private static List<(PartyRole Role, int Slot)>[] BaitersByWave(Rolls<M12sMortalSlayerRolls> rolls)
    {
        var purple = new Queue<PartyRole>(PurpleBaiters);
        var darkGreen = new Queue<PartyRole>(DarkGreenBaiters);
        var lightGreen = new Queue<PartyRole>(LightGreenBaiters);
        var waves = new List<(PartyRole, int)>[rolls.Order.Count / 2];
        for (var wave = 0; wave < waves.Length; wave++)
        {
            waves[wave] = [];
            var slotsUsed = new Dictionary<bool, int>();
            foreach (var orb in new[] { rolls.Order[2 * wave], rolls.Order[2 * wave + 1] })
            {
                var role = orb.Purple ? purple.Dequeue() : orb.DarkSide ? darkGreen.Dequeue() : lightGreen.Dequeue();
                var slot = slotsUsed.GetValueOrDefault(orb.DarkSide);
                slotsUsed[orb.DarkSide] = slot + 1;
                waves[wave].Add((role, slot));
            }
        }
        return waves;
    }

    private static Vector2 Spot(Rolls<M12sMortalSlayerRolls> rolls, PartyRole role, List<(PartyRole Role, int Slot)> now, List<(PartyRole Role, int Slot)> next)
    {
        var side = SideOfRole(rolls, role);
        foreach (var (baiter, slot) in now)
            if (baiter == role) return Mirror(BaitSpots[slot], side);
        foreach (var (baiter, slot) in next)
            if (baiter == role) return Mirror(OnDeckSpots[slot], side);
        return Mirror(WaitSpot, side);
    }

    private static float SideOfRole(Rolls<M12sMortalSlayerRolls> rolls, PartyRole role)
    {
        var onDarkSide = PurpleBaiters.Contains(role) || DarkGreenBaiters.Contains(role);
        return rolls.SideOf(onDarkSide ? SlayerOrb.DarkGreen : SlayerOrb.LightGreen);
    }

    private static Vector2 Mirror(Vector2 spot, float side) => new(spot.X * side, spot.Y);

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
