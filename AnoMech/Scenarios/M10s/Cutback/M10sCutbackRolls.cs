using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M10s.Cutback.M10sCutbackRolls;

namespace AnoMech.Scenarios.M10s.Cutback;

public sealed class M10sCutbackRolls : RollsDefinition<M10sCutbackRolls>
{
    public static readonly Roll<Direction> FireCorner = Roll.AnyIntercardinal().Ui("The Flame Floater fire fills this corner");

    public static readonly Roll<PartyRole> PyrotationTarget = Roll.OneOf(PartyRole.ShieldHealer, PartyRole.RegenHealer).Ui("Pyrotation on");
}

public static class M10sCutbackRollsExtensions
{
    extension(Rolls<M10sCutbackRolls> rolls)
    {
        public float FireCorner => rolls.Get(FireCorner).RadiansFromNorth;
        public PartyRole PyrotationTarget => rolls.Get(PyrotationTarget);
    }
}
