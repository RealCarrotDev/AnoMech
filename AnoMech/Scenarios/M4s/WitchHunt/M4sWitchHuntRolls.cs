using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.M4sConstants;
using static AnoMech.Scenarios.M4s.WitchHunt.M4sWitchHuntRolls;

namespace AnoMech.Scenarios.M4s.WitchHunt;

public sealed record Hunt(string Label, uint BossCast, bool OutFirst) : IRollValue
{
    public static readonly Hunt Widening = new("Widening (out, in, out, in)", ActionId.WideningWitchHunt, true);
    public static readonly Hunt Narrowing = new("Narrowing (in, out, in, out)", ActionId.NarrowingWitchHunt, false);
}

// The diamonds on the boss alternate close and far baits; only which one comes first is random.
public sealed class M4sWitchHuntRolls : RollsDefinition<M4sWitchHuntRolls>
{
    public static readonly Roll<Hunt> HuntKind = Roll.AnyOf<Hunt>().Ui("Witch Hunt");

    public static readonly Roll<bool> CloseFirst = Roll.Bool().Ui("First bait close");
}

public static class M4sWitchHuntRollsExtensions
{
    extension(Rolls<M4sWitchHuntRolls> rolls)
    {
        public Hunt HuntKind => rolls.Get(HuntKind);
        public bool CloseFirst => rolls.Get(CloseFirst);
        public bool IsOut(int step) => (step % 2 == 0) == rolls.HuntKind.OutFirst;
        public bool IsClose(int step) => (step % 2 == 0) == rolls.CloseFirst;
    }
}
