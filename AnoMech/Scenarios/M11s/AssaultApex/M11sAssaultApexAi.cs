using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios.M11s.AssaultEvolved;

namespace AnoMech.Scenarios.M11s.AssaultApex;

public sealed class M11sAssaultApexAi : IScenarioAi<Rolls<M11sAssaultApexRolls>>
{
    public string Name => "Hug the scythe on the clock, light parties in the sword's inner gaps, stack in the middle for the axe";

    private static readonly Dictionary<PartyRole, int> Clock = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsB] = 1, [PartyRole.RegenHealer] = 2, [PartyRole.PhysRangedDps] = 3,
        [PartyRole.OffTank] = 4, [PartyRole.MeleeDpsA] = 5, [PartyRole.ShieldHealer] = 6, [PartyRole.CasterDps] = 7,
    };

    private static bool GroupOne(PartyRole role) =>
        role is PartyRole.MainTank or PartyRole.ShieldHealer or PartyRole.MeleeDpsA or PartyRole.CasterDps;

    public void Run(Rolls<M11sAssaultApexRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var starts = M11sAssaultApexScenario.AssaultStarts;
        for (var step = 0; step < starts.Length; step++)
        {
            var s = step;
            var moveAt = s == 0 ? 3f : starts[s - 1] + M11sAssaultApexScenario.AssaultCast + 1.4f;
            ai.Move(moveAt, () => ByRole(role => Spot(rolls, s, role)), jitter: 0.2f, sprint: true);
        }
    }

    private static Vector2 Spot(Rolls<M11sAssaultApexRolls> rolls, int step, PartyRole role)
    {
        var landing = rolls.Landing(step);
        var toMiddle = Vector3.Normalize(-landing);
        Vector3 at;
        if (rolls.Order[step] == TrophyWeapon.Scythe)
        {
            var angle = MathF.Atan2(toMiddle.X, toMiddle.Z) + Clock[role] * MathF.PI / 4f;
            at = landing + new Vector3(MathF.Sin(angle), 0f, MathF.Cos(angle)) * 3f;
        }
        else if (rolls.Order[step] == TrophyWeapon.Sword)
        {
            var dash = rolls.DashDirection(step);
            var gaps = new[] { 45f, 135f, 225f, 315f }
                .Select(deg => Rotate(dash, deg * MathF.PI / 180f))
                .OrderByDescending(g => Vector3.Dot(g, toMiddle))
                .Take(2)
                .OrderBy(g => MathF.Atan2(g.X, g.Z))
                .ToArray();
            at = landing + gaps[GroupOne(role) ? 0 : 1] * 9f;
        }
        else
            at = landing + toMiddle * 13f;
        return new Vector2(at.X, at.Z);
    }

    private static Vector3 Rotate(Vector3 v, float radians) =>
        new(v.X * MathF.Cos(radians) - v.Z * MathF.Sin(radians), 0f, v.X * MathF.Sin(radians) + v.Z * MathF.Cos(radians));

    private static IAiMove ByRole(Func<PartyRole, Vector2> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)at(role)).ToArray()).NaturalOrder();
}
