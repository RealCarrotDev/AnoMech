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

// Mortal Slayer: four orbs on each side of Lindwurm, two at a time, each striking the player nearest
// it on its side. Green orbs are for non-tanks, one each; the two purple orbs are tank busters.
public sealed class M12sMortalSlayerScenario : IScenario<M12sMortalSlayerRolls>
{
    public string Name => "Mortal Slayer";
    public IPhase Phase => M12sZone.Lindwurm;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sMortalSlayerAi()];

    public static readonly float[] Waves = [14.05f, 17.08f, 20.05f, 23.08f];

    // UNVERIFIED: where the orbs hang; roughly level with the boss's hands on each side.
    public static Vector3 OrbAt(float side) => new(14f * side, 0f, -30f);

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
            var pair = new[] { rolls.Order[2 * wave], rolls.Order[2 * wave + 1] };
            world.Events.Add(Waves[wave], () => Strike(pair));
        }
    }

    private void Strike(SlayerOrb[] pair)
    {
        var alive = Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
        foreach (var side in pair.GroupBy(rolls.SideOf))
        {
            var orbAt = OrbAt(side.Key);
            var nearest = alive.Where(m => MathF.Sign(m.Position.X) == MathF.Sign(side.Key))
                .OrderBy(m => Vector3.DistanceSquared(m.Position, orbAt))
                .ToList();
            foreach (var (orb, target) in side.Zip(nearest))
                lindwurm?.CastFromHelper(orb.Purple ? M12sActions.MortalSlayerPurple : M12sActions.MortalSlayerGreen, target, at: target.Placement());
        }
    }
}
