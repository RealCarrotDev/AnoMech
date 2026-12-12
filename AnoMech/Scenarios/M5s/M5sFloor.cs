using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace AnoMech.Scenarios.M5s;

// The 8x8 dance floor: five-yalm tiles, column 0 west and row 0 north. A tile is "even" when its
// column plus row is even, so the two checkerboards are the even and the odd tiles.
public static class M5sFloor
{
    public const float Tile = 5f;

    public static (int Col, int Row) TileAt(Vector3 p) =>
        (Math.Clamp((int)MathF.Floor((p.X + M5sConstants.ArenaHalfWidth) / Tile), 0, 7),
         Math.Clamp((int)MathF.Floor((p.Z + M5sConstants.ArenaHalfWidth) / Tile), 0, 7));

    public static bool IsEven(Vector3 p)
    {
        var (col, row) = TileAt(p);
        return (col + row) % 2 == 0;
    }

    public static Vector3 Centre(int col, int row) =>
        new(-M5sConstants.ArenaHalfWidth + (col + 0.5f) * Tile, 0f, -M5sConstants.ArenaHalfWidth + (row + 0.5f) * Tile);

    public static IEnumerable<(int Col, int Row)> All() =>
        Enumerable.Range(0, 8).SelectMany(col => Enumerable.Range(0, 8).Select(row => (col, row)));
}
