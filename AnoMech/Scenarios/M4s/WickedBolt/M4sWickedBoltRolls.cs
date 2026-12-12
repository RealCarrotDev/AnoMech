using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.WickedBolt.M4sWickedBoltRolls;

namespace AnoMech.Scenarios.M4s.WickedBolt;

public sealed class M4sWickedBoltRolls : RollsDefinition<M4sWickedBoltRolls>
{
    public static readonly Assignment<Picked> Target = Roll.PickRoles(1).Ui("Wicked Bolt");
}

public static class M4sWickedBoltRollsExtensions
{
    extension(Rolls<M4sWickedBoltRolls> rolls)
    {
        public Assigned<Picked> Target => rolls.Get(Target);
    }
}
