using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M3s.Fusefield.M3sFusefieldRolls;

namespace AnoMech.Scenarios.M3s.Fusefield;

// Four of the eight fuses are short, and one role group's Bombarium runs out first.
public sealed class M3sFusefieldRolls : RollsDefinition<M3sFusefieldRolls>
{
    public static readonly Roll<IReadOnlyList<int>> Fuses = Roll.Shuffle(0, 1, 2, 3, 4, 5, 6, 7);

    public static readonly Roll<RoleGroup> ShortGroup = Roll.SupportsOrDps().Ui("Short Bombarium on");
}

public static class M3sFusefieldRollsExtensions
{
    extension(Rolls<M3sFusefieldRolls> rolls)
    {
        public bool IsShort(int fuse) => rolls.Get(Fuses).Take(4).Contains(fuse);
        public RoleGroup ShortGroup => rolls.Get(ShortGroup);
        public bool ShortBombarium(PartyRole role) => rolls.ShortGroup.Contains(role);
    }
}
