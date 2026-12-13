using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace AnoMech.Scenarios.M6s;

// The riverscape: a curved pool round the middle and three branches out to the walls (north,
// east-southeast, west-southwest), cutting the floor into three islands (northeast, south,
// northwest), each branch crossed by a bridge near the middle. x east, z south, from the arena
// centre; angles turn from south towards east, as rotations do.
public static class M6sRiver
{
    private sealed record Branch(Vector2 Centre, float FromDeg, float ToDeg);

    private sealed record Bridge(Vector2 Centre, float RotationDeg);

    private const float BranchInner = 28f;
    private const float BranchOuter = 32.9f;
    private const float BridgeHalfLength = 3.6f;
    private const float BridgeHalfWidth = 2.475f;

    private static readonly Branch[] Branches =
    [
        new(new(31.716f, -7.558f), 195f, 264f),
        new(new(27.773f, -17.081f), -40f, 0f),
        new(new(0.903f, 32.594f), 199f, 250f),
    ];

    public static readonly Vector2 SouthwestBranchCentre = Branches[2].Centre;

    private static readonly Bridge[] Bridges =
    [
        new(new(-8.422f, 3.488f), 22.5f),
        new(new(7.05f, 5.787f), 142.5f),
        new(new(1.19f, -9.038f), 82.5f),
    ];

    private static readonly Vector2[] Pool = BuildPool();

    public static Vector2 Along(Vector2 centre, float degrees, float radius) =>
        centre + new Vector2(MathF.Sin(degrees * MathF.PI / 180f), MathF.Cos(degrees * MathF.PI / 180f)) * radius;

    public static bool InWater(Vector3 p) => InWater(new Vector2(p.X, p.Z));

    public static bool InWater(Vector2 p) => !OnBridge(p) && (InPolygon(p, Pool) || Branches.Any(b => InBranch(p, b)));

    public static bool OnBridge(Vector2 p) => Bridges.Any(b =>
    {
        var r = b.RotationDeg * MathF.PI / 180f;
        var along = new Vector2(MathF.Sin(r), MathF.Cos(r));
        var d = p - b.Centre;
        return MathF.Abs(Vector2.Dot(d, along)) <= BridgeHalfLength && MathF.Abs(Vector2.Dot(d, new Vector2(along.Y, -along.X))) <= BridgeHalfWidth;
    });

    private static bool InBranch(Vector2 p, Branch b)
    {
        var d = p - b.Centre;
        var dist = d.Length();
        if (dist < BranchInner || dist > BranchOuter) return false;
        var deg = MathF.Atan2(d.X, d.Y) * 180f / MathF.PI;
        for (var turn = -360f; turn <= 360f; turn += 360f)
            if (deg + turn >= b.FromDeg && deg + turn <= b.ToDeg) return true;
        return false;
    }

    private static Vector2[] BuildPool()
    {
        var points = new List<Vector2>();
        Arc(points, new(-1.712f, 13.004f), 135f, 210f);
        Arc(points, new(-10.408f, -7.984f), 20f, 86f);
        Arc(points, new(12.119f, -5.022f), 258f, 330f);
        return points.ToArray();
    }

    private static void Arc(List<Vector2> points, Vector2 centre, float fromDeg, float toDeg)
    {
        const int steps = 16;
        for (var i = 0; i <= steps; i++)
            points.Add(Along(centre, fromDeg + (toDeg - fromDeg) * i / steps, 8.9f));
    }

    private static bool InPolygon(Vector2 p, Vector2[] poly)
    {
        var inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if ((poly[i].Y > p.Y) != (poly[j].Y > p.Y) &&
                p.X < (poly[j].X - poly[i].X) * (p.Y - poly[i].Y) / (poly[j].Y - poly[i].Y) + poly[i].X)
                inside = !inside;
        return inside;
    }
}
