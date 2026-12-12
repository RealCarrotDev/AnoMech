using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M6s.SprayPain;

public sealed class M6sSprayPainAi : IScenarioAi<Rolls<M6sSprayPainRolls>>
{
    public string Name => "Step to the nearest spot outside the next five cacti; then the Heating Up tank goes to the east wall, the DPS to the west, and the rest stack in the middle";

    private const float CactusRadius = 10f;
    private const float Margin = 1.5f;
    private const float Reach = 15f;

    public void Run(Rolls<M6sSprayPainRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var at = new Vector2(0f, 15f);
        for (var i = 0; i < M6sSprayPainScenario.Waves.Length; i++)
        {
            at = NearestSafe(at, M6sSprayPainScenario.Waves[i]);
            var spot = at;
            var lands = M6sSprayPainScenario.FirstWaveStarts + i * M6sSprayPainScenario.WaveEvery + M6sSprayPainScenario.WaveCast;
            ai.Move(i == 0 ? 2f : lands - M6sSprayPainScenario.WaveEvery + 0.1f, () => Everyone(spot), jitter: 0.3f, sprint: true);
        }
        ai.Move(M6sSprayPainScenario.LastCacti + 0.1f, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)(
            role == rolls.HeatingTank ? new Vector2(18f, 0f)
            : role == rolls.HeatingDps ? new Vector2(-18f, 0f)
            : Vector2.Zero)).ToArray()).NaturalOrder(), jitter: 0.3f, sprint: true);
    }

    private static Vector2 NearestSafe(Vector2 from, Vector2[] cacti)
        => Grid().Where(p => cacti.All(c => Vector2.Distance(p, c) > CactusRadius + Margin)).MinBy(p => Vector2.DistanceSquared(p, from));

    private static IEnumerable<Vector2> Grid()
    {
        for (var x = -Reach; x <= Reach; x += 0.5f)
        for (var z = -Reach; z <= Reach; z += 0.5f)
            yield return new Vector2(x, z);
    }

    private static IAiMove Everyone(Vector2 spot) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)spot).ToArray()).NaturalOrder();
}
