using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M12s.PhagocyteSpotlight;

public sealed class M12sPhagocyteSpotlightAi : IScenarioAi<Rolls<M12sPhagocyteSpotlightRolls>>
{
    public string Name => "Everyone in their own lane, seven steps north after every puddle";

    public void Run(Rolls<M12sPhagocyteSpotlightRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var drops = M12sPhagocyteSpotlightScenario.Drops;
        ai.Move(2.5f, () => Row(14f), jitter: 0.1f);
        for (var i = 0; i < drops.Length; i++)
        {
            var z = 14f - 7f * (i + 1);
            ai.Move(drops[i] + 0.1f, () => Row(z), jitter: 0.1f);
        }
    }

    private static IAiMove Row(float z) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select((_, lane) => (Vector2?)new Vector2(-14f + 4f * lane, z)).ToArray());
}
