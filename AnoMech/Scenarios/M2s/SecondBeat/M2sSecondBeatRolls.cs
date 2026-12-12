using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M2s.SecondBeat.M2sSecondBeatRolls;

namespace AnoMech.Scenarios.M2s.SecondBeat;

// In each role group two players start the beat on one heart and two on none. Heartsick marks one
// player on none in each group, Heartsore two of the four on one heart, and the two towers stand
// north and south or east and west.
public sealed class M2sSecondBeatRolls : RollsDefinition<M2sSecondBeatRolls>
{
    public static readonly Roll<IReadOnlyList<int>> SupportHearts = Roll.Shuffle(1, 1, 0, 0);

    public static readonly Roll<IReadOnlyList<int>> DpsHearts = Roll.Shuffle(1, 1, 0, 0);

    public static readonly Roll<bool> DropOfLove = Roll.Bool().Ui("Drop of Love (partner stacks) instead of Spread Love");

    public static readonly Roll<RoleGroup> DropGroup = Roll.SupportsOrDps().Ui("Drop of Love on");

    public static readonly Roll<bool> SupportHeartsickFirst = Roll.Bool();

    public static readonly Roll<bool> DpsHeartsickFirst = Roll.Bool();

    public static readonly Roll<int> HeartsorePair = Roll.OneOf(0, 1, 2, 3, 4, 5);

    public static readonly Roll<bool> TowersNorthSouth = Roll.Bool().Ui("Towers north and south");

    public static readonly Roll<bool> Twist = Roll.Bool().Ui("Tempting Twist instead of Honey Beeline");
}

public static class M2sSecondBeatRollsExtensions
{
    private static readonly (int, int)[] Pairs = [(0, 1), (0, 2), (0, 3), (1, 2), (1, 3), (2, 3)];

    extension(Rolls<M2sSecondBeatRolls> rolls)
    {
        public int StartingHearts(PartyRole role)
            => role.IsDps() ? rolls.Get(DpsHearts)[(int)role - 4] : rolls.Get(SupportHearts)[(int)role];

        public bool DropOfLove => rolls.Get(DropOfLove);
        public RoleGroup DropGroup => rolls.Get(DropGroup);
        public bool TowersNorthSouth => rolls.Get(TowersNorthSouth);
        public bool Twist => rolls.Get(Twist);

        public IReadOnlyList<PartyRole> NoHearts
            => [.. System.Enum.GetValues<PartyRole>().Where(r => rolls.StartingHearts(r) == 0)];

        public IReadOnlyList<PartyRole> OneHeart
            => [.. System.Enum.GetValues<PartyRole>().Where(r => rolls.StartingHearts(r) == 1)];

        public IReadOnlyList<PartyRole> HeartsickTargets
        {
            get
            {
                var supports = rolls.NoHearts.Where(r => !r.IsDps()).ToList();
                var dps = rolls.NoHearts.Where(r => r.IsDps()).ToList();
                return [supports[rolls.Get(SupportHeartsickFirst) ? 0 : 1], dps[rolls.Get(DpsHeartsickFirst) ? 0 : 1]];
            }
        }

        public IReadOnlyList<PartyRole> HeartsoreTargets
        {
            get
            {
                var (a, b) = Pairs[rolls.Get(HeartsorePair)];
                return [rolls.OneHeart[a], rolls.OneHeart[b]];
            }
        }

        public IReadOnlyList<PartyRole> TowerSoakers
            => [.. rolls.OneHeart.Where(r => !rolls.HeartsoreTargets.Contains(r))];
    }
}
