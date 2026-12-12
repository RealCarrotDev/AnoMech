using System;
using System.Numerics;
using AnoMech.Core.Game;

namespace AnoMech.Scenarios.M3s;

// Lariat Combo: a charge across the arena from one edge to the other. It hits the charger's path
// five yalms either side and the whole of its fist's side: a 34-yalm-wide box whose centre runs
// twelve yalms off the path. The charge back comes from the far edge with the same fist up, so it
// covers the other side.
public static class M3sLariatCombo
{
    public const float Offset = 12f;
    public const float HalfWidth = 17f;
    public const float FirstLength = 70f;
    public const float SecondLength = 50f;

    public static Vector3 Edge(int cardinal, float distance)
    {
        var b = cardinal * MathF.PI / 2f;
        return new Vector3(MathF.Sin(b), 0f, -MathF.Cos(b)) * distance;
    }

    public static Placement First(Vector3 from, bool rightFist)
    {
        var facing = Vector3.Normalize(-from);
        var left = new Vector3(facing.Z, 0f, -facing.X);
        var side = rightFist ? -left : left;
        return new Placement(from + side * Offset, MathF.Atan2(facing.X, facing.Z));
    }

    public static Placement Second(Vector3 from, bool rightFist) => First(-from, rightFist);

    public static bool Hits(Placement box, float length, Vector3 p)
    {
        var forward = new Vector3(MathF.Sin(box.Rotation), 0f, MathF.Cos(box.Rotation));
        var v = p - box.Position;
        var along = Vector3.Dot(v, forward);
        var across = MathF.Abs(v.X * forward.Z - v.Z * forward.X);
        return along >= 0f && along <= length && across <= HalfWidth;
    }
}
