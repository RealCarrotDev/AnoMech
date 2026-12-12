using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.Moonburn.M5sMoonburnRolls;

namespace AnoMech.Scenarios.M5s.Moonburn;

public sealed class M5sMoonburnRolls : RollsDefinition<M5sMoonburnRolls>
{
    public static readonly Roll<bool> NorthSouthSafe = Roll.Bool().Ui("North and south left open (else east and west)");

    public static readonly Roll<bool> Quarter = Roll.Bool().Ui("Quarter Beats (else Eighth)");

    public static readonly Roll<RoleGroup> QuarterTargets = Roll.SupportsOrDps().Ui("Quarter Beats on");
}

public static class M5sMoonburnRollsExtensions
{
    extension(Rolls<M5sMoonburnRolls> rolls)
    {
        public bool NorthSouthSafe => rolls.Get(NorthSouthSafe);
        public bool Quarter => rolls.Get(Quarter);
        public RoleGroup QuarterTargets => rolls.Get(QuarterTargets);
    }
}
