using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M10s.FlameFloater;

public sealed class M10sFlameFloaterAi : IScenarioAi<Rolls<M10sFlameFloaterRolls>>
{
    public string Name => "Reverse L: first to the corner counterclockwise, second halfway along the next wall, third into the nook, fourth beside where he started; everyone else in the far corner";

    private static readonly Vector2[] Baits = [new(18.5f, -18.5f), new(-3f, -18.5f), new(13f, -12.5f), new(19f, 4f)];
    private static readonly Vector2[] Escapes = [new(5f, -6f), new(-3f, -9f), new(8f, -6f), new(12f, 8f)];
    private static readonly Vector2 Others = new(-10f, 10f);

    public void Run(Rolls<M10sFlameFloaterRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var targets = rolls.Targets;
        Vector2 At(Vector2 eastFrame) => M10sFlameFloaterScenario.Turn(eastFrame, rolls.Edge);

        Move(ai, 1.5f, r =>
        {
            var k = Index(targets, r);
            return At(k >= 0 ? Baits[k] : Others);
        }, 0.2f);
        for (var k = 0; k < 4; k++)
        {
            var order = k;
            Move(ai, M10sFlameFloaterScenario.Dashes[k] + 0.05f, r => r == targets[order] ? At(Escapes[order]) : null, 0.2f);
        }
    }

    private static int Index(System.Collections.Generic.IReadOnlyList<PartyRole> list, PartyRole role)
    {
        for (var i = 0; i < list.Count; i++)
            if (list[i] == role) return i;
        return -1;
    }

    private static void Move(AiManager ai, float at, Func<PartyRole, Vector2?> spot, float jitter) =>
        ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(spot).ToArray()).NaturalOrder(), jitter: jitter, sprint: true);
}
