using System.Collections.Generic;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M5s.ArcadyNightEncore.M5sArcadyNightEncoreRolls;

namespace AnoMech.Scenarios.M5s.ArcadyNightEncore;

public sealed class M5sArcadyNightEncoreRolls : RollsDefinition<M5sArcadyNightEncoreRolls>
{
    public static readonly Roll<RoleGroup> FirstCone = Roll.SupportsOrDps().Ui("First cone takes");

    public static readonly Roll<IReadOnlyList<int>> SupportOrder = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<IReadOnlyList<int>> DpsOrder = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<Direction> Cleave1 = Roll.AnyCardinal().Ui("Cleave 1 sweeps");
    public static readonly Roll<Direction> Cleave2 = Roll.AnyCardinal().Ui("Cleave 2 sweeps");
    public static readonly Roll<Direction> Cleave3 = Roll.AnyCardinal().Ui("Cleave 3 sweeps");
    public static readonly Roll<Direction> Cleave4 = Roll.AnyCardinal().Ui("Cleave 4 sweeps");
    public static readonly Roll<Direction> Cleave5 = Roll.AnyCardinal().Ui("Cleave 5 sweeps");
    public static readonly Roll<Direction> Cleave6 = Roll.AnyCardinal().Ui("Cleave 6 sweeps");
    public static readonly Roll<Direction> Cleave7 = Roll.AnyCardinal().Ui("Cleave 7 sweeps");
    public static readonly Roll<Direction> Cleave8 = Roll.AnyCardinal().Ui("Cleave 8 sweeps");
}

public static class M5sArcadyNightEncoreRollsExtensions
{
    private static readonly Roll<Direction>[] Cleaves = [Cleave1, Cleave2, Cleave3, Cleave4, Cleave5, Cleave6, Cleave7, Cleave8];

    extension(Rolls<M5sArcadyNightEncoreRolls> rolls)
    {
        public PartyRole Target(int hit)
        {
            var first = rolls.Get(FirstCone);
            var group = hit % 2 == 0 ? first : first == RoleGroup.Supports ? RoleGroup.Dps : RoleGroup.Supports;
            var order = group == RoleGroup.Supports ? rolls.Get(SupportOrder) : rolls.Get(DpsOrder);
            return group.Roles[order[hit / 2]];
        }

        public float CleaveBearing(int cleave) => rolls.Get(Cleaves[cleave]).RadiansFromNorth;
    }
}
