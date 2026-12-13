using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M11s.Flatliner;

namespace AnoMech.Scenarios.M11s.ArcadionAvalanche;

public sealed class M11sArcadionAvalancheAi : IScenarioAi<Rolls<M11sArcadionAvalancheRolls>>
{
    public string Name => "Each light party stacks by the middle of its platform, takes its towers to be thrown off the grabbed platform, then runs to the far edge from the swing";

    public void Run(Rolls<M11sArcadionAvalancheRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        Move(ai, 0.5f, role => new Vector2(West(role) ? -9f : 9f, 0f), 0.5f);
        Move(ai, 13.3f, role =>
        {
            var t = M11sFlatlinerScenario.Tower(PairOf(role));
            return new Vector2(t.X, t.Y - MathF.Sign(t.Y) * 3f);
        }, 0.3f);
        Move(ai, 14.4f, role =>
        {
            var t = M11sFlatlinerScenario.Tower(PairOf(role));
            return MathF.Sign(t.X) == MathF.Sign(rolls.GrabbedSide)
                ? new Vector2(t.X - MathF.Sign(t.X) * 1.5f, t.Y)
                : new Vector2(t.X, t.Y - MathF.Sign(t.Y) * 1.5f);
        }, 0.15f);
        var edge = -rolls.SwingSide * 18.5f;
        Move(ai, 21.0f, role =>
        {
            var lane = Array.IndexOf(Enum.GetValues<PartyRole>(), role) % 4;
            return new Vector2(-rolls.GrabbedSide * (12f + lane * 2.5f), edge);
        }, 0.2f);
    }

    private static bool West(PartyRole role) => M11sArcadionAvalancheScenario.LightPartyOne.Contains(role);

    private static int PairOf(PartyRole role) =>
        Array.FindIndex(M11sFlatlinerScenario.Pairs, p => p.Contains(role));

    private static void Move(AiManager ai, float at, Func<PartyRole, Vector2> spot, float jitter) =>
        ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)spot(role)).ToArray()).NaturalOrder(),
            jitter: jitter, sprint: true);
}
