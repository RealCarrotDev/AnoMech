using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.Meteorain.M11sMeteorainRolls;

namespace AnoMech.Scenarios.M11s.Meteorain;

public sealed class M11sMeteorainRolls : RollsDefinition<M11sMeteorainRolls>
{
    public static readonly Roll<int> FireballPick1 = Roll.OneOf(0, 1, 2, 3, 4, 5).Ui("Fireball 1 target pick");
    public static readonly Roll<int> FireballPick2 = Roll.OneOf(0, 1, 2, 3, 4, 5).Ui("Fireball 2 target pick");
    public static readonly Roll<int> FireballPick3 = Roll.OneOf(0, 1, 2, 3, 4, 5).Ui("Fireball 3 target pick");
    public static readonly Roll<int> FireballPick4 = Roll.OneOf(0, 1, 2, 3, 4, 5).Ui("Fireball 4 target pick");
}

public static class M11sMeteorainRollsExtensions
{
    extension(Rolls<M11sMeteorainRolls> rolls)
    {
        public int FireballPick(int round) => round switch
        {
            0 => rolls.Get(FireballPick1),
            1 => rolls.Get(FireballPick2),
            2 => rolls.Get(FireballPick3),
            _ => rolls.Get(FireballPick4),
        };
    }
}
