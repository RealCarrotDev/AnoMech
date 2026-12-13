using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M11s.RawSteel;

public sealed class M11sRawSteelAi : IScenarioAi<Rolls<M11sRawSteelRolls>>
{
    public string Name => "Axe: tanks together in front, everyone else spread round the back. Scythe: main tank in front, off tank out to the side, everyone else stacked behind";

    private static readonly Dictionary<PartyRole, float> AxeSpread = new()
    {
        [PartyRole.RegenHealer] = 270f, [PartyRole.MeleeDpsA] = 234f, [PartyRole.PhysRangedDps] = 198f,
        [PartyRole.CasterDps] = 162f, [PartyRole.MeleeDpsB] = 126f, [PartyRole.ShieldHealer] = 90f,
    };

    public void Run(Rolls<M11sRawSteelRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => rolls.Axe ? AxeSpot(role) : ScytheSpot(role)), jitter: 0.2f, sprint: true);
    }

    private static Vector3 AxeSpot(PartyRole role) =>
        role.IsTank() ? AtBearing(0f, 5f) : AtBearing(AxeSpread[role], 12f);

    private static Vector3 ScytheSpot(PartyRole role) => role switch
    {
        PartyRole.MainTank => AtBearing(0f, 5f),
        PartyRole.OffTank => AtBearing(110f, 6f),
        _ => AtBearing(180f, 4f),
    };

    private static Vector3 AtBearing(float degrees, float radius)
    {
        var b = degrees * MathF.PI / 180f;
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
