using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.M5sConstants;
using static AnoMech.Scenarios.M5s.SnapTwist.M5sSnapTwistRolls;

namespace AnoMech.Scenarios.M5s.SnapTwist;

public sealed record Snaps(string Label, uint BossCast, EnemyAction[] Hits) : IRollValue
{
    public static readonly Snaps Two = new("2-snap", ActionId.TwoSnapTwist, M5sActions.TwoSnap);
    public static readonly Snaps Three = new("3-snap", ActionId.ThreeSnapTwist, M5sActions.ThreeSnap);
    public static readonly Snaps Four = new("4-snap", ActionId.FourSnapTwist, M5sActions.FourSnap);
}

public sealed record Side(string Label, uint Flip, uint PlayCast, bool Roles) : IRollValue
{
    public static readonly Side A = new("A-side (role stacks)", ActionId.FlipToASide, ActionId.PlayASideCast, true);
    public static readonly Side B = new("B-side (light party lines)", ActionId.FlipToBSide, ActionId.PlayBSideCast, false);
}

public sealed class M5sSnapTwistRolls : RollsDefinition<M5sSnapTwistRolls>
{
    public static readonly Roll<Snaps> SnapCount = Roll.AnyOf<Snaps>().Ui("Snaps");

    public static readonly Roll<Direction> SnapSide = Roll.AnyCardinal().Ui("Snapped half");

    public static readonly Roll<Side> Record = Roll.AnyOf<Side>().Ui("Record side");
}

public static class M5sSnapTwistRollsExtensions
{
    extension(Rolls<M5sSnapTwistRolls> rolls)
    {
        public Snaps SnapCount => rolls.Get(SnapCount);
        public float SnapBearing => rolls.Get(SnapSide).RadiansFromNorth;
        public Side Record => rolls.Get(Record);
    }
}
