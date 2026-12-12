using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.ElectropeTransplant.M4sElectropeTransplantScenario;

namespace AnoMech.Scenarios.M4s.ElectropeTransplant;

public sealed class M4sElectropeTransplantAi : IScenarioAi<Rolls<M4sElectropeTransplantRolls>>
{
    public string Name => "Support and DPS alternate round the clock; step into each slice just hit; marked player behind, clockwise neighbour in front";

    private static readonly PartyRole[] Clock =
    [
        PartyRole.MainTank, PartyRole.MeleeDpsA, PartyRole.OffTank, PartyRole.MeleeDpsB,
        PartyRole.RegenHealer, PartyRole.PhysRangedDps, PartyRole.ShieldHealer, PartyRole.CasterDps,
    ];

    private const float SpreadRadius = 10f;
    private const float MarkedRadius = 13f;
    private const float PartnerRadius = 6f;

    public void Run(Rolls<M4sElectropeTransplantRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        for (var r = 0; r < Scenario.Volleys.Length; r++)
        {
            var round = r;
            for (var v = 0; v < Scenario.Volleys[r].Length; v++)
            {
                var volley = v;
                var at = v == 0 ? (r == 0 ? Scenario.TransplantAt + 1f : Scenario.Volleys[r - 1][^1] + 0.2f) : Scenario.Volleys[r][v - 1] + 0.2f;
                ai.Move(at, () => ByRole(role => SpotBefore(rolls, round, volley, role)), jitter: 0.1f);
            }
        }
    }

    private static Vector3 SpotBefore(Rolls<M4sElectropeTransplantRolls> rolls, int round, int volley, PartyRole role)
    {
        var slot = Array.IndexOf(Clock, role);
        if (volley == Scenario.FissuresVolley)
        {
            var marked = rolls.Conduction(round).Roles.Contains(role);
            return OnRay(marked ? slot : slot + 1, marked ? MarkedRadius : PartnerRadius);
        }
        var bearing = slot * MathF.PI / 4f + (volley % 2 == 0 ? MathF.PI / 8f : 0f);
        return new Vector3(MathF.Sin(bearing), 0f, MathF.Cos(bearing)) * SpreadRadius;
    }

    private static Vector3 OnRay(int slot, float radius)
    {
        var bearing = slot * MathF.PI / 4f;
        return new Vector3(MathF.Sin(bearing), 0f, MathF.Cos(bearing)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
