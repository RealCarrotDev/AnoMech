using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M1s.M1sConstants;
using static AnoMech.Scenarios.M1s.Soulshade.M1sSoulshadeRolls;

namespace AnoMech.Scenarios.M1s.Soulshade;

public sealed record PawOrder(string Label, bool LeftFirst,
    uint BossCast, EnemyAction BossFirst, EnemyAction BossSecond,
    uint CloneCast, EnemyAction CloneFirst, EnemyAction CloneSecond) : IRollValue
{
    public static readonly PawOrder LeftThenRight = new("Left, then right", true,
        ActionId.OneTwoPawLeftRight, M1sActions.OneTwoPawLeftFirst, M1sActions.OneTwoPawRightSecond,
        ActionId.SoulshadeOneTwoPawLeftRight, M1sActions.SoulshadeOneTwoPawLeftFirst, M1sActions.SoulshadeOneTwoPawRightSecond);

    public static readonly PawOrder RightThenLeft = new("Right, then left", false,
        ActionId.OneTwoPawRightLeft, M1sActions.OneTwoPawRightFirst, M1sActions.OneTwoPawLeftSecond,
        ActionId.SoulshadeOneTwoPawRightLeft, M1sActions.SoulshadeOneTwoPawRightFirst, M1sActions.SoulshadeOneTwoPawLeftSecond);
}

public sealed record Swipe(string Label, uint BossCast, EnemyAction Stack, uint ShadeCast, EnemyAction ShadeStack) : IRollValue
{
    public static readonly Swipe Quadruple = new("Quadruple Swipe (pairs)", ActionId.QuadrupleSwipe, M1sActions.QuadrupleSwipeStack,
        ActionId.ShadeQuadrupleSwipe, M1sActions.ShadeQuadrupleSwipeStack);
    public static readonly Swipe Double = new("Double Swipe (light parties)", ActionId.DoubleSwipe, M1sActions.DoubleSwipeStack,
        ActionId.ShadeDoubleSwipe, M1sActions.ShadeDoubleSwipeStack);
}

// Nine Lives keeps the boss's One-two Paw for the two Soulshades, one on a cardinal and one on an
// intercardinal 135 degrees round, each facing its own way. Quadruple Swipe falls on one role group.
public sealed class M1sSoulshadeRolls : RollsDefinition<M1sSoulshadeRolls>
{
    public static readonly Roll<PawOrder> Paw = Roll.AnyOf<PawOrder>().Ui("One-two Paw");

    public static readonly Roll<Direction> CardinalShade = Roll.AnyCardinal().Ui("Cardinal Soulshade");

    public static readonly Roll<bool> IntercardinalClockwise = Roll.Bool().Ui("Second Soulshade clockwise");

    // UNVERIFIED: that the cardinal one always faces along the rim and the other along its spoke.
    public static readonly Roll<bool> CardinalShadeFacesClockwise = Roll.Bool().Ui("Cardinal Soulshade faces clockwise");

    public static readonly Roll<bool> IntercardinalShadeFacesOut = Roll.Bool().Ui("Intercardinal Soulshade faces out");

    public static readonly Roll<Swipe> SwipeKind = Roll.AnyOf<Swipe>().Ui("Swipe");

    public static readonly Roll<RoleGroup> QuadrupleSwipeGroup = Roll.SupportsOrDps().Ui("Quadruple Swipe on");

    public static readonly Roll<bool> LeapsLeft = Roll.Bool().Ui("Leaping Quadruple Crossing to the left");
}

public static class M1sSoulshadeRollsExtensions
{
    extension(Rolls<M1sSoulshadeRolls> rolls)
    {
        public PawOrder Paw => rolls.Get(Paw);
        public Swipe SwipeKind => rolls.Get(SwipeKind);
        public RoleGroup QuadrupleSwipeGroup => rolls.Get(QuadrupleSwipeGroup);
        public bool LeapsLeft => rolls.Get(LeapsLeft);
        public float CardinalShadeBearing => rolls.Get(CardinalShade).RadiansFromNorth;

        public float IntercardinalShadeBearing
            => rolls.CardinalShadeBearing + (rolls.Get(IntercardinalClockwise) ? 1f : -1f) * 3f * System.MathF.PI / 4f;

        public float CardinalShadeFacingBearing
            => rolls.CardinalShadeBearing + (rolls.Get(CardinalShadeFacesClockwise) ? 1f : -1f) * System.MathF.PI / 2f;

        public float IntercardinalShadeFacingBearing
            => rolls.IntercardinalShadeBearing + (rolls.Get(IntercardinalShadeFacesOut) ? 0f : System.MathF.PI);

        public PartyRole[] SwipeTargets
            => rolls.SwipeKind == Swipe.Double
                ? [PartyRole.RegenHealer, PartyRole.ShieldHealer]
                : [.. rolls.QuadrupleSwipeGroup.Roles];
    }
}
