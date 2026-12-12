using System.Collections.Generic;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Scenarios.M2s.Venom;
using static AnoMech.Scenarios.M2s.PoisonSting.M2sPoisonStingRolls;

namespace AnoMech.Scenarios.M2s.PoisonSting;

// Honey stores Splash or Drop of Venom for the Tempting Twist or Honey Beeline at the end. Poison
// Sting marks one support and one DPS at a time, four times over; Bee Sting stacks on one of each.
public sealed class M2sPoisonStingRolls : RollsDefinition<M2sPoisonStingRolls>
{
    public static readonly Roll<StoredVenom> StoredVenom = Roll.AnyOf<StoredVenom>().Ui("Stored venom");

    public static readonly Roll<RoleGroup> DropGroup = Roll.SupportsOrDps().Ui("Drop of Venom on");

    public static readonly Roll<IReadOnlyList<int>> SupportOrder = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<IReadOnlyList<int>> DpsOrder = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<int> SupportStack = Roll.OneOf(0, 1, 2, 3);

    public static readonly Roll<int> DpsStack = Roll.OneOf(0, 1, 2, 3);

    public static readonly Roll<bool> KillerSting = Roll.Bool().Ui("Tank buster is Killer Sting (shared)");

    public static readonly Roll<SpearPattern> Pattern = Roll.AnyOf<SpearPattern>().Ui("Spear pattern");
}

public static class M2sPoisonStingRollsExtensions
{
    extension(Rolls<M2sPoisonStingRolls> rolls)
    {
        public StoredVenom Venom => rolls.Get(M2sPoisonStingRolls.StoredVenom);
        public RoleGroup DropGroup => rolls.Get(DropGroup);
        public bool KillerSting => rolls.Get(KillerSting);
        public SpearPattern Pattern => rolls.Get(Pattern);

        public IReadOnlyList<PartyRole> PoisonTargets(int round)
            => [RoleGroup.Supports.Roles[rolls.Get(SupportOrder)[round]], RoleGroup.Dps.Roles[rolls.Get(DpsOrder)[round]]];

        public IReadOnlyList<PartyRole> BeeStingTargets
            => [RoleGroup.Supports.Roles[rolls.Get(SupportStack)], RoleGroup.Dps.Roles[rolls.Get(DpsStack)]];
    }
}
