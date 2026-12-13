using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M10s.ArenaSplit.M10sArenaSplitScenario;

namespace AnoMech.Scenarios.M10s.ArenaSplit;

public sealed class M10sArenaSplitAi : IScenarioAi<Rolls<M10sArenaSplitRolls>>
{
    public string Name => "Light party 1 west, 2 east. Inferno against the walls in role pairs, tank with ranged and healer with melee. Deep Blue's side takes clock spots round him; the far side fans out precisely and, for Double-dip, pairs meet in the middle, for Reverse the tank and melee meet. Then away from the steam, pair up for Freaky Pyrotation, light-party stack on the healer at the wall with knockback immunity";

    private enum Slot { Tank, Healer, Melee, Ranged }

    private static readonly Dictionary<PartyRole, (bool Second, Slot Slot)> Party = new()
    {
        [PartyRole.MainTank] = (false, Slot.Tank), [PartyRole.RegenHealer] = (false, Slot.Healer), [PartyRole.MeleeDpsA] = (false, Slot.Melee), [PartyRole.PhysRangedDps] = (false, Slot.Ranged),
        [PartyRole.OffTank] = (true, Slot.Tank), [PartyRole.ShieldHealer] = (true, Slot.Healer), [PartyRole.MeleeDpsB] = (true, Slot.Melee), [PartyRole.CasterDps] = (true, Slot.Ranged),
    };

    private static readonly Vector2 Blue = new(Scenario.BlueX, 0f);

    private static readonly Dictionary<Slot, Vector2> FarDrop = new()
    {
        [Slot.Ranged] = new(-13f, 19.3f), [Slot.Tank] = new(-19.3f, 16f), [Slot.Melee] = new(-19.3f, -16f), [Slot.Healer] = new(-13f, -19.3f),
    };

    private static readonly Dictionary<Slot, Vector2> NearDrop = new()
    {
        [Slot.Tank] = new(13f, -19.3f), [Slot.Ranged] = new(19.3f, -16f), [Slot.Melee] = new(19.3f, 16f), [Slot.Healer] = new(13f, 19.3f),
    };

    private static readonly Dictionary<Slot, (float Degrees, float Distance)> FarLine = new()
    {
        [Slot.Ranged] = (133f, 25.5f), [Slot.Tank] = (168f, 20f), [Slot.Melee] = (186f, 20f), [Slot.Healer] = (221f, 24f),
    };

    private static readonly Dictionary<Slot, float> NearLine = new()
    {
        [Slot.Tank] = 270f, [Slot.Ranged] = 315f, [Slot.Melee] = 0f, [Slot.Healer] = 45f,
    };

    private const float NearRadius = 5f;
    private const float FarMiddleDistance = 22f;
    private const float DoubleDipShift = 22.5f;
    private static readonly Vector2 PairSpot = new(10.5f, 8.5f);
    private static readonly Vector2 StackSpot = new(18.5f, 0f);

    public void Run(Rolls<M10sArenaSplitRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var sx = rolls.BlueEast ? 1f : -1f;
        var farIsSecond = !rolls.BlueEast;
        bool Far(PartyRole role) => Party[role].Second == farIsSecond;
        Slot SlotOf(PartyRole role) => Party[role].Slot;
        bool TankPair(PartyRole role) => SlotOf(role) is Slot.Tank or Slot.Ranged;

        IAiMove Plan(Func<PartyRole, Vector2> canonical) =>
            AiMove.Create(Enum.GetValues<PartyRole>().Select(role => { var p = canonical(role); return (Vector2?)new Vector2(p.X * sx, p.Y); }).ToArray()).NaturalOrder();

        ai.Move(0.3f, () => Plan(role => (Far(role) ? FarDrop : NearDrop)[SlotOf(role)]), jitter: 0.1f, sprint: true);
        ai.Move(Scenario.InfernoLands + 0.1f, () => Plan(role => Line(Far(role), SlotOf(role), 0f)), jitter: 0.1f, sprint: true);
        if (rolls.Reverse)
            ai.Move(Scenario.ConesLand + 0.12f, () => Plan(role => Far(role) && SlotOf(role) is Slot.Tank or Slot.Melee
                ? Toward((FarLine[Slot.Tank].Degrees + FarLine[Slot.Melee].Degrees) / 2f, FarMiddleDistance)
                : Line(Far(role), SlotOf(role), 0f)), jitter: 0.1f, sprint: true);
        else
            ai.Move(Scenario.ConesLand + 0.12f, () => Plan(role => Far(role)
                ? Toward(TankPair(role) ? (FarLine[Slot.Ranged].Degrees + FarLine[Slot.Tank].Degrees) / 2f : (FarLine[Slot.Melee].Degrees + FarLine[Slot.Healer].Degrees) / 2f, FarMiddleDistance)
                : Line(false, SlotOf(role), DoubleDipShift)), jitter: 0.1f, sprint: true);
        ai.Move(Scenario.RepeatLands + 0.12f, () => Plan(role => new Vector2(Far(role) ? -PairSpot.X : PairSpot.X, TankPair(role) ? PairSpot.Y : -PairSpot.Y)), jitter: 0.1f, sprint: true);
        ai.Move(Scenario.FreakyLands + 0.12f, () => Plan(role => new Vector2(Far(role) ? -StackSpot.X : StackSpot.X, TankPair(role) ? 0.4f : -0.4f)), jitter: 0.1f, sprint: true);
        ai.Kbi(Scenario.SwellLands - 2.5f);
    }

    private static Vector2 Line(bool far, Slot slot, float shift)
    {
        if (far)
        {
            var (degrees, distance) = FarLine[slot];
            return Toward(degrees, distance);
        }
        return Toward(NearLine[slot] + shift, NearRadius);
    }

    private static Vector2 Toward(float degrees, float distance)
    {
        var angle = degrees * MathF.PI / 180f;
        return Blue + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;
    }
}
