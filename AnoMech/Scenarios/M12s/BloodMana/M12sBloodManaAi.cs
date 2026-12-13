using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M12s.BloodMana.M12sBloodManaScenario;

namespace AnoMech.Scenarios.M12s.BloodMana;

public sealed class M12sBloodManaAi : IScenarioAi<Rolls<M12sBloodManaRolls>>
{
    public string Name => "Stand just north or south of the hole with the side cones and donut, then run to the other hole. Betas take Netherworld under Lindwurm for Near or far south for Far; Alphas the other way";

    public void Run(Rolls<M12sBloodManaRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var roles = Enum.GetValues<PartyRole>();
        Vector2 NextTo(float side, PartyRole role) => new(side * S.HoleX, Array.IndexOf(roles, role) % 2 == 0 ? -3f : 3f);

        ai.Move(0.5f, () => Each(role => NextTo(rolls.First, role)), jitter: 0.3f, sprint: true);
        ai.Move(S.WavesAt[0] + 0.1f, () => Each(role => NextTo(-rolls.First, role)), jitter: 0.3f, sprint: true);
        ai.Move(S.WavesAt[1] + 0.1f, () => Each(role =>
            rolls.IsBeta(role) == rolls.Near ? new Vector2(0f, 1.5f) : new Vector2(0f, rolls.Near ? -9f : 17f)), jitter: 0.3f, sprint: true);
    }

    private static IAiMove Each(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(r => (Vector2?)at(r)).ToArray()).NaturalOrder();
}
