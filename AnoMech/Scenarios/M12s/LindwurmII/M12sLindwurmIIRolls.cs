using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.LindwurmII.M12sLindwurmIIRolls;

namespace AnoMech.Scenarios.M12s.LindwurmII;

public sealed record SobatTurn(string Label, float Radians) : IRollValue
{
    public static readonly SobatTurn None = new("Doesn't turn", 0f);
    public static readonly SobatTurn Right = new("Turns right", System.MathF.PI / 2f);
    public static readonly SobatTurn Around = new("Turns around", System.MathF.PI);
    public static readonly SobatTurn Left = new("Turns left", -System.MathF.PI / 2f);
}

public sealed class M12sLindwurmIIRolls : RollsDefinition<M12sLindwurmIIRolls>
{
    public static readonly Roll<PartyRole> KickTarget = Roll.AnyOf<PartyRole>().Ui("Snaking Kick turns to");

    public static readonly Roll<SobatTurn> Turn = Roll.AnyOf<SobatTurn>().Ui("Double Sobat's second kick");
}

public static class M12sLindwurmIIRollsExtensions
{
    extension(Rolls<M12sLindwurmIIRolls> rolls)
    {
        public PartyRole KickTarget => rolls.Get(KickTarget);
        public float Turn => rolls.Get(Turn).Radians;
    }
}
