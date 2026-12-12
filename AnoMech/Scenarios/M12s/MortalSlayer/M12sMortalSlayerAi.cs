using System;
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
    public string Name => "Healers, then melee, then ranged step up for the green orbs; tanks take the purple";

    private static readonly PartyRole[][] GreenPairs =
    [
        [PartyRole.ShieldHealer, PartyRole.RegenHealer],
        [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB],
        [PartyRole.CasterDps, PartyRole.PhysRangedDps],
    ];

    private static readonly PartyRole[] Tanks = [PartyRole.MainTank, PartyRole.OffTank];

    public void Run(Rolls<M12sMortalSlayerRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var waves = M12sMortalSlayerScenario.Waves;
        PartyRole[] Soakers(int w) => rolls.IsPurple(w) ? Tanks : GreenPairs[rolls.GreenWavesBefore(w)];

        ai.Move(3f, () => ByRole(role => Spot(role, Soakers(0), Soakers(1))), jitter: 0.2f);
        for (var wave = 1; wave < waves.Length; wave++)
        {
            var now = Soakers(wave);
            var next = wave + 1 < waves.Length ? Soakers(wave + 1) : [];
            ai.Move(waves[wave - 1] + 1.1f, () => ByRole(role => Spot(role, now, next)), jitter: 0.2f, sprint: true);
        }
        ai.Move(waves[^1] + 1.1f, () => ByRole(_ => new Vector2(0f, 10f)), jitter: 0.2f);
    }

    private static Vector2 Spot(PartyRole role, PartyRole[] soaking, PartyRole[] onDeck)
    {
        var i = Array.IndexOf(soaking, role);
        if (i >= 0) return new Vector2(i == 0 ? -10f : 10f, -14f);
        var j = Array.IndexOf(onDeck, role);
        if (j >= 0) return new Vector2(j == 0 ? -10f : 10f, -4f);
        return new Vector2(0f, 10f);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
