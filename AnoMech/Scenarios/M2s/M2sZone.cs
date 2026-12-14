using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M2s;

public sealed class M2sZone : IZone
{
    public static readonly M2sZone Instance = new();
    public static readonly Phase HoneyBLovely = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new CircleArena(M2sConstants.ArenaRadius)));

    public string Name => "AAC Light-heavyweight M2 (Savage)";
    public uint TerritoryId => 1228;
    public Vector3 Origin => new(100f, 0f, 100f);

    public IReadOnlyList<WaymarkLayout> WaymarkPresets { get; } =
        [new WaymarkLayout("Cardinals", M2sConstants.Waymarks)];

    // Barrier ids from the territory's planmap.lgb (EObj 2007457 and its bound wall). UNVERIFIED: helper pool, map effects and Rsv/Rsf were written without a replay.
    public DutyInitData DutyInitData { get; } = new(
        new EntranceBarrier(2007457, 0x9F197B, 0x9F1977, new Vector3(100f, 0f, 114f), 0f),
        new Vector3(100f, 0f, 114f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
