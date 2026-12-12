using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.Sabertail.M4sSabertailRolls;

namespace AnoMech.Scenarios.M4s.Sabertail;

// UNVERIFIED: other Sabertail layouts; logs only showed the west column's wall-facing exaflare
// on either middle row.
public sealed class M4sSabertailRolls : RollsDefinition<M4sSabertailRolls>
{
    public static readonly Roll<bool> WestDudSouth = Roll.Bool().Ui("West column's short exaflare on the south middle row");

    public static readonly Roll<bool> SidesCleaved = Roll.Bool().Ui("Wicked Special cleaves the sides");
}

public static class M4sSabertailRollsExtensions
{
    extension(Rolls<M4sSabertailRolls> rolls)
    {
        public bool WestDudSouth => rolls.Get(WestDudSouth);
        public bool SidesCleaved => rolls.Get(SidesCleaved);
    }
}
