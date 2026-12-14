using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M9s;

public sealed class M9sZone : IZone
{
    public static readonly M9sZone Instance = new();
    public static readonly Phase VampFatale = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new SquareArena(M9sConstants.ArenaHalfWidth)));
    public static readonly Phase Coffinmaker = new(Instance, "Coffinmaker", null, 0,
        init: world => world.EnforceArenaBoundary(new RectArena(-10f, 10f, -M9sConstants.ArenaHalfWidth, M9sConstants.ArenaHalfWidth)));
    public static readonly Phase VampFataleRing = new(Instance, "Finale Fatale ring", null, 0,
        init: world => world.EnforceArenaBoundary(new CircleArena(M9sConstants.RingRadius)));

    public string Name => "AAC Heavyweight M1 (Savage)";
    public uint TerritoryId => 1321;
    public Vector3 Origin => new(100f, 0f, 100f);

    public IReadOnlyList<WaymarkLayout> WaymarkPresets { get; } =
    [
        new WaymarkLayout("Cardinals",
        [
            new(WaymarkSlot.A, new Vector3(0f, 0f, -12f)), new(WaymarkSlot.B, new Vector3(12f, 0f, 0f)),
            new(WaymarkSlot.C, new Vector3(0f, 0f, 12f)), new(WaymarkSlot.D, new Vector3(-12f, 0f, 0f)),
        ]),
    ];

    // Barrier ids from the territory's planmap.lgb (EObj 2007457 and its bound wall). UNVERIFIED: helper pool, map effects and Rsv/Rsf were written without a replay.
    public DutyInitData DutyInitData { get; } = new(
        new EntranceBarrier(2007457, 0xB8C10D, 0xB8C111, new Vector3(100f, 0f, 115f), 0f),
        new Vector3(100f, 0f, 115f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
