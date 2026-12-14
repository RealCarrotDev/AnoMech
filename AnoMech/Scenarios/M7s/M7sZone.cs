using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M7s;

public sealed class M7sZone : IZone
{
    public static readonly M7sZone Instance = new();
    public static readonly Phase BruteAbombinator = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new SquareArena(M7sConstants.ArenaHalfWidth)));

    public string Name => "AAC Cruiserweight M3 (Savage)";
    public uint TerritoryId => 1261;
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
        new EntranceBarrier(2007457, 0xACB7FB, 0xACB7F5, new Vector3(100f, 0f, 114f), 0f),
        new Vector3(100f, 0f, 114f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
