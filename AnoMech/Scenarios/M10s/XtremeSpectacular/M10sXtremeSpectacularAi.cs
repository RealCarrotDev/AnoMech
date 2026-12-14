using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M10s.XtremeSpectacular;

public sealed class M10sXtremeSpectacularAi : IScenarioAi<Rolls<M10sXtremeSpectacularRolls>>
{
    public string Name => "Light party 1 to the north edge, light party 2 to the south, back in once the raidwides end";

    private static readonly PartyRole[] North = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M10sXtremeSpectacularRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(2.0f, () => ByRole(role => new Vector2(LateralOf(role), North.Contains(role) ? -18f : 18f)), jitter: 0.2f);
        ai.Move(M10sXtremeSpectacularScenario.FinalLands + 0.5f, () => ByRole(role => new Vector2(LateralOf(role), North.Contains(role) ? -3f : 3f)), jitter: 0.2f);
    }

    private static float LateralOf(PartyRole role) => role switch
    {
        PartyRole.MainTank or PartyRole.OffTank => -6f,
        PartyRole.RegenHealer or PartyRole.ShieldHealer => -2f,
        PartyRole.MeleeDpsA or PartyRole.MeleeDpsB => 2f,
        _ => 6f,
    };

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
