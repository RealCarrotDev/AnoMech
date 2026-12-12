using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M2s.Venom;

public sealed class M2sVenomAi : IScenarioAi<Rolls<M2sVenomRolls>>
{
    public string Name => "Supports cardinals, DPS intercardinals; partners stack on the intercardinals";

    private const float SupportSpreadRadius = 8f;
    private const float DpsSpreadRadius = 14f;
    private const float PairRadius = 12f;
    private const float HugRadius = 2f;
    private const float FlankX = 11f;
    internal const float MoveInBefore = 4.5f;
    internal const float MoveOutAfter = 0.2f;

    private static readonly Dictionary<PartyRole, float> SpreadBearing = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 90f, [PartyRole.ShieldHealer] = 180f, [PartyRole.RegenHealer] = 270f,
        [PartyRole.MeleeDpsA] = 315f, [PartyRole.MeleeDpsB] = 45f, [PartyRole.CasterDps] = 135f, [PartyRole.PhysRangedDps] = 225f,
    };

    private static readonly Dictionary<PartyRole, float> PairBearing = new()
    {
        [PartyRole.MainTank] = 315f, [PartyRole.MeleeDpsA] = 315f,
        [PartyRole.OffTank] = 45f, [PartyRole.MeleeDpsB] = 45f,
        [PartyRole.ShieldHealer] = 135f, [PartyRole.CasterDps] = 135f,
        [PartyRole.RegenHealer] = 225f, [PartyRole.PhysRangedDps] = 225f,
    };

    public void Run(Rolls<M2sVenomRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(1f, () => ByRole(role => OnBearing(SpreadBearing[role], 5f)));
        DodgeThenRelease(ai, M2sVenomScenario.FirstPatternAt, rolls.FirstPattern, rolls.FirstVenom);
        DodgeThenRelease(ai, M2sVenomScenario.SecondPatternAt, rolls.SecondPattern, rolls.SecondVenom);
        ai.Move(M2sVenomScenario.SecondVenomAt + 1.5f, () => ByRole(role => BusterSpot(rolls.KillerSting, role)), jitter: 0.2f);
    }

    private static void DodgeThenRelease(AiManager ai, float patternAt, SpearPattern pattern, StoredVenom venom)
    {
        var resolves = patternAt + M2sVenomScenario.PatternResolvesAfter;
        ai.Move(resolves - MoveInBefore, () => ByRole(role => SafeFrom(pattern == SpearPattern.Twist, role)), jitter: 0.2f);
        ai.Move(resolves + MoveOutAfter, () => ByRole(role => ReleaseSpot(venom.OnEveryone, role)), jitter: 0.2f, sprint: true);
    }

    internal static Vector3 SafeFrom(bool twist, PartyRole role)
    {
        var bearing = SpreadBearing[role];
        if (twist) return OnBearing(bearing, HugRadius);
        var east = bearing is > 0f and < 180f || role == PartyRole.MainTank;
        var spot = OnBearing(bearing, 4f);
        return new Vector3(east ? FlankX : -FlankX, 0f, spot.Z);
    }

    internal static Vector3 ReleaseSpot(bool spread, PartyRole role)
        => spread
            ? OnBearing(SpreadBearing[role], role.IsDps() ? DpsSpreadRadius : SupportSpreadRadius)
            : OnBearing(PairBearing[role], PairRadius);

    internal static Vector3 BusterSpot(bool killerSting, PartyRole role) =>
        (killerSting, role) switch
        {
            (_, PartyRole.MainTank) => OnBearing(0f, 5f),
            (true, PartyRole.OffTank) => OnBearing(0f, 4f),
            (false, PartyRole.OffTank) => OnBearing(180f, 5f),
            (true, _) => OnBearing(180f, 8f),
            _ => OnBearing(role is PartyRole.ShieldHealer or PartyRole.MeleeDpsB or PartyRole.CasterDps ? 90f : 270f, 6f),
        };

    private static Vector3 OnBearing(float degrees, float radius)
    {
        var r = degrees * MathF.PI / 180f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
