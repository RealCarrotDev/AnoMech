using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M3s.Fusedown.M3sFusedownRolls;

namespace AnoMech.Scenarios.M3s.Fusedown;

public sealed record FusePattern(string Label, bool NortheastLong) : IRollValue
{
    public static readonly FusePattern Northeast = new("Long fuses N, NE, E and SW", true);
    public static readonly FusePattern Southwest = new("Long fuses S, SW, W and NE", false);
}

// Eight Lit Fuses, three long ones bunched towards one corner and a fourth on the opposite one. One
// role group carries short fuses, the other long ones.
public sealed class M3sFusedownRolls : RollsDefinition<M3sFusedownRolls>
{
    public static readonly Roll<FusePattern> Pattern = Roll.AnyOf<FusePattern>().Ui("Bombs");

    public static readonly Roll<RoleGroup> ShortFuses = Roll.SupportsOrDps().Ui("Short fuses on");
}

public static class M3sFusedownRollsExtensions
{
    extension(Rolls<M3sFusedownRolls> rolls)
    {
        public FusePattern Pattern => rolls.Get(Pattern);
        public RoleGroup ShortFuses => rolls.Get(ShortFuses);
        public RoleGroup LongFuses => rolls.ShortFuses == RoleGroup.Supports ? RoleGroup.Dps : RoleGroup.Supports;
        public float Flip => rolls.Pattern.NortheastLong ? 1f : -1f;
    }
}
