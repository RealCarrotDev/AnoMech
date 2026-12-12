using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Scenarios.M3s.LariatDive;
using static AnoMech.Scenarios.M3s.FuseOrFoe.M3sFuseOrFoeRolls;

namespace AnoMech.Scenarios.M3s.FuseOrFoe;

// UNVERIFIED: that the spin can start on any cardinal, turn either way, and that either diagonal can
// take the first Explosive Rain; one log had south, counterclockwise, and northwest and southeast first.
public sealed class M3sFuseOrFoeRolls : RollsDefinition<M3sFuseOrFoeRolls>
{
    public static readonly Roll<Direction> SpinStart = Roll.AnyCardinal().Ui("Infernal Spin starts facing");

    public static readonly Roll<bool> Clockwise = Roll.Bool().Ui("Infernal Spin turns clockwise");

    public static readonly Roll<bool> FirstRainNorthwest = Roll.Bool().Ui("First Explosive Rain on northwest and southeast");

    public static readonly Roll<RoleGroup> ShortFuses = Roll.SupportsOrDps().Ui("Short fuses on");

    public static readonly Roll<Lariat> LariatKind = Roll.AnyOf<Lariat>().Ui("Lariat");

    public static readonly Roll<bool> Burning = Roll.Bool().Ui("Brute Bomber burning (donut)");

    public static readonly Roll<RoleGroup> LariatGroup = Roll.SupportsOrDps().Ui("Quadruple Lariat on");
}

public static class M3sFuseOrFoeRollsExtensions
{
    extension(Rolls<M3sFuseOrFoeRolls> rolls)
    {
        public float SpinStartBearing => rolls.Get(SpinStart).RadiansFromNorth;
        public bool Clockwise => rolls.Get(Clockwise);
        public bool FirstRainNorthwest => rolls.Get(FirstRainNorthwest);
        public RoleGroup ShortFuses => rolls.Get(ShortFuses);
        public RoleGroup LongFuses => rolls.ShortFuses == RoleGroup.Supports ? RoleGroup.Dps : RoleGroup.Supports;
        public Lariat LariatKind => rolls.Get(LariatKind);
        public bool Burning => rolls.Get(Burning);
        public RoleGroup LariatGroup => rolls.Get(LariatGroup);
    }
}
