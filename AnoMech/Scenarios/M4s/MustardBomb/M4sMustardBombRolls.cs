using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.MustardBomb.M4sMustardBombRolls;

namespace AnoMech.Scenarios.M4s.MustardBomb;

public sealed class M4sMustardBombRolls : RollsDefinition<M4sMustardBombRolls>
{
    public static readonly Assignment<Picked> Tethered = Roll.PickRoles(2).Ui("Mustard Bomb tether");
}

public static class M4sMustardBombRollsExtensions
{
    extension(Rolls<M4sMustardBombRolls> rolls)
    {
        public Assigned<Picked> Tethered => rolls.Get(Tethered);
    }
}
