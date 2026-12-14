using System.Numerics;
using AnoMech.Core.Map;

namespace AnoMech.Scenarios.M1s;

// Barrier ids from the territory's planmap.lgb (EObj 2007457 and its bound wall). UNVERIFIED: the
// helper count and the tiles' resting MapEffect states; re-run tools/replay_export_duty_init.py on a
// replay of the duty to replace this file.
public static class M1sReplayData
{
    public static readonly DutyInitData DutyInitData = new(
        new EntranceBarrier(2007457, 0x9FE850, 0x9FE84C, new Vector3(100f, 0f, 115f), 0f),
        new Vector3(100f, 0f, 115f),
        new HelperPool(9020, 24),
        [],
        [],
        []);
}
