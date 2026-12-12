using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M11s.M11sConstants;
using static AnoMech.Scenarios.M11s.AssaultEvolved.M11sAssaultEvolvedRolls;

namespace AnoMech.Scenarios.M11s.AssaultEvolved;

public sealed record TrophyWeapon(string Label, uint Dash, EnemyAction Assault) : IRollValue
{
    public static readonly TrophyWeapon Axe = new("Axe", ActionId.AxeDash, M11sActions.AxeAssault);
    public static readonly TrophyWeapon Scythe = new("Scythe", ActionId.ScytheDash, M11sActions.ScytheAssault);
    public static readonly TrophyWeapon Sword = new("Sword", ActionId.SwordDash, M11sActions.SwordAssault);

    public override string ToString() => Label;
}

// The Tyrant lands 120 degrees clockwise from the last spot each time.
public sealed class M11sAssaultEvolvedRolls : RollsDefinition<M11sAssaultEvolvedRolls>
{
    public static readonly Roll<IReadOnlyList<TrophyWeapon>> Order = Roll.Shuffle(TrophyWeapon.Axe, TrophyWeapon.Scythe, TrophyWeapon.Sword);

    // UNVERIFIED: only -15 and 165 have been seen.
    public static readonly Roll<int> FirstLandingDegrees = Roll.OneOf(-15, 45, 105, 165, 225, 285).Ui("First landing (degrees from north)");

    public static readonly Roll<PartyRole> AxeStackOn = Roll.OneOf(PartyRole.ShieldHealer, PartyRole.RegenHealer).Ui("Axe stack on");
}

public static class M11sAssaultEvolvedRollsExtensions
{
    extension(Rolls<M11sAssaultEvolvedRolls> rolls)
    {
        public IReadOnlyList<TrophyWeapon> Order => rolls.Get(Order);
        public PartyRole AxeStackOn => rolls.Get(AxeStackOn);

        public Vector3 Landing(int step)
        {
            var bearing = (rolls.Get(FirstLandingDegrees) + 120 * step) * MathF.PI / 180f;
            return new Vector3(MathF.Sin(bearing), 0f, -MathF.Cos(bearing)) * LandingRadius;
        }

        public Vector3 DashDirection(int step) =>
            Vector3.Normalize(rolls.Landing(step) - (step == 0 ? Vector3.Zero : rolls.Landing(step - 1)));
    }
}
