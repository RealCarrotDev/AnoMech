using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M6s.Quicksand.M6sQuicksandRolls;

namespace AnoMech.Scenarios.M6s.Quicksand;

public sealed class M6sQuicksandRolls : RollsDefinition<M6sQuicksandRolls>
{
    public static readonly Roll<Direction> CutCorner = Roll.AnyIntercardinal().Ui("Corner the cacti cut off");

    public static readonly Roll<bool> PartyCactusClockwise = Roll.Bool().Ui("Party's corner: cactus on its clockwise wall");

    public static readonly Roll<bool> LeftCactusClockwise = Roll.Bool().Ui("Light party 1 healer's corner: cactus on its clockwise wall");

    public static readonly Roll<bool> RightCactusClockwise = Roll.Bool().Ui("Light party 2 healer's corner: cactus on its clockwise wall");

    public static readonly Roll<Direction> QuicksandEdge = Roll.AnyCardinal().Ui("Pudding Graf: quicksand on this half");

    public static readonly Roll<RoleGroup> Winged = Roll.SupportsOrDps().Ui("Pudding Graf: winged bombs on");
}

public static class M6sQuicksandRollsExtensions
{
    extension(Rolls<M6sQuicksandRolls> rolls)
    {
        public float CutCorner => rolls.Get(CutCorner).RadiansFromNorth;

        public bool CactusClockwise(int corner) => rolls.Get(corner switch
        {
            0 => PartyCactusClockwise,
            1 => LeftCactusClockwise,
            _ => RightCactusClockwise,
        });

        public float QuicksandEdge => rolls.Get(QuicksandEdge).RadiansFromNorth;

        public bool HasWinged(PartyRole role) => rolls.Get(Winged).Contains(role);
    }
}
