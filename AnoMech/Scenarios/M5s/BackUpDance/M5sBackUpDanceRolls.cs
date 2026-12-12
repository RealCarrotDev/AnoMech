using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.BackUpDance.M5sBackUpDanceRolls;

namespace AnoMech.Scenarios.M5s.BackUpDance;

public sealed class M5sBackUpDanceRolls : RollsDefinition<M5sBackUpDanceRolls>
{
    public static readonly Roll<bool> FrogsIntercardinalFirst = Roll.Bool().Ui("Frogs start on the intercardinals (else cardinals)");

    public static readonly Roll<RoleGroup> ShortBurn = Roll.SupportsOrDps().Ui("Short Burn Baby Burn");
}

public static class M5sBackUpDanceRollsExtensions
{
    extension(Rolls<M5sBackUpDanceRolls> rolls)
    {
        public RoleGroup ShortBurn => rolls.Get(ShortBurn);

        public bool FrogsIntercardinal(int set) => rolls.Get(FrogsIntercardinalFirst) == (set == 0);
    }
}
