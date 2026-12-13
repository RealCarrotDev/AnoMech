using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M11s.PowerfulGust.M11sPowerfulGustScenario;

namespace AnoMech.Scenarios.M11s.PowerfulGust;

public sealed class M11sPowerfulGustAi : IScenarioAi<Rolls<M11sPowerfulGustRolls>>
{
    public string Name => "Two per tornado out by the wall behind it: supports to its left and DPS to its right, facing in";

    private static readonly Dictionary<PartyRole, (int Tornado, bool Left)> Bait = new()
    {
        [PartyRole.MainTank] = (0, true), [PartyRole.MeleeDpsA] = (0, false),
        [PartyRole.OffTank] = (1, true), [PartyRole.MeleeDpsB] = (1, false),
        [PartyRole.RegenHealer] = (2, true), [PartyRole.PhysRangedDps] = (2, false),
        [PartyRole.ShieldHealer] = (3, true), [PartyRole.CasterDps] = (3, false),
    };

    public void Run(Rolls<M11sPowerfulGustRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)Spot(role)).ToArray()).NaturalOrder(), jitter: 0.2f, sprint: true);
    }

    private static Vector2 Spot(PartyRole role)
    {
        var (index, left) = Bait[role];
        var outward = Vector2.Normalize(Scenario.Tornadoes[index]);
        var facingIn = -outward;
        var leftHand = new Vector2(facingIn.Y, -facingIn.X);
        return outward * 17f + leftHand * (left ? 6f : -6f);
    }
}
