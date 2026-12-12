using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M3s.BombarianSpecial.M3sBombarianSpecialScenario;

namespace AnoMech.Scenarios.M3s.BombarianSpecial;

public sealed class M3sBombarianSpecialAi : IScenarioAi<Rolls<M3sBombarianSpecialRolls>>
{
    public string Name => "Partners share a quadrant: out, in, then on the diagonal for the push; DPS dash back in to spread";

    private const float OutRadius = 12f;
    private const float InRadius = 3f;
    private const float PushRadius = 9.5f;
    private const float AfterPush = 19.5f;
    private const float DashIn = 12f;

    public void Run(Rolls<M3sBombarianSpecialRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(Scenario.SpecialAt + 6f, () => ByRole(role => Diagonal(role) * OutRadius));
        ai.Move(Scenario.OutAt + 0.1f, () => ByRole(role => Diagonal(role) * InRadius), sprint: true);
        ai.Move(Scenario.InAt + 0.1f, () => ByRole(role => Diagonal(role) * PushRadius), jitter: 0.1f);
        ai.Move(Scenario.PushAt + 1.5f, () => ByRole(role => Diagonal(role) * (rolls.Octoboom && role.IsDps() ? DashIn : AfterPush)), jitter: 0.1f);
    }

    private static Vector3 Diagonal(PartyRole role)
    {
        var quadrant = role switch
        {
            PartyRole.MainTank or PartyRole.MeleeDpsA => 7,
            PartyRole.OffTank or PartyRole.MeleeDpsB => 1,
            PartyRole.ShieldHealer or PartyRole.CasterDps => 3,
            _ => 5,
        };
        var b = quadrant * MathF.PI / 4f;
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b));
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
