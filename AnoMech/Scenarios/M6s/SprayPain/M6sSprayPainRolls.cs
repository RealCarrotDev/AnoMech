using System.Collections.Generic;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M6s.SprayPain.M6sSprayPainRolls;

namespace AnoMech.Scenarios.M6s.SprayPain;

// There are four cactus layouts; only the one seen in logs is here. UNVERIFIED: the other three.
public sealed class M6sSprayPainRolls : RollsDefinition<M6sSprayPainRolls>
{
    public static readonly Roll<PartyRole> HeatingTank = Roll.OneOf(PartyRole.MainTank, PartyRole.OffTank).Ui("Short Heating Up on");

    public static readonly Roll<IReadOnlyList<PartyRole>> DpsOrder = Roll.Shuffle(
        PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps);
}

public static class M6sSprayPainRollsExtensions
{
    extension(Rolls<M6sSprayPainRolls> rolls)
    {
        public PartyRole HeatingTank => rolls.Get(HeatingTank);

        // The first DPS in the shuffle has the short Heating Up, the second Burning Up.
        public PartyRole HeatingDps => rolls.Get(DpsOrder)[0];
        public PartyRole BurningDps => rolls.Get(DpsOrder)[1];
    }
}
