using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M10s.Snaking.M10sSnakingScenario;

namespace AnoMech.Scenarios.M10s.Snaking;

public sealed class M10sSnakingAi : IScenarioAi<Rolls<M10sSnakingRolls>>
{
    public string Name => "Light party 1 under Deep Blue, light party 2 under Red Hot. Fire team drops Inferno in a line by the east wall and steps in; water team aims cones two north and two south of Deep Blue, then takes the middle. Both tanks share Hot Impact in the centre, everyone else apart";

    private static readonly Dictionary<PartyRole, (bool Second, int Slot)> Party = new()
    {
        [PartyRole.MainTank] = (false, 0), [PartyRole.RegenHealer] = (false, 1), [PartyRole.MeleeDpsA] = (false, 2), [PartyRole.PhysRangedDps] = (false, 3),
        [PartyRole.OffTank] = (true, 0), [PartyRole.ShieldHealer] = (true, 1), [PartyRole.MeleeDpsB] = (true, 2), [PartyRole.CasterDps] = (true, 3),
    };

    private static readonly Vector2[] BaitOffsets = [new(-0.5f, -0.5f), new(0.5f, -0.5f), new(-0.5f, 0.5f), new(0.5f, 0.5f)];
    private static readonly Vector2[] FireDrops = [new(16f, -9f), new(16f, -3f), new(16f, 3f), new(16f, 9f)];
    private static readonly Vector2[] FireOut = [new(9.5f, -4.5f), new(9.5f, -1.5f), new(9.5f, 1.5f), new(9.5f, 4.5f)];
    private static readonly (float Degrees, float Distance)[] WaterLines = [(-50f, 10f), (-85f, 8f), (60f, 12f), (88f, 14f)];
    private static readonly Vector2[] WaterMiddle = [new(-5f, -10f), new(-10f, -10f), new(-5f, -6f), new(-10f, -6f)];
    private static readonly Vector2 TankStack = new(3f, 0f);
    private static readonly Vector2[] FireClear = [new(10f, -5f), new(10f, 0f), new(10f, 5f)];
    private static readonly Vector2[] WaterClear = [new(-6f, -6f), new(-6f, 0f), new(-6f, 6f)];

    public void Run(Rolls<M10sSnakingRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var fireIsSecond = rolls.Closest;
        bool Fire(PartyRole role) => Party[role].Second == fireIsSecond;
        int Slot(PartyRole role) => Party[role].Slot;

        ai.Move(0.5f, () => ByRole(role => (Party[role].Second ? Scenario.RedHotMiddle : Scenario.DeepBlueMiddle) + BaitOffsets[Slot(role)]), jitter: 0.1f, sprint: true);
        ai.Move(Scenario.DebuffsAt + 0.4f, () => ByRole(role => Fire(role) ? FireDrops[Slot(role)] : WaterLine(Slot(role))), jitter: 0.2f, sprint: true);
        ai.Move(Scenario.InfernoLands + 0.15f, () => ByRole(role => Fire(role) ? FireOut[Slot(role)] : WaterLine(Slot(role))), jitter: 0.1f, sprint: true);
        ai.Move(Scenario.ConesLand + 0.15f, () => ByRole(role => Fire(role) ? FireOut[Slot(role)] : WaterMiddle[Slot(role)]), jitter: 0.1f, sprint: true);
        ai.Move(Scenario.RepeatLands + 0.5f, () => ByRole(role => Slot(role) == 0 ? TankStack : (Fire(role) ? FireClear : WaterClear)[Slot(role) - 1]), jitter: 0.2f, sprint: true);
    }

    private static Vector2 WaterLine(int slot)
    {
        var (degrees, distance) = WaterLines[slot];
        var angle = degrees * MathF.PI / 180f;
        return Scenario.DeepBlueWest + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
