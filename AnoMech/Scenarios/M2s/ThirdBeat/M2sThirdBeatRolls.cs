using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M2s.ThirdBeat.M2sThirdBeatRolls;

namespace AnoMech.Scenarios.M2s.ThirdBeat;

// One role group's Poison 'n' Pop runs out after the first Stage Combo and the other's after the
// second. The first four towers pair up north and south or east and west, the second four the other
// way round (UNVERIFIED: that the second set always turns).
public sealed class M2sThirdBeatRolls : RollsDefinition<M2sThirdBeatRolls>
{
    public static readonly Roll<StageCombo.StageCombo> FirstCombo = Roll.AnyOf<StageCombo.StageCombo>().Ui("First combo");

    public static readonly Roll<StageCombo.StageCombo> SecondCombo = Roll.AnyOf<StageCombo.StageCombo>().Ui("Second combo");

    public static readonly Roll<RoleGroup> FirstBurst = Roll.SupportsOrDps().Ui("Shorter Poison 'n' Pop on");

    public static readonly Roll<bool> FirstTowersNorthSouth = Roll.Bool().Ui("First towers north and south");

    public static readonly Roll<bool> DropOfLove = Roll.Bool().Ui("Drop of Love (partner stacks) instead of Spread Love");

    public static readonly Roll<RoleGroup> DropGroup = Roll.SupportsOrDps().Ui("Drop of Love on");

    public static readonly Roll<bool> Twist = Roll.Bool().Ui("Tempting Twist instead of Honey Beeline");
}

public static class M2sThirdBeatRollsExtensions
{
    extension(Rolls<M2sThirdBeatRolls> rolls)
    {
        public StageCombo.StageCombo FirstCombo => rolls.Get(FirstCombo);
        public StageCombo.StageCombo SecondCombo => rolls.Get(SecondCombo);
        public RoleGroup FirstBurst => rolls.Get(FirstBurst);
        public RoleGroup SecondBurst => rolls.FirstBurst == RoleGroup.Supports ? RoleGroup.Dps : RoleGroup.Supports;
        public bool FirstTowersNorthSouth => rolls.Get(FirstTowersNorthSouth);
        public bool DropOfLove => rolls.Get(DropOfLove);
        public RoleGroup DropGroup => rolls.Get(DropGroup);
        public bool Twist => rolls.Get(Twist);
    }
}
