using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M3s.M3sConstants;
using static AnoMech.Scenarios.M3s.LariatDive.M3sLariatDiveRolls;

namespace AnoMech.Scenarios.M3s.LariatDive;

public sealed record Lariat(string Label, uint OutCast, uint InCast, EnemyAction Circle, EnemyAction Donut, EnemyAction Cone, bool OnEveryone)
    : IRollValue
{
    public static readonly Lariat Octuple = new("Octuple Lariat (spread)", ActionId.OctupleLariatOut, ActionId.OctupleLariatIn,
        M3sActions.OctupleLariatCircle, M3sActions.OctupleLariatDonut, M3sActions.OctupleBlazingLariat, true);

    public static readonly Lariat Quadruple = new("Quadruple Lariat (partners)", ActionId.QuadrupleLariatOut, ActionId.QuadrupleLariatIn,
        M3sActions.QuadrupleLariatCircle, M3sActions.QuadrupleLariatDonut, M3sActions.QuadrupleBlazingLariat, false);
}

public sealed record Dive(string Label, uint BossCast, EnemyAction Landing, EnemyAction Boom, bool OnEveryone) : IRollValue
{
    public static readonly Dive Octoboom = new("Octoboom Dive (spread)", ActionId.OctoboomDive,
        M3sActions.OctoboomDiveProximity, M3sActions.OctoboomDiveboom, true);

    public static readonly Dive Quadroboom = new("Quadroboom Dive (partners)", ActionId.QuadroboomDive,
        M3sActions.QuadroboomDiveProximity, M3sActions.QuadroboomDiveboom, false);
}

public sealed class M3sLariatDiveRolls : RollsDefinition<M3sLariatDiveRolls>
{
    public static readonly Roll<Lariat> LariatKind = Roll.AnyOf<Lariat>().Ui("Lariat");

    public static readonly Roll<bool> Burning = Roll.Bool().Ui("Brute Bomber burning (donut)");

    public static readonly Roll<RoleGroup> LariatGroup = Roll.SupportsOrDps().Ui("Quadruple Lariat on");

    public static readonly Roll<Dive> DiveKind = Roll.AnyOf<Dive>().Ui("Dive");

    public static readonly Roll<RoleGroup> DiveGroup = Roll.SupportsOrDps().Ui("Quadroboom Dive on");

    public static readonly Roll<Direction> DiveWall = Roll.AnyCardinal().Ui("Dive wall");
}

public static class M3sLariatDiveRollsExtensions
{
    extension(Rolls<M3sLariatDiveRolls> rolls)
    {
        public Lariat LariatKind => rolls.Get(LariatKind);
        public bool Burning => rolls.Get(Burning);
        public RoleGroup LariatGroup => rolls.Get(LariatGroup);
        public Dive DiveKind => rolls.Get(DiveKind);
        public RoleGroup DiveGroup => rolls.Get(DiveGroup);
        public float DiveWallBearing => rolls.Get(DiveWall).RadiansFromNorth;
    }
}
