using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.DeepVarial.M10sDeepVarialRolls;

namespace AnoMech.Scenarios.M10s.DeepVarial;

public sealed class M10sDeepVarialRolls : RollsDefinition<M10sDeepVarialRolls>
{
    public static readonly Roll<Direction> Wall = Roll.OneOf(Direction.N, Direction.S).Ui("Deep Varial from this wall");

    public static readonly Roll<bool> Spread = Roll.Bool().Ui("Four orbs: spread (else one orb: stack)");

    public static readonly Roll<PartyRole> StackOn = Roll.OneOf(PartyRole.RegenHealer, PartyRole.ShieldHealer).Ui("Awesome Slab on");
}

public static class M10sDeepVarialRollsExtensions
{
    extension(Rolls<M10sDeepVarialRolls> rolls)
    {
        public float Wall => rolls.Get(Wall).RadiansFromNorth;
        public bool Spread => rolls.Get(Spread);
        public PartyRole StackOn => rolls.Get(StackOn);
    }
}
