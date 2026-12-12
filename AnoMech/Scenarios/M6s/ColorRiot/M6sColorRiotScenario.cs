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

namespace AnoMech.Scenarios.M6s.ColorRiot;

// M6S Color Riot, Sticky Mousse, Color Riot. Color Riot: the raised gun bombs the nearest player and
// the lowered one the farthest, each leaving its colour's tint, so the tanks trade colours the next
// time. Sticky Mousse roots two non-tanks where they stand, then bursts on each as a four-player stack.
// The gap between the casts is shortened from the log's.
public sealed class M6sColorRiotScenario : IScenario<M6sColorRiotRolls>
{
    public string Name => "Color Riot and Sticky Mousse";
    public IPhase Phase => M6sZone.SugarRiot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M6sColorRiotAi()];

    public static readonly float[] RiotAt = [2.00f, 24.15f];
    public const float BombsAfter = 7.08f;
    public const float StickyAt = 12.00f;
    public const float StickyLands = 17.79f;
    public const float BurstLands = 23.75f;

    private SimWorld world = null!;
    private Rolls<M6sColorRiotRolls> rolls = null!;
    private SimEnemy? riot;

    public void Run(SimWorld worldParam, Rolls<M6sColorRiotRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M6sColorRiotRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => riot = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.SugarRiot,
            NameId: BNpcNameId.SugarRiot,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        for (var r = 0; r < RiotAt.Length; r++)
        {
            var iceClose = rolls.IceClose(r);
            world.Events.Add(RiotAt[r], () => riot?.Cast(iceClose ? ActionId.ColorRiotIceClose : ActionId.ColorRiotFireClose, animationLock: 1.1f));
            world.Events.Add(RiotAt[r] + BombsAfter, () => Bombs(iceClose));
        }
        world.Events.Add(StickyAt, () => riot?.Cast(ActionId.StickyMousseVisual, animationLock: 1.1f));
        world.Events.Add(StickyLands, () =>
        {
            for (var i = 0; i < 2; i++)
                if (world.Party.Get(rolls.Sticky(i)) is { } stuck && stuck.IsAlive())
                    riot?.CastFromHelper(M6sActions.StickyMousse, stuck);
        });
        world.Events.Add(BurstLands, () =>
        {
            for (var i = 0; i < 2; i++)
                if (world.Party.Get(rolls.Sticky(i)) is { } stuck && stuck.IsAlive())
                    riot?.CastFromHelper(M6sActions.Burst, at: stuck.Placement());
        });
    }

    private void Bombs(bool iceClose)
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).OrderBy(m => Flat(m.Position)).ToList();
        if (living.Count < 2) return;
        riot?.CastFromHelper(iceClose ? M6sActions.CoolBomb : M6sActions.WarmBomb, living[0]);
        riot?.CastFromHelper(iceClose ? M6sActions.WarmBomb : M6sActions.CoolBomb, living[^1]);
    }

    private static float Flat(Vector3 p) => new Vector2(p.X, p.Z).Length();
}
