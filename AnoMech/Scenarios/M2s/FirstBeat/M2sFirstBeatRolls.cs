using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Scenarios.M2s.StageCombo;
using static AnoMech.Scenarios.M2s.FirstBeat.M2sFirstBeatRolls;

namespace AnoMech.Scenarios.M2s.FirstBeat;

// Four players start the beat on one heart, two on two and two on none. The towers come in one
// layout or its mirror image; Heartsick picks one of those still on two hearts or fewer.
public sealed class M2sFirstBeatRolls : RollsDefinition<M2sFirstBeatRolls>
{
    public static readonly Roll<StageCombo.StageCombo> FirstCombo = Roll.AnyOf<StageCombo.StageCombo>().Ui("First combo");

    public static readonly Roll<StageCombo.StageCombo> SecondCombo = Roll.AnyOf<StageCombo.StageCombo>().Ui("Second combo");

    public static readonly Roll<IReadOnlyList<int>> StartingHearts = Roll.Shuffle(1, 1, 1, 1, 2, 2, 0, 0);

    // UNVERIFIED: that the towers ever come mirrored; one layout has been seen.
    public static readonly Roll<bool> TowersMirrored = Roll.Bool().Ui("Towers mirrored");

    public static readonly Roll<int> HeartsickPick = Roll.OneOf(0, 1, 2, 3, 4, 5, 6, 7);
}

public static class M2sFirstBeatRollsExtensions
{
    extension(Rolls<M2sFirstBeatRolls> rolls)
    {
        public StageCombo.StageCombo FirstCombo => rolls.Get(FirstCombo);
        public StageCombo.StageCombo SecondCombo => rolls.Get(SecondCombo);
        public IReadOnlyList<int> StartingHearts => rolls.Get(StartingHearts);
        public bool TowersMirrored => rolls.Get(TowersMirrored);
        public int HeartsickPick => rolls.Get(HeartsickPick);
    }
}
