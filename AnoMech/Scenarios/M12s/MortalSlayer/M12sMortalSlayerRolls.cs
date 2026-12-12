using System.Collections.Generic;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M12s.MortalSlayer.M12sMortalSlayerRolls;

namespace AnoMech.Scenarios.M12s.MortalSlayer;

public sealed record SlayerOrb(string Label, bool DarkSide, bool Purple) : IRollValue
{
    public static readonly SlayerOrb DarkPurple = new("Purple", true, true);
    public static readonly SlayerOrb DarkGreen = new("Green (purple side)", true, false);
    public static readonly SlayerOrb LightGreen = new("Green (other side)", false, false);

    public override string ToString() => Label;
}

// Four orbs a side, two of them purple and always on the same side; they come two at a time in a random order.
public sealed class M12sMortalSlayerRolls : RollsDefinition<M12sMortalSlayerRolls>
{
    public static readonly Roll<bool> DarkOnLeft = Roll.Bool().Ui("Purple orbs on the left");

    public static readonly Roll<IReadOnlyList<SlayerOrb>> Order = Roll.Shuffle(
        SlayerOrb.DarkPurple, SlayerOrb.DarkPurple, SlayerOrb.DarkGreen, SlayerOrb.DarkGreen,
        SlayerOrb.LightGreen, SlayerOrb.LightGreen, SlayerOrb.LightGreen, SlayerOrb.LightGreen);
}

public static class M12sMortalSlayerRollsExtensions
{
    extension(Rolls<M12sMortalSlayerRolls> rolls)
    {
        public IReadOnlyList<SlayerOrb> Order => rolls.Get(Order);

        // -1 for the left (west) side, +1 for the right.
        public float SideOf(SlayerOrb orb) => orb.DarkSide == rolls.Get(DarkOnLeft) ? -1f : 1f;
    }
}
