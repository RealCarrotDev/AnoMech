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
using static AnoMech.Scenarios.M12s.M12sConstants;

namespace AnoMech.Scenarios.M12s.MortalSlayer;

// Mortal Slayer: four waves of two orbs from beyond the north wall, each taken by the player nearest
// it. Green orbs are for the six non-tanks, one each; the purple wave is a buster for the tanks.
public sealed class M12sMortalSlayerScenario : IScenario<M12sMortalSlayerRolls>
{
    public string Name => "Mortal Slayer";
    public IPhase Phase => M12sZone.Lindwurm;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sMortalSlayerAi()];

    public static readonly float[] Waves = [14.05f, 17.08f, 20.05f, 23.08f];
    public static readonly Vector3[] Orbs = [new(-14f, 0f, -30f), new(14f, 0f, -30f)];

    private SimWorld world = null!;
    private Rolls<M12sMortalSlayerRolls> rolls = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sMortalSlayerRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sMortalSlayerRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Lindwurm,
            NameId: BNpcNameId.Lindwurm,
            Level: Level,
            Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f))));
        world.Events.Add(2.00f, () => lindwurm?.Cast(ActionId.MortalSlayerCast, animationLock: 1.1f));
        for (var wave = 0; wave < Waves.Length; wave++)
        {
            var w = wave;
            world.Events.Add(Waves[w], () => Drop(rolls.IsPurple(w)));
        }
    }

    private void Drop(bool purple)
    {
        var alive = Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
        foreach (var orb in Orbs)
        {
            if (alive.OrderBy(m => Vector3.DistanceSquared(m.Position, orb)).FirstOrDefault() is not { } target) continue;
            lindwurm?.CastFromHelper(purple ? M12sActions.MortalSlayerPurple : M12sActions.MortalSlayerGreen, target, at: target.Placement());
        }
    }
}
