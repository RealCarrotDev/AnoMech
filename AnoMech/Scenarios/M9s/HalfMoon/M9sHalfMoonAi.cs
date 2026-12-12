using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M9s.HalfMoon;

public sealed class M9sHalfMoonAi : IScenarioAi<Rolls<M9sHalfMoonRolls>>
{
    public string Name => "Start in the half hit second, cross once the first cleave lands";

    public void Run(Rolls<M9sHalfMoonRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var bearing = rolls.BossBearing;
        var leftFirst = rolls.Side.StartsLeft;
        var right = M9sHalfMoonScenario.AtBearing(bearing - MathF.PI / 2f, 5f);
        var left = -right;

        ai.Move(3f, () => Everyone(leftFirst ? right : left), jitter: 0.3f);
        ai.Move(M9sHalfMoonScenario.FirstLands + 0.1f, () => Everyone(leftFirst ? left : right), jitter: 0.3f, sprint: true);
    }

    private static IAiMove Everyone(Vector3 at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(_ => (Vector2?)new Vector2(at.X, at.Z)).ToArray()).NaturalOrder();
}
