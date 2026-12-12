using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.ElectropeTransplant;

// M4S Electrope Transplant: twice, Fulminous Field fires eight cones from the centre seven times,
// each volley turned half a gap from the last. On the fifth volley Conduction Point marks one role
// group, so everyone is spread; on the sixth Forked Fissures runs a shared line from the centre
// through each marked player, who must have an unmarked partner in front of them.
public sealed class M4sElectropeTransplantScenario : IScenario<M4sElectropeTransplantRolls>
{
    public string Name => "Electrope Transplant";
    public IPhase Phase => M4sZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sElectropeTransplantAi()];

    public const float TransplantAt = 2.00f;
    public static readonly float[][] Volleys =
    [
        [13.25f, 16.31f, 19.33f, 22.36f, 25.38f, 28.41f, 31.43f],
        [39.44f, 42.50f, 45.53f, 48.55f, 51.58f, 54.60f, 57.63f],
    ];
    public const int ConductionVolley = 4;
    public const int FissuresVolley = 5;
    public const int Cones = 8;
    public const float FieldCast = 3f;

    private const float CastShortfall = 0.3f;

    private SimWorld world = null!;
    private Rolls<M4sElectropeTransplantRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sElectropeTransplantRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sElectropeTransplantRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => witch = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.WickedThunder,
            NameId: BNpcNameId.WickedThunder,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Placement: new Placement(Vector3.Zero, 0f))));
        world.Events.Add(TransplantAt, () => witch?.Cast(ActionId.ElectropeTransplant, animationLock: 1.1f));
        for (var r = 0; r < Volleys.Length; r++)
        {
            var round = r;
            world.Events.Add(Volleys[r][0] - FieldCast + CastShortfall, () => Field(M4sActions.FulminousField, 0));
            for (var v = 1; v < Volleys[r].Length; v++)
            {
                var volley = v;
                world.Events.Add(Volleys[r][v], () => Field(M4sActions.FulminousFieldRest, volley));
                if (v == ConductionVolley)
                    world.Events.Add(Volleys[r][v], () => Conduction(round));
                if (v == FissuresVolley)
                    world.Events.Add(Volleys[r][v], () => Fissures(round));
            }
        }
    }

    // UNVERIFIED: the turn alternates every volley; the logged helper facings are ambiguous.
    public static float ConeOffset(int volley) => volley % 2 == 0 ? 0f : MathF.PI / Cones;

    public void OnActionResolved(ActionResolved resolved)
    {
        if (resolved.Action != M4sActions.ForkedFissures) return;
        var hits = resolved.Hits.OrderBy(h => h.Position.Length()).ToList();
        if (hits.Count == 1)
            hits[0].Die(resolved.Action.ActionId, "Forked Fissures is shared: nobody stood in its line with the marked player");
        else if (hits.FirstOrDefault() is { } front && front.HasStatus(StatusId.MagicVulnerabilityUp))
            front.Die(resolved.Action.ActionId, "Forked Fissures hits the first player in its line hardest: the partner stands in front of the marked player");
    }

    private void Field(EnemyAction action, int volley)
    {
        for (var c = 0; c < Cones; c++)
            witch?.CastFromHelper(action, at: new Placement(Vector3.Zero, ConeOffset(volley) + c * MathF.Tau / Cones));
    }

    private void Conduction(int round)
    {
        foreach (var role in rolls.Conduction(round).Roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                witch?.CastFromHelper(M4sActions.ConductionPoint, target, at: target.Placement());
    }

    private void Fissures(int round)
    {
        foreach (var role in rolls.Conduction(round).Roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                witch?.CastFromHelper(M4sActions.ForkedFissures, at: new Placement(Vector3.Zero, 0f).Face(target.Position));
    }
}
