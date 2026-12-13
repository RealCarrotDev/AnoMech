using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.IdyllicDream.M12sIdyllicDreamRolls;

namespace AnoMech.Scenarios.M12s.IdyllicDream;

public sealed class M12sIdyllicDreamRolls : RollsDefinition<M12sIdyllicDreamRolls>
{
    public static readonly Roll<bool> NorthSideways = Roll.OneOf(true, false).Ui("The north clone fires east-west cones and the south one north-south (else the reverse)");
    public static readonly Roll<bool> KickSouth = Roll.OneOf(true, false).Ui("The point-blank clone stands just south of the middle (else just north)");
}

public static class M12sIdyllicDreamRollsExtensions
{
    extension(Rolls<M12sIdyllicDreamRolls> rolls)
    {
        public float Sideways => rolls.Get(NorthSideways) ? -1f : 1f;
        public float Kick => rolls.Get(KickSouth) ? 1f : -1f;
    }
}
