using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M2s.M2sConstants;
using static AnoMech.Scenarios.M2s.Venom.M2sVenomRolls;

namespace AnoMech.Scenarios.M2s.Venom;

public sealed record StoredVenom(string Label, uint BossCast, EnemyAction Hit, bool OnEveryone) : IRollValue
{
    public static readonly StoredVenom Splash = new("Splash of Venom (spread)", ActionId.SplashOfVenom, M2sActions.SplashOfVenomHit, true);
    public static readonly StoredVenom Drop = new("Drop of Venom (partner stacks)", ActionId.DropOfVenom, M2sActions.DropOfVenomHit, false);
}

public sealed record SpearPattern(string Label, uint BossCast, EnemyAction Hit, Placement At) : IRollValue
{
    public static readonly SpearPattern Twist = new("Tempting Twist (donut)", ActionId.TemptingTwist, M2sActions.TemptingTwistDonut,
        new Placement(Vector3.Zero, 0f));

    public static readonly SpearPattern Beeline = new("Honey Beeline (line)", ActionId.HoneyBeeline, M2sActions.HoneyBeelineLine,
        new Placement(new Vector3(0f, 0f, 30f), System.MathF.PI));
}

// Honey stores Splash and Drop of Venom one after the other and lets each out a few seconds after
// the next Tempting Twist or Honey Beeline; each pattern is used once. A tank buster follows:
// Stinging Slash cones on both tanks, or Killer Sting shared on the main tank (UNVERIFIED: which tank).
public sealed class M2sVenomRolls : RollsDefinition<M2sVenomRolls>
{
    public static readonly Roll<StoredVenom> FirstVenom = Roll.AnyOf<StoredVenom>().Ui("First stored venom");

    public static readonly Roll<SpearPattern> FirstPattern = Roll.AnyOf<SpearPattern>().Ui("First spear pattern");

    public static readonly Roll<RoleGroup> DropGroup = Roll.SupportsOrDps().Ui("Drop of Venom on");

    public static readonly Roll<bool> KillerSting = Roll.Bool().Ui("Tank buster is Killer Sting (shared)");
}

public static class M2sVenomRollsExtensions
{
    extension(Rolls<M2sVenomRolls> rolls)
    {
        public StoredVenom FirstVenom => rolls.Get(FirstVenom);
        public StoredVenom SecondVenom => rolls.FirstVenom == StoredVenom.Splash ? StoredVenom.Drop : StoredVenom.Splash;
        public SpearPattern FirstPattern => rolls.Get(FirstPattern);
        public SpearPattern SecondPattern => rolls.FirstPattern == SpearPattern.Twist ? SpearPattern.Beeline : SpearPattern.Twist;
        public RoleGroup DropGroup => rolls.Get(DropGroup);
        public bool KillerSting => rolls.Get(KillerSting);
    }
}
