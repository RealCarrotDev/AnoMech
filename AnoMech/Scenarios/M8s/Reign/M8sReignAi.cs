using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M8s.Reign;

public sealed class M8sReignAi : IScenarioAi<Rolls<M8sReignRolls>>
{
    public string Name => "Tanks nearest the landing, one light party on each side of the dash";

    public void Run(Rolls<M8sReignRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var head = rolls.HeadBearing;
        var h = new Vector2(MathF.Sin(head), -MathF.Cos(head));
        var p = new Vector2(MathF.Cos(head), MathF.Sin(head));
        var cleave = rolls.Kind.Cleave;

        ai.Move(3f, () => ByRole(role => Spot(h, p, role, cleave ? Eminent.Wait : Revolutionary.Wait)), jitter: 0.2f);
        ai.Move(M8sReignScenario.PuddlesDone + 0.1f, () => ByRole(role => Spot(h, p, role, cleave ? Eminent.AfterPuddles : Revolutionary.Final)), jitter: 0.2f);
        ai.Move(M8sReignScenario.DashLands + 0.1f, () => ByRole(role => Spot(h, p, role, cleave ? Eminent.Final : Revolutionary.Final)), jitter: 0.2f, sprint: true);
    }

    private static class Eminent
    {
        public static readonly (Vector2 Tank, Vector2 Party) Wait = (new(-14f, 7f), new(-13f, 10f));
        public static readonly (Vector2 Tank, Vector2 Party) AfterPuddles = (new(-14f, 7f), new(-8.5f, 6.5f));
        public static readonly (Vector2 Tank, Vector2 Party) Final = (new(-10.5f, 1.5f), new(-8.5f, 6.5f));
    }

    private static class Revolutionary
    {
        public static readonly (Vector2 Tank, Vector2 Party) Wait = (new(2.5f, 11.3f), new(13f, 7f));
        public static readonly (Vector2 Tank, Vector2 Party) Final = (new(2.5f, 11.3f), new(11.5f, 3.75f));
    }

    private static bool PlusSide(PartyRole role) =>
        role is PartyRole.MainTank or PartyRole.ShieldHealer or PartyRole.MeleeDpsA or PartyRole.CasterDps;

    private static Vector2 Spot(Vector2 h, Vector2 p, PartyRole role, (Vector2 Tank, Vector2 Party) layout)
    {
        var at = role.IsTank() ? layout.Tank : layout.Party;
        return h * at.X + p * (PlusSide(role) ? at.Y : -at.Y);
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
