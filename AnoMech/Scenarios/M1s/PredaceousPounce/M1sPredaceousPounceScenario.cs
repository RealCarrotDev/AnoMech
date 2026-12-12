using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M1s.M1sConstants;
using Actions = AnoMech.Scenarios.M1s.M1sActions;

namespace AnoMech.Scenarios.M1s.PredaceousPounce;

// M1S finale: Copy Cat shows six leaps across the arena, then makes them, each a line along its path
// and an 11y circle where it lands, while Black Cat's One-two Paw takes the west half as the last one
// lands and the east half three seconds later.
public sealed class M1sPredaceousPounceScenario : IScenario<M1sPredaceousPounceRolls>
{
    public string Name => "Predaceous Pounce";
    public IPhase Phase => M1sZone.BlackCat;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M1sPredaceousPounceAi()];

    public const float PounceCastAt = 9.73f;
    public const float FirstChargeLands = 13.58f;
    public const float LandingEvery = 1.09f;
    public const float ImpactAfterCharge = 0.49f;
    public const float PawCastAfterPounce = 13.60f;
    public const float FirstCleaveAfterPaw = 6.02f;

    private static readonly uint[] LandingTelegraphs = [0x948B, 0x948D, 0x948F, 0x9491, 0x9493, 0x9AD1];

    private SimWorld world = null!;
    private SimEnemy? blackCat, copyCat;

    public void Run(SimWorld worldParam, Rolls<M1sPredaceousPounceRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        world.EnforceArenaBoundary(new SquareArena(Floor.HalfWidth));
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M1sPredaceousPounceRolls>>)AiStrats[idx]).Run(rolls, world);

        var path = rolls.Path;
        world.Events.Add(0.00f, SpawnBlackCat);
        world.Events.Add(2.00f, () => blackCat?.Cast(ActionId.Copycat, animationLock: 1.1f));
        world.Events.Add(5.00f, SpawnCopyCat);
        world.Events.Add(PounceCastAt, () => copyCat?.Cast(ActionId.PredaceousPounce, animationLock: 1.1f));
        for (var i = 0; i < path.Spots.Length; i++)
        {
            var (from, to) = (i == 0 ? PounceStart : path.Spots[i - 1], path.Spots[i]);
            var line = new Placement(At(from), 0f).Face(At(to));
            var landing = new Placement(At(to), 0f);
            var charge = path.Charges[i];
            var telegraph = LandingTelegraphs[i];
            world.Events.Add(PounceCastAt, () => copyCat?.CastFromHelper(telegraph, at: landing));
            var lands = PounceCastAt + FirstChargeLands + i * LandingEvery;
            if (i == 0)
            {
                world.Events.Add(PounceCastAt, () => copyCat?.CastFromHelper(charge, at: line));
                world.Events.Add(PounceCastAt, () => copyCat?.CastFromHelper(Actions.PredaceousPounceFirstImpact, at: landing));
            }
            else
            {
                world.Events.Add(lands - 1.0f, () => copyCat?.CastFromHelper(charge, at: line));
                world.Events.Add(lands + ImpactAfterCharge - 1.5f, () => copyCat?.CastFromHelper(Actions.PredaceousPounceImpact, at: landing));
            }
            world.Events.Add(lands, () => copyCat?.TeleportTo(new Placement(landing.Position, line.Rotation)));
        }

        var pawAt = PounceCastAt + PawCastAfterPounce;
        world.Events.Add(pawAt, () => blackCat?.Cast(ActionId.OneTwoPawLeftRight, animationLock: 1.1f));
        world.Events.Add(pawAt, () => blackCat?.CastFromHelper(Actions.OneTwoPawLeftFirst));
        world.Events.Add(pawAt, () => blackCat?.CastFromHelper(Actions.OneTwoPawRightSecond));
    }

    public static Vector3 At(Vector2 spot) => new(spot.X, 0f, spot.Y);

    private void SpawnBlackCat()
    {
        blackCat = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BlackCat,
            NameId: BNpcNameId.BlackCat,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private void SpawnCopyCat()
    {
        copyCat = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.CopyCat,
            NameId: BNpcNameId.CopyCat,
            Level: Level,
            EnemyList: EnemyListMode.Never,
            Placement: new Placement(At(PounceStart), 0f)));
    }
}
