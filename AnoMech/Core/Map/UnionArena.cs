using System.Linq;
using System.Numerics;

namespace AnoMech.Core.Map;

// A floor made of several pieces; outside only when outside every one.
public sealed record UnionArena(params IArenaShape[] Parts) : IArenaShape
{
    public bool IsOutside(Vector3 local) => Parts.All(p => p.IsOutside(local));
}
