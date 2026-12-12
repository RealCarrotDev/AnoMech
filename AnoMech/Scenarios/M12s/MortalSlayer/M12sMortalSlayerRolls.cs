using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.MortalSlayer.M12sMortalSlayerRolls;

namespace AnoMech.Scenarios.M12s.MortalSlayer;

// Four waves of two orbs, one each side; one wave is purple.
public sealed class M12sMortalSlayerRolls : RollsDefinition<M12sMortalSlayerRolls>
{
    // UNVERIFIED: only the second wave has been seen purple.
    public static readonly Roll<int> PurpleWave = Roll.OneOf(0, 1, 2, 3).Ui("Purple wave (from 0)");
}

public static class M12sMortalSlayerRollsExtensions
{
    extension(Rolls<M12sMortalSlayerRolls> rolls)
    {
        public bool IsPurple(int wave) => rolls.Get(PurpleWave) == wave;
        public int GreenWavesBefore(int wave) => wave - (rolls.Get(PurpleWave) < wave ? 1 : 0);
    }
}
