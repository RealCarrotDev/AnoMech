using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M3s.Opener;

public sealed class M3sOpenerAi : IScenarioAi<Rolls<M3sOpenerRolls>>
{
    public string Name => "Tanks share north, everyone else south";

    public void Run(Rolls<M3sOpenerRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(1f, () => AiMove.Create(Enum.GetValues<PartyRole>()
            .Select(role => (Vector2?)(role.IsTank() ? new Vector2(0f, -6f) : new Vector2(0f, 7f))).ToArray()).NaturalOrder());
    }
}
