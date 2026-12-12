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
using static AnoMech.Scenarios.M7s.M7sConstants;

namespace AnoMech.Scenarios.M7s.Stoneringer;

// Stoneringer draws a weapon whose Brutish Swing is a circle or a donut; Smash Here / Smash There
// follows with a tank share on the player nearest to, or furthest from, the boss.
public sealed class M7sStoneringerScenario : IScenario<M7sStoneringerRolls>
{
    public string Name => "Stoneringer and Smash Here / There";
    public IPhase Phase => M7sZone.BruteAbombinator;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M7sStoneringerAi()];

    public const float SwingLands = 13.82f;
    public const float SmashLands = 14.98f;

    private SimWorld world = null!;
    private Rolls<M7sStoneringerRolls> rolls = null!;
    private SimEnemy? brute;

    public void Run(SimWorld worldParam, Rolls<M7sStoneringerRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M7sStoneringerRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnBrute);
        world.Events.Add(2.00f, () => brute?.Cast(rolls.WeaponKind.Draw, animationLock: 1.1f));
        world.Events.Add(9.85f, () => brute?.Cast(rolls.SmashKind.BossCast, animationLock: 1.1f));
        world.Events.Add(9.85f, () => brute?.CastFromHelper(rolls.WeaponKind.Swing, at: new Placement(Vector3.Zero, MathF.PI)));
        world.Events.Add(13.07f, () => brute?.Cast(rolls.WeaponKind.SwingVisual));
        world.Events.Add(SmashLands, BrutalSmash);
    }

    private void SpawnBrute()
    {
        brute = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteAbombinator,
            NameId: BNpcNameId.BruteAbombinator,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private void BrutalSmash()
    {
        var byDistance = Enum.GetValues<PartyRole>()
            .Select(world.Party.Get)
            .OfType<SimCharacter>()
            .Where(m => m.IsAlive())
            .OrderBy(m => m.Position.LengthSquared())
            .ToList();
        if (byDistance.Count == 0) return;
        var target = rolls.SmashKind.Nearest ? byDistance[0] : byDistance[^1];
        brute?.CastFromHelper(M7sActions.BrutalSmash, target, at: target.Placement());
    }
}
