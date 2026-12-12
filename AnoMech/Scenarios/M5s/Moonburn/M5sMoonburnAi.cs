using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M5s.Moonburn.M5sMoonburnScenario;

namespace AnoMech.Scenarios.M5s.Moonburn;

public sealed class M5sMoonburnAi : IScenarioAi<Rolls<M5sMoonburnRolls>>
{
    public string Name => "Light party 1 north or east, 2 south or west; tank and melee pair near the boss, healer and ranged by the wall; spreads take the zone's corners";

    private const float ZoneCentre = 15f;
    private const float PairOffset = 2.5f;
    private const float Corner = 3.5f;

    private static readonly PartyRole[] FirstParty = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M5sMoonburnRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(Scenario.FrogsAppear + 1f, () => ByRole(role => Spot(rolls, role)), jitter: 0.2f);
    }

    private static Vector3 Spot(Rolls<M5sMoonburnRolls> rolls, PartyRole role)
    {
        var first = FirstParty.Contains(role);
        var outward = rolls.NorthSouthSafe ? new Vector3(0f, 0f, first ? -1f : 1f) : new Vector3(first ? 1f : -1f, 0f, 0f);
        var lateral = new Vector3(-outward.Z, 0f, outward.X);
        var centre = outward * ZoneCentre;
        var nearBoss = role.IsTank() || role is PartyRole.MeleeDpsA or PartyRole.MeleeDpsB;
        if (rolls.Quarter)
            return centre + outward * (nearBoss ? -PairOffset : PairOffset) + lateral * (nearBoss ? -PairOffset : PairOffset);
        var left = !role.IsDps();
        return centre + outward * (nearBoss ? -Corner : Corner) + lateral * (left ? -Corner : Corner);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
