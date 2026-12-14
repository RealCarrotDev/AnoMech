using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M5s;

public sealed class M5sZone : IZone
{
    public static readonly M5sZone Instance = new();
    public static readonly Phase DancingGreen = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new SquareArena(M5sConstants.ArenaHalfWidth)));

    public string Name => "AAC Cruiserweight M1 (Savage)";
    public uint TerritoryId => 1257;
    public Vector3 Origin => new(100f, 0f, 100f);

    public IReadOnlyList<WaymarkLayout> WaymarkPresets { get; } =
    [
        new WaymarkLayout("Clock spots",
        [
            new(WaymarkSlot.A, new Vector3(0f, 0f, -10f)), new(WaymarkSlot.B, new Vector3(10f, 0f, 0f)),
            new(WaymarkSlot.C, new Vector3(0f, 0f, 10f)), new(WaymarkSlot.D, new Vector3(-10f, 0f, 0f)),
            new(WaymarkSlot.One, new Vector3(-7f, 0f, -7f)), new(WaymarkSlot.Two, new Vector3(7f, 0f, -7f)),
            new(WaymarkSlot.Three, new Vector3(7f, 0f, 7f)), new(WaymarkSlot.Four, new Vector3(-7f, 0f, 7f)),
        ]),
    ];

    // Barrier ids from the territory's planmap.lgb (EObj 2007457 and its bound wall). UNVERIFIED: helper pool, map effects and Rsv/Rsf were written without a replay.
    public DutyInitData DutyInitData { get; } = new(
        new EntranceBarrier(2007457, 0xAF0069, 0xAF006A, new Vector3(100f, 0f, 115f), 0f),
        new Vector3(100f, 0f, 115f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
