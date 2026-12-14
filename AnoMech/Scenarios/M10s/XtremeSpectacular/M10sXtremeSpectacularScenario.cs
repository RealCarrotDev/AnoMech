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
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s.XtremeSpectacular;

// Xtreme Spectacular: Red Hot and Deep Blue stand either side of the middle and call in the Xtremes,
// who surf a 30-wide proximity line east to west across the middle of the arena (7.4 s cast), then
// six quick raidwides and a last, bigger one; the brothers end it with Epic Brotherhood. Timings and
// boss spots from a logged pull, the line from VBM (50 long, 15 either side) and the guides.
// UNVERIFIED: where the Xtremes start the line (here the west wall), and that anyone within 10 of its
// centre line dies of the proximity damage.
public sealed class M10sXtremeSpectacularScenario : IScenario<M10sXtremeSpectacularRolls>
{
    public string Name => "Xtreme Spectacular";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sXtremeSpectacularAi()];

    public const float BossCastAt = 1.0f;
    public const float LineCastAt = 4.24f;
    public const float LineLands = 11.59f;
    public static readonly float[] Repeats = [12.70f, 13.73f, 14.53f, 15.07f, 15.60f, 16.00f];
    public const float FinalLands = 16.40f;
    public const float BrotherhoodAt = 21.57f;
    public const float LethalHalfWidth = 10f;

    private const float LineCast = 7.4f;
    private const float CastShortfall = 0.3f;

    private static readonly EnemyAction Line = new(ActionId.XtremeSpectacularProximity)
    {
        Area = new() { AdjustTargets = Targets.Nobody },
        Effects = [],
    };

    private SimWorld world = null!;
    private SimEnemy? redHot, deepBlue, xtremes;

    public void Run(SimWorld worldParam, Rolls<M10sXtremeSpectacularRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sXtremeSpectacularRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            redHot = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.RedHot, NameId: BNpcNameId.RedHot, Level: Level, Targetable: true,
                Placement: new Placement(new Vector3(5f, 0f, 0f), -MathF.PI / 2f)));
            deepBlue = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.DeepBlue, NameId: BNpcNameId.DeepBlue, Level: Level, Targetable: true,
                Placement: new Placement(new Vector3(-5f, 0f, 0f), -MathF.PI / 2f)));
        });
        world.Events.Add(BossCastAt, () =>
        {
            redHot?.Cast(ActionId.XtremeSpectacularRed, animationLock: 1.1f);
            deepBlue?.Cast(ActionId.XtremeSpectacularBlue, animationLock: 1.1f);
        });
        world.Events.Add(LineCastAt, () =>
        {
            redHot?.SetTargetable(false);
            deepBlue?.SetTargetable(false);
            xtremes = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.TheXtremes, NameId: BNpcNameId.TheXtremes, Level: Level,
                EnemyList: EnemyListMode.Never,
                Placement: new Placement(new Vector3(-ArenaHalfWidth, 0f, 0f), MathF.PI / 2f)));
        });
        world.Events.Add(LineLands - LineCast + CastShortfall, () => xtremes?.Cast(Line));
        world.Events.Add(LineLands, () =>
        {
            foreach (var member in Alive().Where(m => MathF.Abs(m.Position.Z) <= LethalHalfWidth))
                member.Die(ActionId.XtremeSpectacularProximity, "the Xtremes' line runs east to west through the middle and hurts more the closer you are: get to the north or south edge");
        });
        foreach (var t in Repeats)
            world.Events.Add(t, () => xtremes?.Cast(ActionId.XtremeSpectacularRepeat));
        world.Events.Add(FinalLands, () => xtremes?.Cast(ActionId.XtremeSpectacularFinal));
        world.Events.Add(FinalLands + 1f, () =>
        {
            xtremes?.Despawn();
            redHot?.SetTargetable(true);
            deepBlue?.SetTargetable(true);
        });
        world.Events.Add(BrotherhoodAt, () =>
        {
            redHot?.Cast(ActionId.EpicBrotherhoodRed, deepBlue);
            deepBlue?.Cast(ActionId.EpicBrotherhoodBlue, redHot);
        });
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
