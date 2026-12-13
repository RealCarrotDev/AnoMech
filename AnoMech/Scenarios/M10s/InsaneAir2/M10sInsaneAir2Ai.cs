using System;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M10s.InsaneAir;
using S = AnoMech.Scenarios.M10s.InsaneAir2.M10sInsaneAir2Scenario;

namespace AnoMech.Scenarios.M10s.InsaneAir2;

public sealed class M10sInsaneAir2Ai : IScenarioAi<Rolls<M10sInsaneAir2Rolls>>
{
    public string Name => "Light party 1 under Deep Blue, 2 under Red Hot for the debuffs; then each to the boss of their own debuff, healers crossing at once, then melee, then ranged, tanks on the Vertical. Snap: fan out on the wall side; Re-Entry: stack on the wall side; Vertical: tank on the wall side, everyone else well behind. Step behind Red Hot after each of his hits";

    private const float FanRadius = 4.5f;
    private const float StackDistance = 4f;
    private const float TankDistance = 1f;
    private const float BehindDistance = 8f;
    private const float ExitDistance = 6f;
    private const float SideStep = 6.8f;

    public void Run(Rolls<M10sInsaneAir2Rolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var fireIsSecond = rolls.Closest;
        Slot SlotOf(PartyRole role) => S.Party[role].Slot;
        bool AtRed(PartyRole role, int round)
        {
            var home = S.Party[role].Second == fireIsSecond;
            var crossed = SlotOf(role) == Slot.Healer || S.CleanseRound(rolls, SlotOf(role)) <= round;
            return home != crossed;
        }

        Move(ai, rolls, 0.5f, role => (S.Party[role].Second ? S.RedMiddle : S.BlueMiddle) + new Vector2((int)SlotOf(role) % 2 - 0.5f, (int)SlotOf(role) / 2 - 0.5f) * 0.8f, raw: true);
        for (var k = 0; k < S.Resolves.Length; k++)
        {
            var round = k;
            var board = S.BoardAt(rolls, round);
            var at = k == 0 ? S.DebuffsAt + 0.4f : S.Resolves[k - 1] + 1.6f;
            Move(ai, rolls, at, role =>
            {
                var red = AtRed(role, round);
                return Spot(red ? S.RedPath[round] : S.BluePath[round], red ? S.RedOutward[round] : S.BlueOutward[round], board, SlotOf(role));
            });
            Move(ai, rolls, S.Resolves[k] + 0.05f, role => !AtRed(role, round) ? null : board != Board.Buster ? S.RedPath[round] - Dir(S.RedOutward[round]) * ExitDistance
                : SlotOf(role) == Slot.Tank ? Spot(S.RedPath[round], S.RedOutward[round], board, Slot.Tank) + Side(S.RedOutward[round]) * SideStep : null);
        }
    }

    private static Vector2 Dir(float degrees)
    {
        var a = degrees * MathF.PI / 180f;
        return new Vector2(MathF.Cos(a), MathF.Sin(a));
    }

    private static Vector2 Side(float degrees) => new(-Dir(degrees).Y, Dir(degrees).X);

    private static Vector2 Spot(Vector2 boss, float outward, Board board, Slot slot)
    {
        var s = (int)slot;
        var d = Dir(outward);
        var side = new Vector2(-d.Y, d.X);
        return board switch
        {
            Board.Spread => boss + Dir(outward - 45f + 30f * s) * FanRadius,
            Board.Stack => boss + d * StackDistance + side * ((s - 1.5f) * 0.4f),
            _ => slot == Slot.Tank ? boss + d * TankDistance : boss - d * BehindDistance + side * ((s - 2f) * 1.0f),
        };
    }

    private static void Move(AiManager ai, Rolls<M10sInsaneAir2Rolls> rolls, float at, Func<PartyRole, Vector2?> spot, bool raw = false) =>
        ai.Move(at, () => AiMove.Create(Enum.GetValues<PartyRole>().Select(role => spot(role) is { } p ? (Vector2?)(raw ? p : S.Place(rolls, p)) : null).ToArray()).NaturalOrder(), jitter: 0.1f, sprint: true);
}
