using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using S = AnoMech.Scenarios.M12s.Slaughtershed.M12sSlaughtershedScenario;

namespace AnoMech.Scenarios.M12s.Slaughtershed;

public sealed class M12sSlaughtershedAi : IScenarioAi<Rolls<M12sSlaughtershedRolls>>
{
    public string Name => "Spreads to the open corner's four corners, the stack in the gap in the other north corner. Arms: line up just inside the first arm's shoulder and ride both knockbacks. Heads: start opposite the first head and cross after it";

    private static readonly Vector2[] SpreadSpots = [new(13.3f, -14.6f), new(19.7f, -14.6f), new(13.3f, -6.5f), new(19.7f, -6.3f)];
    private static readonly Vector2 StackSpot = new(-18.3f, -13.8f);
    private const float KnuckleStand = 15f;
    private static readonly Vector2 ScourgeStand = new(8f, -8f);

    public void Run(Rolls<M12sSlaughtershedRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var roles = Enum.GetValues<PartyRole>();
        var flip = rolls.Mirrored ? -1f : 1f;
        var first = rolls.First;

        ai.Move(0.5f, () => Each(roles, _ => Vector2.Zero), jitter: 0.3f, sprint: true);
        ai.Move(9.2f, () => Each(roles, role =>
        {
            var group = roles.Where(r => S.Spreads(rolls, r) == S.Spreads(rolls, role)).ToList();
            var spot = S.Spreads(rolls, role) ? SpreadSpots[group.IndexOf(role)] : StackSpot;
            return new Vector2(flip * spot.X, spot.Y);
        }), jitter: 0.1f, sprint: true);

        if (rolls.Knuckles)
        {
            ai.Move(S.BurstLands + 0.15f, () => Each(roles, _ => new Vector2(first * KnuckleStand, S.KnuckleZ)), jitter: 0.1f, sprint: true);
            ai.Move(S.KnucklesAt[0] + 0.7f, () => Each(roles, _ => new Vector2(-first * KnuckleStand, S.KnuckleZ)), jitter: 0.1f, sprint: true);
            ai.Move(S.KnucklesAt[1] + 0.7f, () => Each(roles, _ => new Vector2(first * KnuckleStand, S.KnuckleZ)), jitter: 0.1f, sprint: true);
        }
        else
        {
            ai.Move(S.BurstLands + 0.15f, () => Each(roles, _ => new Vector2(-first * ScourgeStand.X, ScourgeStand.Y)), jitter: 0.3f, sprint: true);
            ai.Move(S.ScourgeAt[0] + 0.1f, () => Each(roles, _ => new Vector2(first * ScourgeStand.X, ScourgeStand.Y)), jitter: 0.3f, sprint: true);
        }
    }

    private static IAiMove Each(PartyRole[] roles, Func<PartyRole, Vector2> at) =>
        AiMove.Create(roles.Select(r => (Vector2?)at(r)).ToArray()).NaturalOrder();
}
