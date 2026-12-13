using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M12s.IdyllicDream.M12sIdyllicDreamScenario;

namespace AnoMech.Scenarios.M12s.IdyllicDream;

public sealed class M12sIdyllicDreamAi : IScenarioAi<Rolls<M12sIdyllicDreamRolls>>
{
    public string Name => "Remember the clones; when Twisted Vision brings them back, stand 13 east or west, 4 toward the clone with north-south cones";

    public void Run(Rolls<M12sIdyllicDreamRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var roles = Enum.GetValues<PartyRole>();
        ai.Move(0.5f, () => Each(_ => new Vector2(0f, 0f)), jitter: 0.5f);
        ai.Move(S.ReturnAt, () => Each(role => new Vector2(Array.IndexOf(roles, role) % 2 == 0 ? -13f : 13f, -rolls.Sideways * 4f)), jitter: 0.3f, sprint: true);
    }

    private static IAiMove Each(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(r => (Vector2?)at(r)).ToArray()).NaturalOrder();
}
