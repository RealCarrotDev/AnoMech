using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.LightningCage.M4sLightningCageScenario;

namespace AnoMech.Scenarios.M4s.LightningCage;

public sealed class M4sLightningCageAi : IScenarioAi<Rolls<M4sLightningCageRolls>>
{
    public string Name => "Clock spots for the gleams; the burster takes its count's square, supports on one side and DPS the other, the rest the safe square";

    private static readonly Dictionary<PartyRole, float> ClockSpot = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 90f, [PartyRole.ShieldHealer] = 180f, [PartyRole.RegenHealer] = 270f,
        [PartyRole.MeleeDpsA] = 315f, [PartyRole.MeleeDpsB] = 45f, [PartyRole.CasterDps] = 135f, [PartyRole.PhysRangedDps] = 225f,
    };

    private static readonly float[] PairRows = [-12f, -4f, 4f, 12f];
    private static readonly float[] SpreadRows = [-15f, -5f, 5f, 15f];

    public void Run(Rolls<M4sLightningCageRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(Scenario.CondenserAt, () => ByRole(role =>
        {
            var r = ClockSpot[role] * MathF.PI / 180f;
            return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * 8f;
        }), jitter: 0.1f);
        ai.Move(Scenario.FirstCageLands - 6.5f, () => ByRole(role => CageSpot(rolls, role, rolls.FirstCage, shortTurn: true)), jitter: 0.1f);

        var v = -Scenario.Cleaved(rolls);
        var w = new Vector3(-v.Z, 0f, v.X);
        ai.Move(Scenario.FirstCageLands + 0.2f, () => ByRole(role =>
        {
            var supports = RoleGroup.Supports.Contains(role);
            var kind = Scenario.Kind(rolls, role);
            if (rolls.EightStar)
            {
                var row = SpreadRows[(int)kind];
                return v * (supports ? 4f : 13f) + w * row;
            }
            var pair = kind is CondenserKind.LongOnce or CondenserKind.ShortTwice ? 0 : 1;
            return v * 5f + w * PairRows[(supports ? 0 : 2) + pair];
        }), jitter: 0.1f);
        ai.Move(Scenario.SecondCageLands - 6.5f, () => ByRole(role => CageSpot(rolls, role, rolls.SecondCage, shortTurn: false)), jitter: 0.1f);
    }

    private static Vector3 CageSpot(Rolls<M4sLightningCageRolls> rolls, PartyRole role, int pattern, bool shortTurn)
    {
        var p = Scenario.Patterns[pattern];
        var kind = Scenario.Kind(rolls, role);
        if (Scenario.IsShort(kind) != shortTurn) return Scenario.CellCentre(p.Safe);
        var count = Scenario.Gleams(kind) + (shortTurn ? 0 : 1);
        var supports = RoleGroup.Supports.Contains(role);
        var cell = count >= 3 ? (supports ? p.ThreeA : p.ThreeB) : (supports ? p.TwoA : p.TwoB);
        return Scenario.CellCentre(cell);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
