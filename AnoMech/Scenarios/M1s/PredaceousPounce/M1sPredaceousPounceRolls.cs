using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M1s.M1sConstants;
using Actions = AnoMech.Scenarios.M1s.M1sActions;

namespace AnoMech.Scenarios.M1s.PredaceousPounce;

public sealed record PouncePath(string Label, Vector2[] Spots, IReadOnlyList<EnemyAction> Charges) : IRollValue
{
    public static readonly PouncePath East = new("First landing east", PouncePathA, Actions.PounceChargesA);
    public static readonly PouncePath Northeast = new("First landing north-east", PouncePathB, Actions.PounceChargesB);
}

// Two paths have been seen.
public sealed class M1sPredaceousPounceRolls : RollsDefinition<M1sPredaceousPounceRolls>
{
    public static readonly Roll<PouncePath> Path = Roll.AnyOf<PouncePath>().Ui("Pounce path");
}

public static class M1sPredaceousPounceRollsExtensions
{
    extension(Rolls<M1sPredaceousPounceRolls> rolls)
    {
        public PouncePath Path => rolls.Get(M1sPredaceousPounceRolls.Path);
    }
}

