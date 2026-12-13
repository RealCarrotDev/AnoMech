using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.EclipticStampede.M11sEclipticStampedeRolls;

namespace AnoMech.Scenarios.M11s.EclipticStampede;

public sealed class M11sEclipticStampedeRolls : RollsDefinition<M11sEclipticStampedeRolls>
{
    public static readonly Roll<bool> MeteorsNorthEast = Roll.OneOf(true, false).Ui("Mammoth Meteors north-east and south-west");
    public static readonly Roll<int> PreyPick = Roll.OneOf(0, 1, 2, 3, 4, 5).Ui("Which two of the four furthest get prey");

    // UNVERIFIED: the logged pull had both Weighty Impact towers east; any two corners are allowed here.
    public static readonly Roll<int> WeightyCorners = Roll.OneOf(0, 1, 2, 3, 4, 5).Ui("Weighty Impact tower corners");
    public static readonly Roll<bool> FirstWeightyTetherFirst = Roll.OneOf(true, false).Ui("First Weighty tower: first soaker tethered");
    public static readonly Roll<bool> SecondWeightyTetherFirst = Roll.OneOf(true, false).Ui("Second Weighty tower: first soaker tethered");

    // UNVERIFIED: which portal tethers which tower.
    public static readonly Roll<int> PortalTurn = Roll.OneOf(0, 1, 2, 3).Ui("Portal turn");
    public static readonly Roll<bool> FourWay = Roll.OneOf(true, false).Ui("Four-way Fireball (else two-way)");
}

public static class M11sEclipticStampedeRollsExtensions
{
    extension(Rolls<M11sEclipticStampedeRolls> rolls)
    {
        public bool MeteorsNorthEast => rolls.Get(MeteorsNorthEast);
        public int PreyPick => rolls.Get(PreyPick);
        public int WeightyCorners => rolls.Get(WeightyCorners);
        public bool WeightyTetherFirst(int index) => index == 0 ? rolls.Get(FirstWeightyTetherFirst) : rolls.Get(SecondWeightyTetherFirst);
        public int PortalTurn => rolls.Get(PortalTurn);
        public bool FourWay => rolls.Get(FourWay);
    }
}
