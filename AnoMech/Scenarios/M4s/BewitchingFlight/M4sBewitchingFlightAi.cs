using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M4s.BewitchingFlight.M4sBewitchingFlightScenario;

namespace AnoMech.Scenarios.M4s.BewitchingFlight;

public sealed class M4sBewitchingFlightAi : IScenarioAi<Rolls<M4sBewitchingFlightRolls>>
{
    public string Name => "Stack in a gap of the criss-cross, spread down the safe strips by light party, then four near and four far";

    private static readonly float[] GapRows = [-17.5f, -7.5f, 2.5f, 12.5f];
    private const float NearRow = 4f;
    private const float FarRow = 13f;

    public void Run(Rolls<M4sBewitchingFlightRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var m = rolls.Mirror;
        var lines = Scenario.Lines(rolls);
        var gap = new Vector3((lines[2] + lines[3]) / 2f, 0f, 2.5f);
        ai.Move(3f, () => ByRole(_ => gap), jitter: 0.1f);

        var sides = Columns(rolls, sidesSafe: true);
        var middle = Columns(rolls, sidesSafe: false);
        var firstColumns = rolls.InnerFirst ? sides : middle;
        ai.Move(Scenario.CrissCross + 0.3f, () => ByRole(role => new Vector3(firstColumns[Party(role)], 0f, GapRows[Slot(role)])), jitter: 0.1f);

        var near = rolls.Near != rolls.Forked.Contains(PartyRole.MainTank) ? RoleGroup.Supports : RoleGroup.Dps;
        var lateColumns = rolls.InnerFirst ? middle : sides;
        ai.Move(Scenario.SpreadLands + 0.3f, () => ByRole(role =>
        {
            var close = near.Contains(role);
            var row = rolls.InnerFirst ? (close ? NearRow : FarRow) : (close ? 3.5f : 14f);
            var side = Slot(role) < 2 ? -1f : 1f;
            return new Vector3(lateColumns[Party(role)], 0f, side * row);
        }), jitter: 0.1f);
    }

    private static float[] Columns(Rolls<M4sBewitchingFlightRolls> rolls, bool sidesSafe)
    {
        var lines = Scenario.Lines(rolls).OrderBy(x => x).ToArray();
        if (sidesSafe)
        {
            var west = (-M4sConstants.FirstArenaHalfWidth + lines[1] - Scenario.BurstHalfWidth) / 2f;
            var east = (M4sConstants.FirstArenaHalfWidth + lines[3] + Scenario.BurstHalfWidth) / 2f;
            return [west, east];
        }
        var low = lines[0] + Scenario.BurstHalfWidth;
        var high = lines[4] - Scenario.BurstHalfWidth;
        var mid = 0f;
        return [(low + mid - Scenario.LineHalfWidth) / 2f, (high + mid + Scenario.LineHalfWidth) / 2f];
    }

    private static int Party(PartyRole role) => role is PartyRole.MainTank or PartyRole.ShieldHealer or PartyRole.MeleeDpsA or PartyRole.PhysRangedDps ? 0 : 1;

    private static int Slot(PartyRole role) => role switch
    {
        PartyRole.MainTank or PartyRole.OffTank => 0,
        PartyRole.MeleeDpsA or PartyRole.MeleeDpsB => 1,
        PartyRole.ShieldHealer or PartyRole.RegenHealer => 2,
        _ => 3,
    };

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
