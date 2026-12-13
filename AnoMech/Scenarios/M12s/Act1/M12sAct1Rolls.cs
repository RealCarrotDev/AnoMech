using System.Collections.Generic;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.Act1.M12sAct1Rolls;

namespace AnoMech.Scenarios.M12s.Act1;

public sealed record CellFacing(string Label, float Offset) : IRollValue
{
    public static readonly CellFacing Front = new("Points forward", 0f);
    public static readonly CellFacing Left = new("Points left", -System.MathF.PI / 2f);
    public static readonly CellFacing Back = new("Points back", System.MathF.PI);
    public static readonly CellFacing Right = new("Points right", System.MathF.PI / 2f);
}

public sealed class M12sAct1Rolls : RollsDefinition<M12sAct1Rolls>
{
    public static readonly Roll<bool> ArmWest = Roll.Bool().Ui("The arm reaches west, so Ravenous Reach cleaves east (else the reverse)");

    public static readonly Roll<bool> SupportsSpread = Roll.Bool().Ui("Supports get Bursting Grotesquerie (spread) and a DPS gets Shared (else the reverse)");

    public static readonly Roll<int> StackOn = Roll.OneOf(0, 1, 2, 3).Ui("Shared Grotesquerie on that role's player number");

    public static readonly Roll<IReadOnlyList<CellFacing>> Cells = Roll.Repeat(8, Roll.AnyOf<CellFacing>());

    public static readonly Roll<bool> FusionOnRegen = Roll.Bool().Ui("Fourth-wall Fusion marks the regen healer (else the shield healer)");
}

public static class M12sAct1RollsExtensions
{
    extension(Rolls<M12sAct1Rolls> rolls)
    {
        public float Side => rolls.Get(ArmWest) ? -1f : 1f;
        public bool SupportsSpread => rolls.Get(SupportsSpread);
        public int StackOn => rolls.Get(StackOn);
        public float CellOffset(int slot) => rolls.Get(Cells)[slot].Offset;
        public bool FusionOnRegen => rolls.Get(FusionOnRegen);
    }
}
