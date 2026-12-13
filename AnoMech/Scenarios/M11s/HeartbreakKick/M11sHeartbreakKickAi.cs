using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M11s.HeartbreakKick;

public sealed class M11sHeartbreakKickAi : IScenarioAi<Rolls<M11sHeartbreakKickRolls>>
{
    public string Name => "Everyone stacks in the middle tower and stays for every hit";

    public void Run(Rolls<M11sHeartbreakKickRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(2f, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(0f, 1.5f)).ToArray()).NaturalOrder(), jitter: 1.0f);
    }
}
