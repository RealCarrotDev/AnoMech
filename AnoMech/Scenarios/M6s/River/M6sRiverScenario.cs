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
using static AnoMech.Scenarios.M6s.M6sConstants;

namespace AnoMech.Scenarios.M6s.River;

// M6S riverscape, Double Style: Taste of Fire puts a four-player stack on each healer, which has to
// be taken in the water; Taste of Thunder a six-yalm spread on everyone, which has to be taken on dry
// land or a bridge. The river has no drawing here (retail paints it), and the Sweet Shot arrows that
// come with the cast are left out.
// UNVERIFIED: that the wrong footing kills outright; retail gives a resistance up or down.
public sealed class M6sRiverScenario : IScenario<M6sRiverRolls>
{
    public string Name => "River: Taste of Fire or Thunder";
    public IPhase Phase => M6sZone.SugarRiot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M6sRiverAi()];

    public const float SugarscapeAt = 1.00f;
    public const float DoubleStyleAt = 16.10f;
    public const float TasteLands = 26.30f;

    private SimWorld world = null!;
    private Rolls<M6sRiverRolls> rolls = null!;
    private SimEnemy? riot;

    public void Run(SimWorld worldParam, Rolls<M6sRiverRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M6sRiverRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => riot = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.SugarRiot,
            NameId: BNpcNameId.SugarRiot,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(SugarscapeAt, () => riot?.Cast(ActionId.SugarscapeRiver, animationLock: 1.1f));
        world.Events.Add(DoubleStyleAt, () => riot?.Cast(rolls.Fire ? ActionId.DoubleStyleFire : ActionId.DoubleStyleLightning, animationLock: 1.1f));
        world.Events.Add(TasteLands, Taste);
    }

    private void Taste()
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        if (rolls.Fire)
        {
            foreach (var role in new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer })
                if (world.Party.Get(role) is { } healer && healer.IsAlive())
                    riot?.CastFromHelper(M6sActions.TasteOfFire, healer);
            foreach (var member in living.Where(m => !M6sRiver.InWater(m.Position)))
                member.Die(ActionId.TasteOfFire, "Taste of Fire: only the water's fire resistance lets you live through it");
        }
        else
        {
            foreach (var member in living)
                riot?.CastFromHelper(M6sActions.TasteOfThunder, member);
            foreach (var member in living.Where(m => M6sRiver.InWater(m.Position)))
                member.Die(ActionId.TasteOfThunder, "Taste of Thunder: the water conducts it; spread on dry land or a bridge");
        }
    }
}
