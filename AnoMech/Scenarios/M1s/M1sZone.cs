using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M1s;

public sealed class M1sZone : IZone
{
    public static readonly M1sZone Instance = new();
    public static readonly Phase BlackCat = new(Instance, "", null, 0);

    public string Name => "AAC Light-heavyweight M1 (Savage)";
    public uint TerritoryId => 1226;
    public Vector3 Origin => new(100f, 0f, 100f);

    public IReadOnlyList<WaymarkLayout> WaymarkPresets { get; } =
        [new WaymarkLayout("Tiles", M1sConstants.Waymarks)];

    public DutyInitData DutyInitData => M1sReplayData.DutyInitData;
}
