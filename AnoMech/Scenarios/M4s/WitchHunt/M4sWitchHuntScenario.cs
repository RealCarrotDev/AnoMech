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
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.WitchHunt;

// Widening / Narrowing Witch Hunt: four untelegraphed hits alternating Lightning Vortex (point-blank)
// and Thundering (donut), each followed by a Witch Hunt on the two players closest to, or furthest
// from, the boss.
public sealed class M4sWitchHuntScenario : IScenario<M4sWitchHuntRolls>
{
    public string Name => "Widening / Narrowing Witch Hunt";
    public IPhase Phase => M4sZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sWitchHuntAi()];

    public static readonly float[] StepLands = [17.05f, 20.62f, 24.19f, 27.76f];
    public const float BaitAfter = 0.09f;

    private SimWorld world = null!;
    private Rolls<M4sWitchHuntRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sWitchHuntRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sWitchHuntRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnWitch);
        world.Events.Add(2.00f, () => witch?.Cast(rolls.HuntKind.BossCast, animationLock: 1.1f));
        for (var step = 0; step < StepLands.Length; step++)
        {
            var s = step;
            world.Events.Add(StepLands[s] - 1f, () => InOrOut(rolls.IsOut(s)));
            world.Events.Add(StepLands[s] + BaitAfter, () => Bait(rolls.IsClose(s)));
        }
    }

    private void SpawnWitch()
    {
        witch = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.WickedThunder,
            NameId: BNpcNameId.WickedThunder,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, 0f)));
    }

    private void InOrOut(bool vortex)
    {
        witch?.Cast(vortex ? ActionId.LightningVortexCast : ActionId.ThunderingCast);
        witch?.CastFromHelper(vortex ? M4sActions.LightningVortex : M4sActions.Thundering, at: new Placement(Vector3.Zero, 0f));
    }

    private void Bait(bool close)
    {
        var alive = Enum.GetValues<PartyRole>()
            .Select(world.Party.Get)
            .OfType<SimCharacter>()
            .Where(m => m.IsAlive())
            .OrderBy(m => m.Position.LengthSquared())
            .ToList();
        var baiters = close ? alive.Take(2) : alive.AsEnumerable().Reverse().Take(2);
        foreach (var target in baiters.ToList())
            witch?.CastFromHelper(M4sActions.WitchHuntBait, target, at: target.Placement());
    }
}
