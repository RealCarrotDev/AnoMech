using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.CurtainCall.M12sCurtainCallRolls;

namespace AnoMech.Scenarios.M12s.CurtainCall;

// UNVERIFIED: only one Burst layout was logged; the mirror is a guess.
public sealed class M12sCurtainCallRolls : RollsDefinition<M12sCurtainCallRolls>
{
    public static readonly Roll<bool> ArmEast = Roll.OneOf(true, false).Ui("The arm reaches east, so Ravenous Reach cleaves west (else the reverse)");
    public static readonly Roll<bool> SupportsRot = Roll.OneOf(true, false).Ui("Supports get Rotting Flesh and DPS Bursting Grotesquerie (else the reverse)");
    public static readonly Roll<IReadOnlyList<int>> Partners = Roll.Shuffle(0, 1, 2, 3);
    public static readonly Roll<bool> Mirrored = Roll.OneOf(false, true).Ui("Burst puddles mirrored east-west");
}

public static class M12sCurtainCallRollsExtensions
{
    extension(Rolls<M12sCurtainCallRolls> rolls)
    {
        public float Side => rolls.Get(ArmEast) ? 1f : -1f;
        public bool SupportsRot => rolls.Get(SupportsRot);
        public IReadOnlyList<int> Partners => rolls.Get(Partners);
        public bool Mirrored => rolls.Get(Mirrored);
    }
}
