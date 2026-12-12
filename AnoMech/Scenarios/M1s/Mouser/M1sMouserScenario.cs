using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M1s.M1sConstants;
using Actions = AnoMech.Scenarios.M1s.M1sActions;

namespace AnoMech.Scenarios.M1s.Mouser;

// M1S Mouser through Grimalkin Gale: Black Cat telegraphs ten waves of tile hits and then lands them
// in the same order, a tile hit twice breaking under whoever stands on it, and the middle rows
// rebuilding at once. Copy Cat then takes four of one role group in turn with Elevate and
// Eviscerate: a smash where they stand or an uppercut a tile's length forward, a plus over the
// target's row and column, and an Impact that cracks the tile they end on, or breaks it if it
// already was. Shockwave knocks everyone out from the centre as the tiles by two opposite corners
// rebuild first, and Grimalkin Gale spreads.
public sealed class M1sMouserScenario : IScenario<M1sMouserRolls>
{
    public string Name => "Mouser";
    public IPhase Phase => M1sZone.BlackCat;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M1sMouserAi()];

    public static readonly float[] TelegraphAt = [2.05f, 3.11f, 4.09f, 5.12f, 6.09f, 7.12f, 8.10f, 9.12f, 10.10f, 11.12f];
    public static readonly float[] HitAt = [13.44f, 14.46f, 15.44f, 16.47f, 17.45f, 18.48f, 19.46f, 20.48f, 21.46f, 22.44f];
    public static readonly float[] EviscerateAt = [37.24f, 48.38f, 59.55f, 70.73f];
    public const float ShockwaveAt = 95.89f;
    public const float GrimalkinGaleAt = 101.72f;

    private const float CloneSlipsBehind = 7.5f;
    private const float EviscerateHits = 7.97f;
    private const float CloneShockwaveAfter = 8.82f;
    private const float LaunchImpactAfterShockwave = 2.81f;
    private const float SmashImpactAfterShockwave = 0.57f;
    // UNVERIFIED: how long a broken middle tile takes to rebuild during Mouser, and the rebuilds at Shockwave.
    private const float MouserQuickRebuild = 1f;
    private const float CornersSolidAt = 97.89f;
    private const float ArenaSolidAt = 108f;

    private SimWorld world = null!;
    private Rolls<M1sMouserRolls> rolls = null!;
    private TiledArena arena = null!;
    private SimEnemy? blackCat, copyCat;

    public void Run(SimWorld worldParam, Rolls<M1sMouserRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        arena = new TiledArena(Floor);
        world.EnforceArenaBoundary(arena, "Fell through a broken tile or off the arena");
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M1sMouserRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, SpawnBlackCat);
        world.Events.Add(2.00f, () => blackCat?.Cast(ActionId.Mouser, animationLock: 1.1f));
        ScheduleMouserWaves();
        world.Events.Add(22.98f, () => blackCat?.Cast(ActionId.MouserEnd, animationLock: 1.1f));
        world.Events.Add(30.02f, () => blackCat?.Cast(ActionId.Copycat, animationLock: 1.1f));
        world.Events.Add(33.00f, SpawnCopyCat);
        for (var i = 0; i < EviscerateAt.Length; i++) ScheduleEviscerate(i);
        world.Events.Add(ShockwaveAt, () => blackCat?.Cast(ActionId.Shockwave, animationLock: 1.1f));
        world.Events.Add(ShockwaveAt, StartRebuildingTheArena);
        world.Events.Add(95.93f, () => blackCat?.CastFromHelper(Actions.ShockwaveKnockback, at: new Placement(Vector3.Zero, 0f)));
        world.Events.Add(CornersSolidAt, () => RepairBroken(rolls.FastRebuildTiles));
        world.Events.Add(GrimalkinGaleAt, GrimalkinGale);
        world.Events.Add(ArenaSolidAt, RefreshTheWholeArena);
    }

    public void OnActionResolved(ActionResolved resolved)
    {
        var id = resolved.Action.ActionId;
        if (id is not (ActionId.MouserHit or ActionId.ImpactLaunch or ActionId.ImpactSmash)) return;
        if (Floor.TileAt(resolved.Origin.Position + TileReach) is not { } tile) return;
        DamageTile(tile);
        if (id == ActionId.MouserHit && arena[tile] == TileState.Broken && IsMiddleRow(tile))
            world.Events.Add(MouserQuickRebuild, () => QuickRebuild(tile));
    }

    private void SpawnBlackCat()
    {
        blackCat = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BlackCat,
            NameId: BNpcNameId.BlackCat,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, 0f)));
    }

    private void SpawnCopyCat()
    {
        copyCat = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.CopyCat,
            NameId: BNpcNameId.CopyCat,
            Level: Level,
            EnemyList: EnemyListMode.Never,
            Placement: new Placement(new Vector3(0f, 0f, -15f), 0f)));
    }

    private void ScheduleMouserWaves()
    {
        var waves = rolls.MouserWaves;
        var seen = new HashSet<int>();
        for (var wave = 0; wave < waves.Count; wave++)
        {
            foreach (var tile in waves[wave])
            {
                var telegraph = seen.Add(tile) ? ActionId.MouserFirstTelegraph : ActionId.MouserSecondTelegraph;
                var at = OverTile(tile);
                world.Events.Add(TelegraphAt[wave], () => blackCat?.CastFromHelper(telegraph, at: at));
                world.Events.Add(HitAt[wave], () => blackCat?.CastFromHelper(Actions.MouserHit, at: at));
            }
        }
    }

    private void ScheduleEviscerate(int index)
    {
        var target = rolls.EviscerateTargets[index];
        var variant = rolls.Variants[index];
        var start = EviscerateAt[index];
        world.Events.Add(start, () => Living(target)?.AttachLockonVfx(LockonId.Pawprint));
        world.Events.Add(start, () => SlipBehind(target));
        world.Events.Add(start, () => { if (Living(target) is { } t) copyCat?.Cast(variant.CastActionId, t, animationLock: 1.1f); });
        world.Events.Add(start + CloneSlipsBehind, () => SlipBehind(target));
        world.Events.Add(start + EviscerateHits, () => { if (Living(target) is { } t) copyCat?.Cast(variant.Hit, t); });
        world.Events.Add(start + CloneShockwaveAfter, () => CloneShockwave(target, variant));
    }

    // The tile hits are rectangles reaching forward from the caster: cast from a tile's north edge facing
    // south, they cover that tile.
    private static readonly Vector3 TileReach = new(0f, 0f, 5f);

    private static Placement OverTile(int tile) => new(Floor.Center(tile) - TileReach, 0f);

    private SimCharacter? Living(PartyRole role) => world.Party.Get(role) is { } member && member.IsAlive() ? member : null;

    private void SlipBehind(PartyRole role)
    {
        if (Living(role) is not { } target) return;
        var forward = new Vector3(MathF.Sin(target.Rotation), 0f, MathF.Cos(target.Rotation));
        copyCat?.TeleportTo(new Placement(target.Position - forward * 2f, target.Rotation));
    }

    private void CloneShockwave(PartyRole role, EviscerateVariant variant)
    {
        if (Living(role) is not { } target || Floor.TileAt(target.Position) is not { } tile) return;
        copyCat?.CastFromHelper(Actions.CloneShockwave, at: new Placement(Floor.Center(tile), 0f), originator: target);
        world.Events.Add(variant.Launches ? LaunchImpactAfterShockwave : SmashImpactAfterShockwave,
            () => copyCat?.CastFromHelper(variant.Impact, at: OverTile(tile)));
    }

    private void DamageTile(int tile)
    {
        switch (arena[tile])
        {
            case TileState.Intact:
                arena.Set(tile, TileState.Cracked);
                world.Map.AddEffect(TileEffect.Cracked, (byte)tile);
                break;
            case TileState.Cracked:
                arena.Set(tile, TileState.Broken);
                world.Map.AddEffect(TileEffect.Broken, (byte)tile);
                break;
        }
    }

    private void QuickRebuild(int tile)
    {
        world.Map.AddEffect(TileEffect.QuickRebuild, (byte)tile);
        arena.Set(tile, TileState.Intact);
    }

    private void StartRebuildingTheArena()
    {
        var fast = rolls.FastRebuildTiles;
        for (var tile = 0; tile < Floor.Count; tile++)
            if (arena[tile] == TileState.Broken)
                world.Map.AddEffect(fast.Contains(tile) ? TileEffect.QuickRebuild : TileEffect.Rebuilding, (byte)tile);
    }

    private void RepairBroken(IEnumerable<int> tiles)
    {
        foreach (var tile in tiles)
            if (arena[tile] == TileState.Broken)
                arena.Set(tile, TileState.Intact);
    }

    private void RefreshTheWholeArena()
    {
        for (var tile = 0; tile < Floor.Count; tile++)
        {
            if (arena[tile] == TileState.Cracked) world.Map.AddEffect(TileEffect.Refreshing, (byte)tile);
            arena.Set(tile, TileState.Intact);
        }
    }

    private void GrimalkinGale()
    {
        foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList())
        {
            member.AttachLockonVfx(LockonId.GrimalkinGale);
            blackCat?.CastFromHelper(Actions.GrimalkinGale, member, at: new Placement(member.Position, 0f));
        }
    }
}
