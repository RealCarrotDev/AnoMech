using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M3s.Fusedown;

public sealed class M3sFusedownAi : IScenarioAi<Rolls<M3sFusedownRolls>>
{
    public string Name => "Burning fuses spread by the bombs still to go off; the rest stack in the middle diamond";

    private static readonly Vector3[] BesideLongBombsNortheast =
        [new(0f, 0f, -11f), new(9f, 0f, -9f), new(11f, 0f, 0f), new(-9f, 0f, 9f)];

    private static readonly Vector3[] WhereShortBombsWereNortheast =
        [new(0f, 0f, 11f), new(-11f, 0f, 0f), new(-9f, 0f, -9f), new(9f, 0f, 9f)];

    private static readonly Vector3 DiamondNortheast = new(2f, 0f, -2f);

    public void Run(Rolls<M3sFusedownRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var flip = rolls.Flip;
        var shortGroup = rolls.ShortFuses;
        ai.Move(M3sFusedownScenario.BombsAppear + 1f, () => ByRole(role => shortGroup.Contains(role)
            ? BesideLongBombsNortheast[IndexIn(shortGroup, role)] * flip
            : DiamondNortheast * flip), jitter: 0.2f);
        ai.Move(M3sFusedownScenario.ShortGoesOff + 0.2f, () => ByRole(role => shortGroup.Contains(role)
            ? -DiamondNortheast * flip
            : WhereShortBombsWereNortheast[IndexIn(rolls.LongFuses, role)] * flip), jitter: 0.2f, sprint: true);
    }

    private static int IndexIn(RoleGroup group, PartyRole role) => group.Roles.ToList().IndexOf(role);

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
