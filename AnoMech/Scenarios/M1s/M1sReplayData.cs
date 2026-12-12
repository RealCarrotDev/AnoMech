using System.Numerics;
using AnoMech.Core.Map;

namespace AnoMech.Scenarios.M1s;

// UNVERIFIED: written without a replay. The barrier's layout ids, the helper count and the tiles'
// resting MapEffect states are unknown; re-run tools/replay_export_duty_init.py on a replay of the
// duty to replace this file.
public static class M1sReplayData
{
    public static readonly DutyInitData DutyInitData = new(
        new EntranceBarrier(2007457, 0, 0, new Vector3(100f, 0f, 115f), 0f),
        new Vector3(100f, 0f, 115f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
