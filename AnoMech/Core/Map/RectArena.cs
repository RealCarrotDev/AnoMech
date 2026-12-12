using System.Numerics;

namespace AnoMech.Core.Map;

// Axis-aligned rectangle, for floors that are not centred on scenario-local zero.
public sealed record RectArena(float MinX, float MaxX, float MinZ, float MaxZ) : IArenaShape
{
    public bool IsOutside(Vector3 local) => local.X < MinX || local.X > MaxX || local.Z < MinZ || local.Z > MaxZ;
}
