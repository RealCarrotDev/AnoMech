using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M7s.Stoneringers.M7sStoneringersScenario;

namespace AnoMech.Scenarios.M7s.Stoneringers;

public sealed class M7sStoneringersAi : IScenarioAi<Rolls<M7sStoneringersRolls>>
{
    public string Name => "Stand on the glowing weapon's side, near his wall for the sword or far for the club, and stay there through the lariat; spread in two columns either side of Glower Power, then all into the tower";

    private static readonly Dictionary<PartyRole, (int Row, int Column)> SpreadSlot = new()
    {
        [PartyRole.MainTank] = (0, 0), [PartyRole.OffTank] = (0, 3), [PartyRole.MeleeDpsA] = (0, 1), [PartyRole.MeleeDpsB] = (0, 2),
        [PartyRole.RegenHealer] = (1, 0), [PartyRole.ShieldHealer] = (1, 3), [PartyRole.PhysRangedDps] = (1, 1), [PartyRole.CasterDps] = (1, 2),
    };

    private static readonly float[] NearLaterals = [-16f, -9f, 9f, 16f];
    private static readonly float[] NearDepths = [5f, 13f];
    private static readonly float[] FarLaterals = [-17f, -10f, 10f, 17f];
    private static readonly float[] FarDepths = [27f, 35f];

    public void Run(Rolls<M7sStoneringersRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var first = rolls.FirstWall;
        var second = rolls.SecondWall;
        var nearFirst = !rolls.ClubGlows;
        ai.Move(0.5f, () => Everyone(Vector3.Zero), jitter: 1f);
        ai.Move(Scenario.FirstJumpAt + 0.5f, () => Everyone(Scenario.FromWall(first, nearFirst ? 11f : 23f, 16f * rolls.SafeSide)), jitter: 0.5f, sprint: true);
        ai.Move(Scenario.SecondJumpAt + 0.2f, () => ByRole(role => SpreadSpot(role, second, !nearFirst)), jitter: 0.2f, sprint: true);
        ai.Move(Scenario.GlowerLands + 0.1f, () => Everyone(Vector3.Zero), jitter: 1f, sprint: true);
    }

    private static Vector3 SpreadSpot(PartyRole role, float wall, bool near)
    {
        var (row, column) = SpreadSlot[role];
        return Scenario.FromWall(wall, (near ? NearDepths : FarDepths)[row], (near ? NearLaterals : FarLaterals)[column]);
    }

    private static IAiMove Everyone(Vector3 at) => ByRole(_ => at);

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
