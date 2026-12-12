using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M5s.BackUpDance.M5sBackUpDanceScenario;

namespace AnoMech.Scenarios.M5s.BackUpDance;

public sealed class M5sBackUpDanceAi : IScenarioAi<Rolls<M5sBackUpDanceRolls>>
{
    public string Name => "Each player owns a quarter of the clock; short timers take that quarter's spotlight first while long timers bait its frog from just outside, then swap";

    private const float BaitRadius = 9f;

    private static readonly Dictionary<PartyRole, int> Quarter = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.OffTank] = 1, [PartyRole.ShieldHealer] = 2, [PartyRole.RegenHealer] = 3,
        [PartyRole.PhysRangedDps] = 0, [PartyRole.CasterDps] = 1, [PartyRole.MeleeDpsB] = 2, [PartyRole.MeleeDpsA] = 3,
    };

    public void Run(Rolls<M5sBackUpDanceRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(Scenario.FrogsAppear, () => ByRole(role => Spot(rolls, role, 0)), jitter: 0.2f);
        ai.Move(Scenario.Baits[0] + 0.3f, () => ByRole(role => Spot(rolls, role, 1)), jitter: 0.2f, sprint: true);
    }

    private static Vector3 Spot(Rolls<M5sBackUpDanceRolls> rolls, PartyRole role, int set)
    {
        var lightNow = rolls.ShortBurn.Contains(role) == (set == 0);
        var frogsInter = rolls.FrogsIntercardinal(set);
        return lightNow
            ? Scenario.OnBearing(Scenario.Bearing(Quarter[role], !frogsInter), Scenario.SpotlightDistance)
            : Scenario.OnBearing(Scenario.Bearing(Quarter[role], frogsInter), BaitRadius);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
