using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s.DanceOfDomination;

// Dance of Domination Trophy: six raidwides, then six 10-wide lines across the arena (three parallel,
// one perpendicular at a side, both diagonals) together with four partner stacks.
public sealed class M11sDanceOfDominationScenario : IScenario<M11sDanceOfDominationRolls>
{
    public string Name => "Dance of Domination";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sDanceOfDominationAi()];

    public const float FirstRaidwide = 9.61f;
    public const float LastRaidwide = 13.71f;
    public const float StacksLand = 18.61f;
    public const float LinesLand = 18.88f;
    public const float LineHalfLength = 30f;

    private static readonly (Vector2 Centre, float Facing)[] LoggedLines =
    [
        (new(0f, -15f), 0f), (new(0f, 15f), 0f), (new(0f, 0f), 0f),
        (new(-15f, 0f), MathF.PI / 2f), (new(0f, 0f), 3f * MathF.PI / 4f), (new(0f, 0f), MathF.PI / 4f),
    ];

    public static Vector2 Turn(Vector2 v, int quarterTurns)
    {
        for (var i = 0; i < quarterTurns; i++)
            v = new Vector2(-v.Y, v.X);
        return v;
    }

    public static IEnumerable<(Vector2 Centre, Vector2 Direction)> Lines(int quarterTurns) =>
        LoggedLines.Select(l => (Turn(l.Centre, quarterTurns), Turn(new Vector2(MathF.Cos(l.Facing), MathF.Sin(l.Facing)), quarterTurns)));

    public static PartyRole[] StackTargets(bool supports) => supports
        ? [PartyRole.MainTank, PartyRole.OffTank, PartyRole.ShieldHealer, PartyRole.RegenHealer]
        : [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];

    private SimWorld world = null!;
    private SimEnemy? tyrant;

    public void Run(SimWorld worldParam, Rolls<M11sDanceOfDominationRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sDanceOfDominationRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(1.00f, () => tyrant?.Cast(ActionId.DanceOfDominationTrophy, animationLock: 1.1f));
        world.Events.Add(FirstRaidwide - 0.2f, () =>
        {
            tyrant?.Cast(ActionId.DanceOfDominationBoss, animationLock: 0.6f);
            tyrant?.CastFromHelper(M11sActions.DanceOfDominationFirst, at: new Placement(Vector3.Zero, 0f));
        });
        for (var i = 1; i <= 5; i++)
            world.Events.Add(FirstRaidwide + 0.58f * i, () => tyrant?.CastFromHelper(M11sActions.DanceOfDominationRepeat, at: new Placement(Vector3.Zero, 0f)));
        world.Events.Add(LastRaidwide, () => tyrant?.CastFromHelper(M11sActions.DanceOfDominationLast, at: new Placement(Vector3.Zero, 0f)));

        world.Events.Add(StacksLand - 4.7f, () =>
        {
            foreach (var target in StackTargets(rolls.StacksOnSupports).Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()))
                tyrant?.CastFromHelper(M11sActions.EyeOfTheHurricane, target, at: target.Placement());
        });
        world.Events.Add(LinesLand - 4.7f, () =>
        {
            foreach (var (centre, direction) in Lines(rolls.QuarterTurns))
            {
                var start = centre - direction * LineHalfLength;
                tyrant?.CastFromHelper(M11sActions.HurricaneExplosion,
                    at: new Placement(new Vector3(start.X, 0f, start.Y), MathF.Atan2(direction.X, direction.Y)));
            }
        });
    }
}
