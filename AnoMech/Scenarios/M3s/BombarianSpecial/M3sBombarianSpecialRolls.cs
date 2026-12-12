using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M3s.BombarianSpecial.M3sBombarianSpecialRolls;

namespace AnoMech.Scenarios.M3s.BombarianSpecial;

public sealed class M3sBombarianSpecialRolls : RollsDefinition<M3sBombarianSpecialRolls>
{
    public static readonly Roll<bool> Octoboom = Roll.Bool().Ui("Octoboom (spread) instead of Quadroboom (pairs)");

    public static readonly Roll<RoleGroup> PairGroup = Roll.SupportsOrDps().Ui("Quadroboom pairs on");
}

public static class M3sBombarianSpecialRollsExtensions
{
    extension(Rolls<M3sBombarianSpecialRolls> rolls)
    {
        public bool Octoboom => rolls.Get(Octoboom);
        public RoleGroup PairGroup => rolls.Get(PairGroup);
    }
}
