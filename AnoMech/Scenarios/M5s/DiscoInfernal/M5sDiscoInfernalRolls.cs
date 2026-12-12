using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.DiscoInfernal.M5sDiscoInfernalRolls;

namespace AnoMech.Scenarios.M5s.DiscoInfernal;

public sealed class M5sDiscoInfernalRolls : RollsDefinition<M5sDiscoInfernalRolls>
{
    public static readonly Roll<bool> FirstEven = Roll.Bool().Ui("First flash lights the north-west corner's colour");

    public static readonly Roll<RoleGroup> ShortBurn = Roll.SupportsOrDps().Ui("Short Burn Baby Burn");

    public static readonly Roll<bool> InsideOut = Roll.Bool().Ui("Inside Out (else Outside In)");
}

public static class M5sDiscoInfernalRollsExtensions
{
    extension(Rolls<M5sDiscoInfernalRolls> rolls)
    {
        public bool FirstEven => rolls.Get(FirstEven);
        public RoleGroup ShortBurn => rolls.Get(ShortBurn);
        public bool InsideOut => rolls.Get(InsideOut);
        public bool LitEven(int flash) => rolls.FirstEven ^ (flash % 2 == 1);
    }
}
