using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M10s.Opener;

public sealed class M10sOpenerAi : IScenarioAi<Rolls<M10sOpenerRolls>>
{
    public string Name => "Tanks share north, spread on the clock, stack south and step west out of each fire";

    private static readonly Dictionary<PartyRole, float> ClockSpot = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 180f,
        [PartyRole.ShieldHealer] = 270f, [PartyRole.RegenHealer] = 90f,
        [PartyRole.MeleeDpsA] = 315f, [PartyRole.MeleeDpsB] = 45f,
        [PartyRole.CasterDps] = 225f, [PartyRole.PhysRangedDps] = 135f,
    };

    private static readonly Vector2[] PyrotationSpots = [new(0f, 4f), new(-7f, 4f), new(-14f, 4f), new(-14f, -4f)];

    public void Run(Rolls<M10sOpenerRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(2.5f, () => ByRole(role => role.IsTank() ? new Vector2(0f, -3f) : new Vector2(0f, 8f)), jitter: 0.2f);
        ai.Move(M10sOpenerScenario.ImpactLands + 0.2f, () => ByRole(role =>
        {
            var r = ClockSpot[role] * MathF.PI / 180f;
            return new Vector2(MathF.Sin(r), -MathF.Cos(r)) * 10f;
        }), jitter: 0.2f);
        ai.Move(M10sOpenerScenario.InfernoLands + 0.2f, () => ByRole(_ => PyrotationSpots[0]), jitter: 0.2f);
        var hits = M10sOpenerScenario.PyrotationHits;
        for (var i = 0; i < hits.Length; i++)
        {
            var next = PyrotationSpots[i + 1];
            ai.Move(hits[i] + M10sOpenerScenario.FireAfter + 0.1f, () => ByRole(_ => next), jitter: 0.2f, sprint: true);
        }
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
