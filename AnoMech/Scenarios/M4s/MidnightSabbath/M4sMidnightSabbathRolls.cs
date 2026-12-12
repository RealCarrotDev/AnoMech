using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.M4sConstants;
using static AnoMech.Scenarios.M4s.MidnightSabbath.M4sMidnightSabbathRolls;

namespace AnoMech.Scenarios.M4s.MidnightSabbath;

public sealed record ReplicaKind(string Label, EnemyAction Hit, bool Cannon) : IRollValue
{
    public static readonly ReplicaKind Cannons = new("Cannons (lines)", M4sActions.WickedCannon, true);
    public static readonly ReplicaKind Winged = new("Winged (donuts)", M4sActions.ReplicaThundering, false);
}

public sealed record Burst(string Label, uint BossCast, EnemyAction Hit, bool OnEveryone) : IRollValue
{
    public static readonly Burst Scattered = new("Scattered Burst (spread)", ActionId.ScatteredBurst, M4sActions.WickedSpark, true);
    public static readonly Burst Concentrated = new("Concentrated Burst (partners)", ActionId.ConcentratedBurst, M4sActions.WickedFlare, false);
}

// Eight Wicked Replicas, four on the cardinals and four on the intercardinals, one set first. Each set
// is all cannons or all winged. The boss casts one Burst and follows it with the other.
public sealed class M4sMidnightSabbathRolls : RollsDefinition<M4sMidnightSabbathRolls>
{
    public static readonly Roll<bool> CardinalsFirst = Roll.Bool().Ui("Cardinal replicas first");

    public static readonly Roll<ReplicaKind> FirstSet = Roll.AnyOf<ReplicaKind>().Ui("First replicas");

    public static readonly Roll<ReplicaKind> SecondSet = Roll.AnyOf<ReplicaKind>().Ui("Second replicas");

    public static readonly Roll<Burst> FirstBurst = Roll.AnyOf<Burst>().Ui("First Burst");

    public static readonly Roll<RoleGroup> ConcentratedGroup = Roll.SupportsOrDps().Ui("Concentrated Burst on");
}

public static class M4sMidnightSabbathRollsExtensions
{
    extension(Rolls<M4sMidnightSabbathRolls> rolls)
    {
        public bool CardinalsFirst => rolls.Get(CardinalsFirst);
        public ReplicaKind FirstSet => rolls.Get(FirstSet);
        public ReplicaKind SecondSet => rolls.Get(SecondSet);
        public Burst FirstBurst => rolls.Get(FirstBurst);
        public Burst SecondBurst => rolls.FirstBurst == Burst.Scattered ? Burst.Concentrated : Burst.Scattered;
        public RoleGroup ConcentratedGroup => rolls.Get(ConcentratedGroup);
    }
}
