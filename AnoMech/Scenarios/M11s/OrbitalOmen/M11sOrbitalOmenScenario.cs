using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s.OrbitalOmen;

// Orbital Omen with Fire and Fury: four portals on the east edge and four on the north fire 10-wide
// lines across the arena, a row and a column at a time, 1.5 s apart in the order they appeared.
// Half a second after the first pair, Fire and Fury cleaves the Tyrant's front and back (90° each);
// he faces north. Positions and timings from FFLogs tfgDFL4vWjhm7GwV fight 5.
public sealed class M11sOrbitalOmenScenario : IScenario<M11sOrbitalOmenRolls>
{
    public string Name => "Orbital Omen and Fire and Fury";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sOrbitalOmenAi()];

    public const float OmenCastAt = 0.3f;
    public const float FuryCastAt = 10.0f;
    public static readonly float[] SetLands = [14.46f, 15.97f, 17.49f, 18.96f];
    public const float FuryLands = 14.99f;
    public const float HalfWidth = 5f;

    private const float LineCast = 6.0f;
    private const float FuryCast = 5.0f;
    private const float CastShortfall = 0.3f;
    private const float PortalDistance = 25f;

    private SimWorld world = null!;
    private Rolls<M11sOrbitalOmenRolls> rolls = null!;
    private SimEnemy? tyrant;

    public void Run(SimWorld worldParam, Rolls<M11sOrbitalOmenRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sOrbitalOmenRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(OmenCastAt, () => tyrant?.Cast(ActionId.OrbitalOmenBoss, animationLock: 1.1f));
        for (var set = 0; set < SetLands.Length; set++)
        {
            var row = rolls.RowZ(set);
            var column = rolls.ColumnX(set);
            world.Events.Add(SetLands[set] - LineCast + CastShortfall, () =>
            {
                tyrant?.CastFromHelper(M11sActions.OrbitalOmen, at: new Placement(new Vector3(PortalDistance, 0f, row), -MathF.PI / 2f));
                tyrant?.CastFromHelper(M11sActions.OrbitalOmen, at: new Placement(new Vector3(column, 0f, -PortalDistance), 0f));
            });
        }
        world.Events.Add(FuryCastAt, () => tyrant?.Cast(ActionId.FireAndFuryBoss, animationLock: 1.1f));
        world.Events.Add(FuryLands - FuryCast + CastShortfall, () =>
        {
            tyrant?.CastFromHelper(M11sActions.FireAndFuryFront, at: new Placement(Vector3.Zero, MathF.PI));
            tyrant?.CastFromHelper(M11sActions.FireAndFuryBack, at: new Placement(Vector3.Zero, 0f));
        });
    }
}
