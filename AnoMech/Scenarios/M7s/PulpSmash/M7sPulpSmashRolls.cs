using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M7s.PulpSmash.M7sPulpSmashRolls;

namespace AnoMech.Scenarios.M7s.PulpSmash;

public sealed class M7sPulpSmashRolls : RollsDefinition<M7sPulpSmashRolls>
{
    public static readonly Roll<Direction> FirstExplosion = Roll.AnyCardinal().Ui("First Explosion at this wall");

    public static readonly Roll<bool> Clockwise = Roll.Bool().Ui("Explosions go clockwise (else counterclockwise)");

    public static readonly Roll<PartyRole> PulpTarget = Roll.OneOf(PartyRole.RegenHealer, PartyRole.ShieldHealer).Ui("Pulp Smash on");
}

public static class M7sPulpSmashRollsExtensions
{
    extension(Rolls<M7sPulpSmashRolls> rolls)
    {
        public float FirstExplosion => rolls.Get(FirstExplosion).RadiansFromNorth;
        public float Turn => rolls.Get(Clockwise) ? 1f : -1f;
        public PartyRole PulpTarget => rolls.Get(PulpTarget);
    }
}
