using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M3s.Fusefield.M3sFusefieldScenario;

namespace AnoMech.Scenarios.M3s.Fusefield;

public sealed class M3sFusefieldAi : IScenarioAi<Rolls<M3sFusefieldRolls>>
{
    public string Name => "Wait beside your fuse; in role order, step onto its spark from the inside";

    private const float ParkRadius = 6.5f;
    private const float WaitInside = 2.0f;
    private static readonly float[] ShortPops = [16.5f, 20f, 23.5f, 27f];
    private static readonly float[] LongPops = [32f, 35.5f, 39f, 42.5f];

    public void Run(Rolls<M3sFusefieldRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var fuseOf = new Dictionary<PartyRole, int>();
        foreach (var isShort in new[] { true, false })
        {
            var fuses = Enumerable.Range(0, 8).Where(f => rolls.IsShort(f) == isShort).ToList();
            var poppers = Enum.GetValues<PartyRole>().Where(r => rolls.ShortBombarium(r) == isShort).ToList();
            for (var i = 0; i < 4; i++) fuseOf[poppers[i]] = fuses[i];
        }

        ai.Move(1f, () => ByRole(role => Park(fuseOf[role])), jitter: 0.1f);
        foreach (var isShort in new[] { true, false })
        {
            var poppers = Enum.GetValues<PartyRole>().Where(r => rolls.ShortBombarium(r) == isShort).ToList();
            var pops = isShort ? ShortPops : LongPops;
            for (var i = 0; i < 4; i++)
            {
                var (role, at) = (poppers[i], pops[i]);
                var fuse = fuseOf[role];
                var radius = Scenario.SparkRadius(isShort, at);
                var dir = Scenario.Direction(fuse);
                ai.Move(at - 3f, () => ByRole(r => r == role ? dir * (radius - WaitInside) : null), jitter: 0.1f);
                ai.Move(at, () => ByRole(r => r == role ? dir * (radius + 0.3f) : null), jitter: 0f);
                ai.Move(at + 1f, () => ByRole(r => r == role ? Park(fuse) : null), jitter: 0.1f);
            }
        }
    }

    private static Vector3 Park(int fuse)
    {
        var b = (fuse + 0.5f) * MathF.PI / 4f;
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b)) * ParkRadius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
