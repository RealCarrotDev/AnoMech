using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Scenarios.M11s.AssaultEvolved;
using static AnoMech.Scenarios.M11s.AssaultApex.M11sAssaultApexRolls;

namespace AnoMech.Scenarios.M11s.AssaultApex;

// Six weapons in two triples. The landing spots are taken from one logged pull (bearings 150, 60, 275,
// 187, 91 and 0 at radius 12, 12, 9, 12, 10.6 and 12), always finishing north.
// UNVERIFIED: the clockwise layout is the logged one mirrored.
public sealed class M11sAssaultApexRolls : RollsDefinition<M11sAssaultApexRolls>
{
    public static readonly Roll<IReadOnlyList<TrophyWeapon>> FirstThree = Roll.Shuffle(TrophyWeapon.Axe, TrophyWeapon.Scythe, TrophyWeapon.Sword);
    public static readonly Roll<IReadOnlyList<TrophyWeapon>> LastThree = Roll.Shuffle(TrophyWeapon.Axe, TrophyWeapon.Scythe, TrophyWeapon.Sword);
    public static readonly Roll<bool> Clockwise = Roll.OneOf(false, true).Ui("Turns clockwise");
    public static readonly Roll<PartyRole> AxeStackOn = Roll.OneOf(PartyRole.ShieldHealer, PartyRole.RegenHealer).Ui("Axe stack on");
}

public static class M11sAssaultApexRollsExtensions
{
    private static readonly float[] Bearings = [150f, 60f, 275f, 187f, 91f, 0f];
    private static readonly float[] Radii = [12f, 12f, 9f, 12.2f, 10.6f, 12f];

    extension(Rolls<M11sAssaultApexRolls> rolls)
    {
        public IReadOnlyList<TrophyWeapon> Order => rolls.Get(FirstThree).Concat(rolls.Get(LastThree)).ToList();
        public PartyRole AxeStackOn => rolls.Get(AxeStackOn);

        public Vector3 Landing(int step)
        {
            var degrees = rolls.Get(Clockwise) ? -Bearings[step] : Bearings[step];
            var bearing = degrees * MathF.PI / 180f;
            return new Vector3(MathF.Sin(bearing), 0f, -MathF.Cos(bearing)) * Radii[step];
        }

        public Vector3 DashDirection(int step) =>
            Vector3.Normalize(rolls.Landing(step) - (step == 0 ? Vector3.Zero : rolls.Landing(step - 1)));
    }
}
