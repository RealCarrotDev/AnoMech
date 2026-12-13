using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M11s.Flatliner;

public sealed class M11sFlatlinerAi : IScenarioAi<Rolls<M11sFlatlinerRolls>>
{
    public string Name => "Light party 1 west, 2 east; tanks and ranged take the north towers; tethers get thrown across and stretch to the far wall, the rest bait Fire Breath and fan out";

    private static readonly Vector2[] PreyRoute = [new(6.8f, -1.5f), new(7f, -9f)];
    private static readonly Vector2[] TetherRoute = [new(11f, -3f), new(18f, -3f)];
    private static readonly Vector2 PreyMidInner = new(21f, -11f), PreyFinalInner = new(14f, -12f);
    private static readonly Vector2 PreyMidOuter = new(8f, -17f), PreyFinalOuter = new(22f, -4f);
    private static readonly Vector2 TetherMidInner = new(18f, -18f), TetherFinalInner = new(11f, -19f);
    private static readonly Vector2 TetherMidOuter = new(25f, -12f), TetherFinalOuter = new(21f, -19f);

    public void Run(Rolls<M11sFlatlinerRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var plans = new Dictionary<PartyRole, (float Side, float North, bool Tethered)>();
        for (var pair = 0; pair < M11sFlatlinerScenario.Pairs.Length; pair++)
        {
            var tower = M11sFlatlinerScenario.Tower(pair);
            var tethered = M11sFlatlinerScenario.Tethered(rolls, pair);
            foreach (var role in M11sFlatlinerScenario.Pairs[pair])
            {
                var isTethered = role == tethered;
                var side = MathF.Sign(tower.X) * (isTethered ? -1f : 1f);
                var north = MathF.Sign(tower.Y) * (isTethered ? -1f : 1f);
                plans[role] = (side, north, isTethered);
            }
        }

        Move(ai, 2f, role => new Vector2(LightPartyWest(role) ? -1.5f : 1.5f, 0f), 0.2f);
        Move(ai, 8.5f, role =>
        {
            var pair = PairOf(role);
            var t = M11sFlatlinerScenario.Tower(pair);
            return new Vector2(t.X, t.Y - MathF.Sign(t.Y) * 3f);
        }, 0.3f);
        Move(ai, 25.5f, role =>
        {
            var pair = PairOf(role);
            var t = M11sFlatlinerScenario.Tower(pair);
            return plans[role].Tethered
                ? new Vector2(t.X - MathF.Sign(t.X) * 1.5f, t.Y)
                : new Vector2(t.X, t.Y - MathF.Sign(t.Y) * 1.5f);
        }, 0.15f);

        var outer = rolls.MeteorainOnOuterHalf;
        Move(ai, 35.6f, role => Place(plans[role], plans[role].Tethered ? TetherRoute[0] : PreyRoute[0]), 0.2f);
        Move(ai, 42.65f, role => Place(plans[role], plans[role].Tethered ? TetherRoute[1] : PreyRoute[1]), 0.2f);
        Move(ai, 44.65f, role => Place(plans[role], plans[role].Tethered
            ? (outer ? TetherMidInner : TetherMidOuter)
            : (outer ? PreyMidInner : PreyMidOuter)), 0.2f);
        Move(ai, 46.65f, role => Place(plans[role], plans[role].Tethered
            ? (outer ? TetherFinalInner : TetherFinalOuter)
            : (outer ? PreyFinalInner : PreyFinalOuter)), 0.2f);
    }

    private static Vector2 Place((float Side, float North, bool Tethered) plan, Vector2 northEast) =>
        new(northEast.X * plan.Side, -northEast.Y * plan.North);

    private static bool LightPartyWest(PartyRole role) =>
        role is PartyRole.MainTank or PartyRole.ShieldHealer or PartyRole.MeleeDpsA or PartyRole.PhysRangedDps;

    private static int PairOf(PartyRole role) =>
        Array.FindIndex(M11sFlatlinerScenario.Pairs, p => p.Contains(role));

    private static void Move(AiManager ai, float at, Func<PartyRole, Vector2> spot, float jitter) =>
        ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)spot(role)).ToArray()).NaturalOrder(),
            jitter: jitter, sprint: true);
}
