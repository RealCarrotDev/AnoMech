using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s;

public enum FireFloor
{
    Line,
    Puddle5,
    Puddle6,
    CutbackBlaze,
    Cone,
}

// What M10S shows without hurting anyone: the fire floors Red Hot's hits leave (EObjs that appear
// 1.2 s after the hit, per VBM, and fade at the raidwide that ends the section), the headmarkers,
// and the Xtreme Aether balls the steam bursts from. Each scenario still decides who the fire and
// steam kill.
public sealed class M10sFx(SimWorld world)
{
    public const float FloorShowsAfter = 1.2f;
    private const float FadeOut = 1.0f;
    private const float AetherLingers = 1.0f;

    private uint spawned;
    private readonly List<(FireFloor Kind, Vector3 At, SimEventObject Visual)> floors = [];

    // The floor `kind` leaves, shown FloorShowsAfter from now. Rotation faces the line or cone.
    public void DropFloor(FireFloor kind, Vector3 at, float rotation = 0f) =>
        world.Events.Add(FloorShowsAfter, () => ShowFloor(kind, at, rotation));

    public void DropFloor(FireFloor kind, Vector2 at, float rotation = 0f) => DropFloor(kind, new Vector3(at.X, 0f, at.Y), rotation);

    public void ShowFloor(FireFloor kind, Vector3 at, float rotation)
    {
        var visual = world.SpawnEventObject(new EventObjectSpawnConfig
        {
            EObjId = kind switch
            {
                FireFloor.Line => EObjId.FlameLine,
                FireFloor.Puddle5 => EObjId.FlamePuddle5,
                FireFloor.Puddle6 => EObjId.FlamePuddle6,
                FireFloor.CutbackBlaze => EObjId.CutbackBlaze,
                _ => EObjId.FlameCone,
            },
            Placement = new Placement(at, rotation),
            EventId = DirectorEventId,
            TargetableStatus = 5,
            Arg2 = (0x50u + spawned++ % 0x40u) << 16 | 3,
        });
        if (visual is not null) floors.Add((kind, at, visual));
    }

    // Puts out every floor `where` picks (all by default): retail sets the EObj to state 7 and it
    // fades.
    public void FadeFloors(Func<FireFloor, Vector3, bool>? where = null)
    {
        foreach (var floor in floors.Where(f => where?.Invoke(f.Kind, f.At) ?? true).ToList())
        {
            floors.Remove(floor);
            floor.Visual.DirectorEObjMod(7);
            world.Events.Add(FadeOut, floor.Visual.Despawn);
        }
    }

    // The puddle nearest `at`, within `reach`, turns to steam.
    public void FadePuddleAt(Vector2 at, float reach = 1f) =>
        FadeFloors((kind, p) => kind is FireFloor.Puddle5 or FireFloor.Puddle6 && Vector2.Distance(new Vector2(p.X, p.Z), at) <= reach);

    // A boss's leap to a spot: the jump plays now, aimed at `to`, and the boss lands JumpLands
    // later. UNVERIFIED: the landing time, taken from TEA's Super Jump.
    public static void Jump(SimWorld world, SimEnemy? boss, Placement to)
    {
        if (boss is null) return;
        boss.Cast(boss.BNpcBaseId == BNpcBaseId.RedHot ? ActionId.JumpRed : ActionId.JumpBlue, to.Position, animationLock: 1.1f);
        world.Events.Add(JumpLands, () => boss.TeleportTo(to));
    }

    public const float JumpLands = 0.93f;

    // Lights the Insane Air surfboard at `at` (scenario-local, on the 13y grid) in the boss's colour
    // with the move he makes there.
    public void ShowBoard(Vector2 at, bool red, InsaneAir.Board board) => world.Map.AddEffect(board switch
    {
        InsaneAir.Board.Spread => red ? MapEffect.RedSpreadBoard : MapEffect.BlueSpreadBoard,
        InsaneAir.Board.Stack => red ? MapEffect.RedStackBoard : MapEffect.BlueStackBoard,
        _ => red ? MapEffect.RedBusterBoard : MapEffect.BlueBusterBoard,
    }, BoardSlot(at));

    public void ClearBoard(Vector2 at) => world.Map.AddEffect(MapEffect.BoardOff, BoardSlot(at));

    private static byte BoardSlot(Vector2 at) =>
        (byte)(MapEffect.FirstBoard + 3 * (int)MathF.Round(at.Y / 13f + 1f) + (int)MathF.Round(at.X / 13f + 1f));

    public static void Marker(SimCharacter? member, uint icon)
    {
        if (member is not null && member.IsAlive()) member.AttachLockonVfx(icon);
    }

    public static void Marker(IEnumerable<SimCharacter> members, uint icon)
    {
        foreach (var member in members) Marker(member, icon);
    }

    // An Xtreme Aether ball at `at`, casting Steam Burst; it goes once the burst lands.
    public void Steam(Vector2 at, float burstLands)
    {
        var aether = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.XtremeAether,
            Level: Level,
            EnemyList: EnemyListMode.Never,
            Placement: new Placement(new Vector3(at.X, 0f, at.Y), 0f)));
        if (aether is null) return;
        world.Events.Add(MathF.Max(0f, burstLands - SteamBurstCast + CastShortfall), () => aether.Cast(M10sActions.SteamBurst));
        world.Events.Add(burstLands + AetherLingers, aether.Despawn);
    }

    public const float SteamBurstCast = 3.0f;
    private const float CastShortfall = 0.3f;
}
