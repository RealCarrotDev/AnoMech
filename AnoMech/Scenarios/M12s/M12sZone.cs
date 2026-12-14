using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;

namespace AnoMech.Scenarios.M12s;

public sealed class M12sZone : IZone
{
    public static readonly M12sZone Instance = new();
    public static readonly Phase LindwurmAct1 = new(Instance, "Grotesquerie: Act 1", null, 0,
        init: world => world.EnforceArenaBoundary(new RectArena(-20f, 20f, -15f, 15f)));
    public static readonly Phase LindwurmII = new(Instance, "Lindwurm II", null, 0,
        init: world => world.EnforceArenaBoundary(new CircleArena(20f)));
    public static readonly Phase Lindwurm = new(Instance, "", null, 0,
        init: world => world.EnforceArenaBoundary(new SquareArena(M12sConstants.ArenaHalfWidth)));

    public string Name => "AAC Heavyweight M4 (Savage)";
    public uint TerritoryId => 1327;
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
        new EntranceBarrier(2007457, 0xB8A784, 0xB8A785, new Vector3(100f, 0f, 105f), 0f),
        new Vector3(100f, 0f, 105f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
