using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M9s.Aetherletting.M9sAetherlettingScenario;

namespace AnoMech.Scenarios.M9s.Aetherletting;

public sealed class M9sAetherlettingAi : IScenarioAi<Rolls<M9sAetherlettingRolls>>
{
    public string Name => "Static Aetherletting: sit just counterclockwise of your clock spot, stepping into whichever of the two slices has fired; drop the puddle there, then all into the exact middle";

    private static readonly Dictionary<PartyRole, int> Clock = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsB] = 1, [PartyRole.OffTank] = 2, [PartyRole.CasterDps] = 3,
        [PartyRole.ShieldHealer] = 4, [PartyRole.PhysRangedDps] = 5, [PartyRole.RegenHealer] = 6, [PartyRole.MeleeDpsA] = 7,
    };

    private const float Radius = 18f;
    private const float Inside = MathF.PI / 45f;

    public void Run(Rolls<M9sAetherlettingRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => Spot(role, rolls, Scenario.FirstConeLands - 1f)), jitter: 0.2f, sprint: true);
        for (var wave = 0; wave < Scenario.Waves; wave++)
        {
            var after = Scenario.ConeLands(wave) + 0.1f;
            ai.Move(after, () => ByRole(role => Spot(role, rolls, after)), jitter: 0.2f);
        }
        ai.Move(Scenario.SpreadLands(Scenario.MarkOrder.Length - 1) + 0.2f, () => ByRole(_ => Vector3.Zero), jitter: 0.2f, sprint: true);
    }

    private static Vector3 Spot(PartyRole role, Rolls<M9sAetherlettingRolls> rolls, float time)
    {
        var own = Clock[role];
        var behind = (own + 7) % 8;
        var ownFires = Scenario.ConeLands(rolls.WaveOf(own % 4));
        var behindFires = Scenario.ConeLands(rolls.WaveOf(behind % 4));
        var earlier = ownFires < behindFires ? own : behind;
        var later = earlier == own ? behind : own;
        var slice = time > Math.Min(ownFires, behindFires) ? earlier : later;
        var edge = Scenario.SliceBearing(own) - MathF.PI / 8f;
        var bearing = slice == own ? edge + Inside : edge - Inside;
        return new Vector3(MathF.Sin(bearing) * Radius, 0f, -MathF.Cos(bearing) * Radius);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
