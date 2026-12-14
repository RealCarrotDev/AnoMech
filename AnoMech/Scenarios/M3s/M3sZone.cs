using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M3s;

public sealed class M3sZone : IZone
{
    public static readonly M3sZone Instance = new();
    public static readonly Phase BruteBomber = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new SquareArena(M3sConstants.ArenaHalfWidth)));

    public string Name => "AAC Light-heavyweight M3 (Savage)";
    public uint TerritoryId => 1230;
    public Vector3 Origin => new(100f, 0f, 100f);

    public IReadOnlyList<WaymarkLayout> WaymarkPresets { get; } =
        [new WaymarkLayout("Clock spots", M3sConstants.Waymarks)];

    // Barrier ids from the territory's planmap.lgb (EObj 2007457 and its bound wall). UNVERIFIED: helper pool, map effects and Rsv/Rsf were written without a replay.
    public DutyInitData DutyInitData { get; } = new(
        new EntranceBarrier(2007457, 0xA02DEA, 0xA02DE9, new Vector3(100f, 0f, 111f), 0f),
        new Vector3(100f, 0f, 111f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
