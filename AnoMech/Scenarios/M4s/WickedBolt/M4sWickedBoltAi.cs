using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M4s.WickedBolt;

public sealed class M4sWickedBoltAi : IScenarioAi<Rolls<M4sWickedBoltRolls>>
{
    public string Name => "Everyone stacks south of the boss";

    public void Run(Rolls<M4sWickedBoltRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(2.5f, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)new Vector2(0f, 4f)).ToArray()).NaturalOrder(), jitter: 0.3f);
    }
}
