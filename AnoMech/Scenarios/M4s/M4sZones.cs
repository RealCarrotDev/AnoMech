using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M4s;

// Phase 2 is fought on a platform south of the first arena, so it gets its own origin.
public abstract class M4sZoneBase : IZone
{
    public abstract string Name { get; }
    public uint TerritoryId => 1232;
    public abstract Vector3 Origin { get; }

    public IReadOnlyList<WaymarkLayout> WaymarkPresets { get; } =
    [
        new WaymarkLayout("Clock spots",
        [
            new(WaymarkSlot.A, new Vector3(0f, 0f, -12f)), new(WaymarkSlot.B, new Vector3(12f, 0f, 0f)),
            new(WaymarkSlot.C, new Vector3(0f, 0f, 12f)), new(WaymarkSlot.D, new Vector3(-12f, 0f, 0f)),
            new(WaymarkSlot.One, new Vector3(-8.5f, 0f, -8.5f)), new(WaymarkSlot.Two, new Vector3(8.5f, 0f, -8.5f)),
            new(WaymarkSlot.Three, new Vector3(8.5f, 0f, 8.5f)), new(WaymarkSlot.Four, new Vector3(-8.5f, 0f, 8.5f)),
        ]),
    ];

    // UNVERIFIED: written without a replay; re-run tools/replay_export_duty_init.py on one to replace it.
    public DutyInitData DutyInitData => new(
        new EntranceBarrier(2007457, 0, 0, Origin + new Vector3(0f, 0f, 20f), 0f),
        Origin + new Vector3(0f, 0f, 15f),
        new HelperPool(9020, 40),
        [],
        [],
        []);
}

public sealed class M4sZone : M4sZoneBase
{
    public static readonly M4sZone Instance = new();
    public static readonly Phase WickedThunder = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new SquareArena(M4sConstants.FirstArenaHalfWidth)));

    public override string Name => "AAC Light-heavyweight M4 (Savage)";
    public override Vector3 Origin => new(100f, 0f, 100f);
}

public sealed class M4sSecondZone : M4sZoneBase
{
    public static readonly M4sSecondZone Instance = new();
    public static readonly Phase WickedThunder = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new CircleArena(M4sConstants.SecondArenaRadius)));

    public override string Name => "AAC Light-heavyweight M4 (Savage), phase 2";
    public override Vector3 Origin => new(100f, 0f, 165f);
}
