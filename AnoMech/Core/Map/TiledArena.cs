using System;
using System.Numerics;

namespace AnoMech.Core.Map;

// A square floor split into equal square tiles, centred on scenario-local zero. Tile 0 is the
// north-west corner; indices run east along a row, then south row by row.
public sealed record TileGrid(int Columns, int Rows, float TileSize)
{
    public int Count => Columns * Rows;
    public float HalfWidth => Columns * TileSize / 2f;
    public float HalfDepth => Rows * TileSize / 2f;

    public int Row(int tile) => tile / Columns;
    public int Column(int tile) => tile % Columns;
    public int TileOf(int row, int column) => row * Columns + column;

    public Vector3 Center(int tile)
        => new(-HalfWidth + (Column(tile) + 0.5f) * TileSize, 0f, -HalfDepth + (Row(tile) + 0.5f) * TileSize);

    public int? TileAt(Vector3 local)
    {
        var column = (int)MathF.Floor((local.X + HalfWidth) / TileSize);
        var row = (int)MathF.Floor((local.Z + HalfDepth) / TileSize);
        if (column < 0 || column >= Columns || row < 0 || row >= Rows) return null;
        return TileOf(row, column);
    }

    public int MirrorEastWest(int tile) => TileOf(Row(tile), Columns - 1 - Column(tile));
}

public enum TileState
{
    Intact,
    Cracked,
    Broken,
}

// A tile floor whose tiles crack and break: standing on a broken tile counts as outside.
public sealed class TiledArena(TileGrid grid) : IArenaShape
{
    private readonly TileState[] states = new TileState[grid.Count];

    public TileGrid Grid => grid;

    public TileState this[int tile] => states[tile];

    public void Set(int tile, TileState state) => states[tile] = state;

    public bool IsOutside(Vector3 local)
        => grid.TileAt(local) is not { } tile || states[tile] == TileState.Broken;
}
