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
// rebuild first, and Grimalkin Gale spreads. The second Mouser adds Splintering Nails or Overshadow
// to each Elevate and Eviscerate.
public class M1sMouserScenario : IScenario<M1sMouserRolls>
{
    private readonly bool second;

    public M1sMouserScenario() : this(false) { }

    protected M1sMouserScenario(bool second) => this.second = second;

    public string Name => second ? "Mouser 2" : "Mouser";

    public MouserTimings Timings => second ? MouserTimings.Second : MouserTimings.First;
    public IPhase Phase => M1sZone.BlackCat;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M1sMouserAi(Timings, second)];

    public static readonly float[] TelegraphAt = [2.05f, 3.11f, 4.09f, 5.12f, 6.09f, 7.12f, 8.10f, 9.12f, 10.10f, 11.12f];
    public static readonly float[] HitAt = [13.44f, 14.46f, 15.44f, 16.47f, 17.45f, 18.48f, 19.46f, 20.48f, 21.46f, 22.44f];

    private const float SpecialCastAfter = 4.10f;
    private const float SplinteringNailsAfter = 8.83f;
    private const float OvershadowAfter = 9.30f;
    private const float CloneSlipsBehind = 7.5f;
    private const float EviscerateHits = 7.97f;
    private const float CloneShockwaveAfter = 8.82f;
    private const float LaunchImpactAfterShockwave = 2.81f;
    private const float SmashImpactAfterShockwave = 0.57f;
    // UNVERIFIED: how long a broken middle tile takes to rebuild during Mouser, and the rebuilds at Shockwave.
    private const float MouserQuickRebuild = 1f;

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
        var timings = Timings;
        for (var i = 0; i < timings.EviscerateAt.Length; i++) ScheduleEviscerate(i);
        if (second)
            for (var i = 0; i < timings.EviscerateAt.Length; i++) ScheduleSpecial(i);
        world.Events.Add(timings.ShockwaveAt, () => blackCat?.Cast(ActionId.Shockwave, animationLock: 1.1f));
        world.Events.Add(timings.ShockwaveAt, StartRebuildingTheArena);
        world.Events.Add(timings.KnockbackAt, () => blackCat?.CastFromHelper(Actions.ShockwaveKnockback, at: new Placement(Vector3.Zero, 0f)));
        world.Events.Add(timings.CornersSolidAt, () => RepairBroken(rolls.FastRebuildTiles));
        world.Events.Add(timings.GrimalkinGaleAt, GrimalkinGale);
        world.Events.Add(timings.ArenaSolidAt, RefreshTheWholeArena);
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
        var start = Timings.EviscerateAt[index];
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

    // Black Cat's own move with each Elevate and Eviscerate of the second Mouser: Splintering Nails cones
    // at a tank, a healer and a DPS, or an Overshadow line stack, none of them the one being launched.
    private void ScheduleSpecial(int index)
    {
        var special = rolls.Specials[index];
        var start = Timings.EviscerateAt[index];
        var launched = rolls.EviscerateTargets[index];
        world.Events.Add(start + SpecialCastAfter, () => blackCat?.Cast(special.CastActionId, animationLock: 1.1f));
        if (special.IsNails)
            world.Events.Add(start + SplinteringNailsAfter, () => SplinteringNails(launched));
        else
            world.Events.Add(start + OvershadowAfter, () => Overshadow(launched));
    }

    private void SplinteringNails(PartyRole launched)
    {
        if (blackCat is null) return;
        foreach (var order in new[] { rolls.TankOrder, rolls.HealerOrder, rolls.DpsOrder })
            if (order.Where(r => r != launched).Select(Living).FirstOrDefault(m => m is not null) is { } target)
                blackCat.CastFromHelper(Actions.SplinteringNailsCone, at: blackCat.Placement().Face(target.Position));
    }

    private void Overshadow(PartyRole launched)
    {
        if (blackCat is null) return;
        if (rolls.OvershadowOrder.Where(r => r != launched).Select(Living).FirstOrDefault(m => m is not null) is { } target)
            blackCat.CastFromHelper(Actions.OvershadowLine, target, at: blackCat.Placement().Face(target.Position));
    }
}

public sealed record MouserTimings(float[] EviscerateAt, float ShockwaveAt)
{
    public static readonly MouserTimings First = new([37.24f, 48.38f, 59.55f, 70.73f], 95.89f);
    public static readonly MouserTimings Second = new([37.27f, 49.50f, 61.74f, 74.26f], 100.62f);

    public float KnockbackAt => ShockwaveAt + 0.04f;
    public float CornersSolidAt => ShockwaveAt + 2.00f;
    public float GrimalkinGaleAt => ShockwaveAt + 5.83f;
    public float ArenaSolidAt => ShockwaveAt + 12.11f;
}

public sealed class M1sMouserTwoScenario() : M1sMouserScenario(true);
