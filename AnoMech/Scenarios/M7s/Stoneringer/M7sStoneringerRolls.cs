using AnoMech.Core.EnemyActions;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M7s.M7sConstants;
using static AnoMech.Scenarios.M7s.Stoneringer.M7sStoneringerRolls;

namespace AnoMech.Scenarios.M7s.Stoneringer;

public sealed record Weapon(string Label, uint Draw, uint SwingVisual, EnemyAction Swing, bool GetIn) : IRollValue
{
    public static readonly Weapon Circle = new("Circle (get out)", ActionId.StoneringerCircle, ActionId.BrutishSwingCircleVisual,
        M7sActions.BrutishSwingCircle, false);

    public static readonly Weapon Donut = new("Donut (get in)", ActionId.StoneringerDonut, ActionId.BrutishSwingDonutVisual,
        M7sActions.BrutishSwingDonut, true);
}

public sealed record Smash(string Label, uint BossCast, bool Nearest) : IRollValue
{
    public static readonly Smash Here = new("Smash Here (nearest)", ActionId.SmashHere, true);
    public static readonly Smash There = new("Smash There (furthest)", ActionId.SmashThere, false);
}

public sealed class M7sStoneringerRolls : RollsDefinition<M7sStoneringerRolls>
{
    public static readonly Roll<Weapon> WeaponKind = Roll.AnyOf<Weapon>().Ui("Weapon");

    public static readonly Roll<Smash> SmashKind = Roll.AnyOf<Smash>().Ui("Smash");
}

public static class M7sStoneringerRollsExtensions
{
    extension(Rolls<M7sStoneringerRolls> rolls)
    {
        public Weapon WeaponKind => rolls.Get(WeaponKind);
        public Smash SmashKind => rolls.Get(SmashKind);
    }
}
