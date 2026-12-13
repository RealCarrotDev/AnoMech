using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M11s.VoidStardust.M11sVoidStardustScenario;

namespace AnoMech.Scenarios.M11s.VoidStardust;

public sealed class M11sVoidStardustAi : IScenarioAi<Rolls<M11sVoidStardustRolls>>
{
    public string Name => "All stack north of him and step a quarter turn clockwise per Cometite; at the last, stay together for Crushing Comet or fan out from there for Comet";

    private static readonly Dictionary<PartyRole, Vector2> SpreadSpot = new()
    {
        [PartyRole.MainTank] = new(-9.5f, -3.5f), [PartyRole.OffTank] = new(-9.5f, 3.5f),
        [PartyRole.MeleeDpsA] = new(-2.5f, -3.5f), [PartyRole.MeleeDpsB] = new(-2.5f, 3.5f),
        [PartyRole.RegenHealer] = new(-15f, -10f), [PartyRole.ShieldHealer] = new(-15f, 10f),
        [PartyRole.PhysRangedDps] = new(-3f, -12f), [PartyRole.CasterDps] = new(-3f, 12f),
    };

    private const float Radius = 6f;

    public void Run(Rolls<M11sVoidStardustRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => Everyone(Drop(0)), jitter: 0.2f, sprint: true);
        for (var set = 0; set < Scenario.CometiteLands.Length; set++)
        {
            var next = Drop(set + 1);
            ai.Move(Scenario.CometiteMarked(set) + 0.1f, () => Everyone(next), jitter: 0.2f, sprint: true);
        }
        if (rolls.Spread)
            ai.Move(Scenario.CometiteLands[^1] + 0.1f, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)SpreadSpot[role]).ToArray()).NaturalOrder(), jitter: 0.2f, sprint: true);
    }

    private static Vector2 Drop(int step)
    {
        var b = step * MathF.PI / 2f;
        return new Vector2(MathF.Sin(b), -MathF.Cos(b)) * Radius;
    }

    private static IAiMove Everyone(Vector2 at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)at).ToArray()).NaturalOrder();
}
