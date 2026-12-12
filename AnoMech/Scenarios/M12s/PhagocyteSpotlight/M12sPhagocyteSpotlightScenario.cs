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

namespace AnoMech.Scenarios.M12s.PhagocyteSpotlight;

// Phagocyte Spotlight: four times, two seconds apart, a puddle starts under every player and lands
// three seconds later.
public sealed class M12sPhagocyteSpotlightScenario : IScenario<M12sPhagocyteSpotlightRolls>
{
    public string Name => "Phagocyte Spotlight";
    public IPhase Phase => M12sZone.Lindwurm;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sPhagocyteSpotlightAi()];

    public static readonly float[] Drops = [6.0f, 8.0f, 10.05f, 12.1f];

    private SimWorld world = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sPhagocyteSpotlightRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sPhagocyteSpotlightRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Lindwurm,
            NameId: BNpcNameId.Lindwurm,
            Level: Level,
            Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f))));
        world.Events.Add(2.00f, () => lindwurm?.Cast(ActionId.GrotesquerieActOne, animationLock: 1.1f));
        foreach (var drop in Drops)
            world.Events.Add(drop, () =>
            {
                foreach (var member in Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList())
                    lindwurm?.CastFromHelper(M12sActions.PhagocyteSpotlight, at: member.Placement());
            });
    }
}
