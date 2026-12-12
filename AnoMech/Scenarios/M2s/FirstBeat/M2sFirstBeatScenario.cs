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
using AnoMech.Scenarios.M2s.StageCombo;
using static AnoMech.Scenarios.M2s.M2sConstants;

namespace AnoMech.Scenarios.M2s.FirstBeat;

// M2S Honey B. Live: 1st Beat. Everything pink adds a heart and the fourth makes a Drone: a Stage
// Combo, eleven Fracture towers in six waves (an unsoaked one hits everyone), Loveseeker's point-blank
// circle, a Heartsick stack that shares four hearts among those in it, and a second Stage Combo
// before the Finale clears the gauge. The floating Sweethearts are left out.
public sealed class M2sFirstBeatScenario : IScenario<M2sFirstBeatRolls>
{
    public string Name => "Honey B. Live: 1st Beat";
    public IPhase Phase => M2sZone.HoneyBLovely;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M2sFirstBeatAi()];

    public const float HeartsAt = 10.27f;
    public const float FirstComboAt = 13.12f;
    public static readonly float[] TowerWavesAt = [35.90f, 39.87f, 43.89f, 47.87f, 51.88f, 55.89f];
    public const float TowerResolvesAfter = 8.0f;
    public const float LoveseekerAt = 63.95f;
    public const float LoveseekerResolvesAfter = 4.0f;
    public const float HeartsickMarkedAt = 82.20f;
    public const float HeartsickAt = 89.23f;
    public const float SecondComboAt = 94.53f;
    private const float FinaleAt = 113.17f;

    public static readonly Vector2[][] TowerWaves =
    [
        [new(-5f, -5f)],
        [new(5f, 10f), new(-15f, 5f)],
        [new(-15f, -5f), new(5f, -10f)],
        [new(-5f, -10f), new(10f, 0f)],
        [new(0f, 10f), new(-10f, 10f)],
        [new(-10f, 0f), new(5f, -15f)],
    ];

    private SimWorld world = null!;
    private Rolls<M2sFirstBeatRolls> rolls = null!;
    private SimEnemy? honey;

    public void Run(SimWorld worldParam, Rolls<M2sFirstBeatRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M2sFirstBeatRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnHoney);
        world.Events.Add(2.00f, () => honey?.Cast(ActionId.HoneyBLiveFirstBeat, animationLock: 1.1f));
        world.Events.Add(HeartsAt - 1.0f, () => honey?.CastFromHelper(M2sActions.BeatRaidwide));
        world.Events.Add(HeartsAt, GiveStartingHearts);
        M2sStageComboScenario.Schedule(world, () => honey, rolls.FirstCombo, FirstComboAt);
        world.Events.Add(29.70f, () => honey?.Cast(ActionId.LoveMeTender, animationLock: 1.1f));
        for (var wave = 0; wave < TowerWaves.Length; wave++)
            foreach (var tower in Towers(rolls.TowersMirrored, wave))
                world.Events.Add(TowerWavesAt[wave], () => honey?.CastFromHelper(M2sActions.Fracture, at: new Placement(tower, 0f)));
        world.Events.Add(LoveseekerAt, () => honey?.Cast(ActionId.Loveseeker, animationLock: 1.1f));
        world.Events.Add(LoveseekerAt, () => honey?.CastFromHelper(M2sActions.LoveseekerCircle));
        world.Events.Add(77.09f, () => honey?.Cast(ActionId.LoveMeTender, animationLock: 1.1f));
        world.Events.Add(HeartsickMarkedAt, () => HeartsickTarget(world, rolls.HeartsickPick)?.AttachLockonVfx(LockonId.Heartsick));
        world.Events.Add(HeartsickAt - 1.0f, Heartsick);
        M2sStageComboScenario.Schedule(world, () => honey, rolls.SecondCombo, SecondComboAt);
        world.Events.Add(FinaleAt, () => honey?.Cast(ActionId.HoneyBFinale, animationLock: 1.1f));
        world.Events.Add(FinaleAt + 5.0f, () => world.Party.ActiveMembers().ToList().ForEach(M2sHearts.Clear));
    }

    public void OnActionResolved(ActionResolved resolved)
        => Core.Game.Towers.ResolveTower(world, resolved, ActionId.Fracture, M2sActions.FractureBigBurst, minSoakers: 1);

    public static IEnumerable<Vector3> Towers(bool mirrored, int wave)
        => TowerWaves[wave].Select(t => new Vector3(mirrored ? -t.X : t.X, 0f, t.Y));

    // Read when the marker goes out; anyone already on three hearts is passed over.
    public static SimCharacter? HeartsickTarget(SimWorld world, int pick)
    {
        var eligible = world.Party.ActiveMembers()
            .Where(m => m.IsAlive() && M2sHearts.Of(m) <= 2)
            .OrderBy(m => (m as ISimPartyMember)?.Role)
            .ToList();
        return eligible.Count == 0 ? null : eligible[pick % eligible.Count];
    }

    private void SpawnHoney()
    {
        honey = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.HoneyBLovely,
            NameId: BNpcNameId.HoneyBLovely,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI)));
    }

    private void GiveStartingHearts()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
            if (world.Party.Get(role) is { } member && member.IsAlive())
                M2sHearts.Set(member, rolls.StartingHearts[(int)role]);
    }

    private void Heartsick()
    {
        if (HeartsickTarget(world, rolls.HeartsickPick) is { } target)
            honey?.CastFromHelper(M2sActions.Heartsick, target, at: target.Placement());
    }
}
