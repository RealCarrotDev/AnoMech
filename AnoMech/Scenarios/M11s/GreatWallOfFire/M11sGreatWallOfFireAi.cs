using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M11s.GreatWallOfFire;

public sealed class M11sGreatWallOfFireAi : IScenarioAi<Rolls<M11sGreatWallOfFireRolls>>
{
    public string Name => "Tanks line up north with the main tank in front, turn 45 degrees and swap for the second line, then turn again; everyone else south";

    public void Run(Rolls<M11sGreatWallOfFireRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(2f, () => Positions(0f, mainTankFront: true), jitter: 0.2f);
        ai.Move(M11sGreatWallOfFireScenario.LineHits[0] + M11sGreatWallOfFireScenario.ExplosionLocks + 0.1f, () => Positions(45f, mainTankFront: false), jitter: 0.1f, sprint: true);
        ai.Move(M11sGreatWallOfFireScenario.LineHits[1] + M11sGreatWallOfFireScenario.ExplosionLocks + 0.1f, () => Positions(90f, mainTankFront: false), jitter: 0.1f, sprint: true);
    }

    private static IAiMove Positions(float bearingDegrees, bool mainTankFront)
    {
        var b = bearingDegrees * MathF.PI / 180f;
        var dir = new Vector2(MathF.Sin(b), -MathF.Cos(b));
        return AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)(role switch
        {
            PartyRole.MainTank => dir * (mainTankFront ? 5f : 8f),
            PartyRole.OffTank => dir * (mainTankFront ? 8f : 5f),
            _ => new Vector2(0f, 9f),
        })).ToArray()).NaturalOrder();
    }
}
