using System.Collections.Generic;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.ArcadyNightFever.M5sArcadyNightFeverRolls;

namespace AnoMech.Scenarios.M5s.ArcadyNightFever;

public sealed class M5sArcadyNightFeverRolls : RollsDefinition<M5sArcadyNightFeverRolls>
{
    public static readonly Roll<RoleGroup> FirstCone = Roll.SupportsOrDps().Ui("First cone takes");

    public static readonly Roll<IReadOnlyList<int>> SupportOrder = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<IReadOnlyList<int>> DpsOrder = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<bool> Cleave1 = Roll.Bool().Ui("Cleave 1 sweeps east");
    public static readonly Roll<bool> Cleave2 = Roll.Bool().Ui("Cleave 2 sweeps east");
    public static readonly Roll<bool> Cleave3 = Roll.Bool().Ui("Cleave 3 sweeps east");
    public static readonly Roll<bool> Cleave4 = Roll.Bool().Ui("Cleave 4 sweeps east");
    public static readonly Roll<bool> Cleave5 = Roll.Bool().Ui("Cleave 5 sweeps east");
    public static readonly Roll<bool> Cleave6 = Roll.Bool().Ui("Cleave 6 sweeps east");
    public static readonly Roll<bool> Cleave7 = Roll.Bool().Ui("Cleave 7 sweeps east");
    public static readonly Roll<bool> Cleave8 = Roll.Bool().Ui("Cleave 8 sweeps east");
}

public static class M5sArcadyNightFeverRollsExtensions
{
    private static readonly Roll<bool>[] Cleaves = [Cleave1, Cleave2, Cleave3, Cleave4, Cleave5, Cleave6, Cleave7, Cleave8];

    extension(Rolls<M5sArcadyNightFeverRolls> rolls)
    {
        public PartyRole Target(int hit)
        {
            var first = rolls.Get(FirstCone);
            var group = hit % 2 == 0 ? first : first == RoleGroup.Supports ? RoleGroup.Dps : RoleGroup.Supports;
            var order = group == RoleGroup.Supports ? rolls.Get(SupportOrder) : rolls.Get(DpsOrder);
            return group.Roles[order[hit / 2]];
        }

        public bool CleaveEast(int cleave) => rolls.Get(Cleaves[cleave]);
    }
}
