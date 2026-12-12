using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M5s.DiscoInfernal.M5sDiscoInfernalScenario;

namespace AnoMech.Scenarios.M5s.DiscoInfernal;

public sealed class M5sDiscoInfernalAi : IScenarioAi<Rolls<M5sDiscoInfernalRolls>>
{
    public string Name => "Light party 1 west, 2 east; step a tile every flash; tanks and melee take the near spotlight, healers and ranged the far one";

    private const float AfterFlash = 0.25f;

    private static readonly PartyRole[] West = [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    public void Run(Rolls<M5sDiscoInfernalRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(Scenario.BurnAt + 0.5f, () => ByRole(role => Home(role, !rolls.LitEven(0))), jitter: 0.2f);
        for (var k = 1; k < Scenario.Flashes; k++)
        {
            var flash = k;
            ai.Move(Scenario.Flash(k - 1) + AfterFlash, () => ByRole(role => Spot(rolls, role, flash)), jitter: 0.2f, sprint: true);
        }
    }

    private static Vector3 Spot(Rolls<M5sDiscoInfernalRolls> rolls, PartyRole role, int flash)
    {
        var safeEven = !rolls.LitEven(flash);
        var shortBurn = rolls.ShortBurn.Contains(role);
        return flash switch
        {
            2 => InOut(role, rolls.InsideOut, safeEven),
            3 => InOut(role, !rolls.InsideOut, safeEven),
            5 when shortBurn => Spotlight(rolls, role),
            7 when !shortBurn => Spotlight(rolls, role),
            _ => Home(role, safeEven),
        };
    }

    private static float Side(PartyRole role) => West.Contains(role) ? -1f : 1f;

    private static Vector3 Home(PartyRole role, bool even) => OnColour(Side(role) * 7.5f, even);

    private static Vector3 InOut(PartyRole role, bool outside, bool even) => OnColour(Side(role) * (outside ? 12.5f : 2.5f), even);

    private static Vector3 OnColour(float x, bool even) =>
        new[] { new Vector3(x, 0f, -2.5f), new Vector3(x, 0f, 2.5f) }.First(p => M5sFloor.IsEven(p) == even);

    private static Vector3 Spotlight(Rolls<M5sDiscoInfernalRolls> rolls, PartyRole role)
    {
        var near = role.IsTank() || role is PartyRole.MeleeDpsA or PartyRole.MeleeDpsB;
        return Scenario.Spotlights.First(s => MathF.Sign(s.X) == Side(role) && M5sFloor.IsEven(s) == rolls.FirstEven
            && (MathF.Abs(s.X) < 5f) == near);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
