using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game.Party;
using static AnoMech.Scenarios.M6s.M6sConstants;

namespace AnoMech.Scenarios.M6s.Wingmark;

// Double Style's summons, written for a northwest safe corner and turned to the rolled one.
// x east, z south. Each pair leaves exactly one corner open: a succubus (r30) at an edge with a
// paint bomb (r15) on the far corner, or a morbol (50-degree cone across the arena) at an edge with
// a winged bomb that flies 16 into the far corner. Northwest-safe pairs 2 and 3 mirror 0 and 1.
// UNVERIFIED: where the summons stand; retail has eight Double Style variants.
public static class M6sWingmarkLayout
{
    public enum Kind { Succubus, Morbol, PaintBomb, HeavenBomb }

    public sealed record Summon(Kind Kind, Vector3 At, Vector3 Facing);

    public const float HeavenBombFlight = 16f;
    public const float LaunchDistance = 34f;

    private static readonly float NorthwestBearing = 1.75f * MathF.PI;

    private static readonly Summon[][] NorthwestSafe =
    [
        [new(Kind.Succubus, new(19f, 0f, 0f), new(-1f, 0f, 0f)), new(Kind.PaintBomb, new(-12f, 0f, 12f), new(0f, 0f, -1f))],
        [new(Kind.Morbol, new(-18f, 0f, 0f), new(1f, 0f, 0f)), new(Kind.HeavenBomb, new(4f, 0f, 12f), new(-1f, 0f, 0f))],
        [new(Kind.Succubus, new(0f, 0f, 19f), new(0f, 0f, -1f)), new(Kind.PaintBomb, new(12f, 0f, -12f), new(-1f, 0f, 0f))],
        [new(Kind.Morbol, new(0f, 0f, -18f), new(0f, 0f, 1f)), new(Kind.HeavenBomb, new(12f, 0f, 4f), new(0f, 0f, -1f))],
    ];

    private static readonly Dictionary<PartyRole, Vector3> PartyStackSpots = new()
    {
        [PartyRole.MainTank] = new(-18.5f, 0f, -8f), [PartyRole.RegenHealer] = new(-18.5f, 0f, -8f),
        [PartyRole.MeleeDpsA] = new(-18.5f, 0f, -8f), [PartyRole.PhysRangedDps] = new(-18.5f, 0f, -8f),
        [PartyRole.OffTank] = new(-8f, 0f, -18.5f), [PartyRole.ShieldHealer] = new(-8f, 0f, -18.5f),
        [PartyRole.MeleeDpsB] = new(-8f, 0f, -18.5f), [PartyRole.CasterDps] = new(-8f, 0f, -18.5f),
    };

    private static readonly Dictionary<PartyRole, Vector3> PairSpots = new()
    {
        [PartyRole.MainTank] = new(-12f, 0f, -12f), [PartyRole.MeleeDpsA] = new(-12f, 0f, -12f),
        [PartyRole.OffTank] = new(-18.5f, 0f, -18.5f), [PartyRole.MeleeDpsB] = new(-18.5f, 0f, -18.5f),
        [PartyRole.RegenHealer] = new(-18.5f, 0f, -7f), [PartyRole.PhysRangedDps] = new(-18.5f, 0f, -7f),
        [PartyRole.ShieldHealer] = new(-7f, 0f, -18.5f), [PartyRole.CasterDps] = new(-7f, 0f, -18.5f),
    };

    // Clockwise turn from the northwest layout to the safe corner's.
    public static float Turn(float safeCornerBearing) => safeCornerBearing - NorthwestBearing;

    public static Vector3 Rotate(Vector3 v, float turn) =>
        new(v.X * MathF.Cos(turn) - v.Z * MathF.Sin(turn), 0f, v.X * MathF.Sin(turn) + v.Z * MathF.Cos(turn));

    public static IEnumerable<Summon> Summons(int pair, float safeCornerBearing)
    {
        var turn = Turn(safeCornerBearing);
        foreach (var s in NorthwestSafe[pair])
            yield return s with { At = Rotate(s.At, turn), Facing = Rotate(s.Facing, turn) };
    }

    public static Vector3 Landing(PartyRole role, bool pairs, float safeCornerBearing) =>
        Rotate((pairs ? PairSpots : PartyStackSpots)[role], Turn(safeCornerBearing));

    // Where to stand, and the rotation to face, for Wingmark to throw the player onto the landing.
    public static (Vector3 From, float Rotation) Launch(Vector3 landing, float safeCornerBearing)
    {
        var dir = Rotate(Vector3.Normalize(new Vector3(-1f, 0f, -1f)), Turn(safeCornerBearing));
        return (landing - dir * LaunchDistance, MathF.Atan2(dir.X, dir.Z));
    }

    public static uint BaseId(Kind kind) => kind switch
    {
        Kind.Succubus => BNpcBaseId.CandiedSuccubus,
        Kind.Morbol => BNpcBaseId.MouthwateringMorbol,
        Kind.PaintBomb => BNpcBaseId.PaintBomb,
        _ => BNpcBaseId.HeavenBomb,
    };

    public static uint NameId(Kind kind) => kind switch
    {
        Kind.Succubus => BNpcNameId.CandiedSuccubus,
        Kind.Morbol => BNpcNameId.MouthwateringMorbol,
        Kind.PaintBomb => BNpcNameId.PaintBomb,
        _ => BNpcNameId.HeavenBomb,
    };
}
