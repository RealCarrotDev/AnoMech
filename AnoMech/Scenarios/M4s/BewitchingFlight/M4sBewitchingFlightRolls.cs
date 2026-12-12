using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.BewitchingFlight.M4sBewitchingFlightRolls;

namespace AnoMech.Scenarios.M4s.BewitchingFlight;

// UNVERIFIED: the left-handed pattern mirrors the right one east to west; the Electray rows are taken
// from one pull of the right-handed pattern and kept for both.
public sealed class M4sBewitchingFlightRolls : RollsDefinition<M4sBewitchingFlightRolls>
{
    public static readonly Roll<bool> RightHanded = Roll.Bool().Ui("Bewitching Flight lines shifted west (right-handed cast)");

    public static readonly Roll<bool> InnerFirst = Roll.Bool().Ui("Inner three lines burst first");

    public static readonly Roll<RoleGroup> Forked = Roll.SupportsOrDps().Ui("Electrifying Witch Hunt hits");

    public static readonly Roll<bool> Near = Roll.Bool().Ui("Witch Hunt takes the nearest four");
}

public static class M4sBewitchingFlightRollsExtensions
{
    extension(Rolls<M4sBewitchingFlightRolls> rolls)
    {
        public bool RightHanded => rolls.Get(RightHanded);
        public bool InnerFirst => rolls.Get(InnerFirst);
        public RoleGroup Forked => rolls.Get(Forked);
        public bool Near => rolls.Get(Near);
        public float Mirror => rolls.RightHanded ? 1f : -1f;
    }
}
