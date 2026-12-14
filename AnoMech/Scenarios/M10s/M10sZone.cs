using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M10s;

public sealed class M10sZone : IZone
{
    public static readonly M10sZone Instance = new();
    public static readonly Phase RedHot = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new SquareArena(M10sConstants.ArenaHalfWidth)));

    public string Name => "AAC Heavyweight M2 (Savage)";
    public uint TerritoryId => 1323;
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
        new EntranceBarrier(2007457, 0xB8E762, 0xB8E763, new Vector3(100f, 0f, 115f), 0f),
        new Vector3(100f, 0f, 115f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
