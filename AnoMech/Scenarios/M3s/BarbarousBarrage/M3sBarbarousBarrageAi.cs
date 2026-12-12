using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M3s.BarbarousBarrage.M3sBarbarousBarrageScenario;

namespace AnoMech.Scenarios.M3s.BarbarousBarrage;

public sealed class M3sBarbarousBarrageAi : IScenarioAi<Rolls<M3sBarbarousBarrageRolls>>
{
    public string Name => "Tanks and melee north or east; supports thrown left, DPS right; middle tower behind the boss";

    private const float MiddleSpot = 2f;
    private const float MiddleKnock = 15f;

    public void Run(Rolls<M3sBarbarousBarrageRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var ns = rolls.NorthSouth;
        var at = Scenario.BarrageAt;
        var back = -Bearing(rolls.MistBearing);

        ai.Move(at + 6f, () => ByRole(role => M3sBarrageAi.FourTowerSpot(ns, role)), jitter: 0f);
        ai.Move(at + M3sBarrage.FourAfterCast + 1.3f, () => ByRole(role => M3sBarrageAi.CornerSpot(ns, role)), jitter: 0f);
        ai.Move(at + M3sBarrage.TwoAfterCast + 1.2f, () => ByRole(_ => back * MiddleSpot), jitter: 0f);
        ai.Move(at + M3sBarrage.EightAfterCast + 1.2f, () => ByRole(_ => back * (MiddleSpot + MiddleKnock)), jitter: 0f);
    }

    private static Vector3 Bearing(float b) => new(MathF.Sin(b), 0f, -MathF.Cos(b));

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
