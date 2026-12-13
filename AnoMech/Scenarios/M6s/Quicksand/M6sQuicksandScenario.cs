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
using Layout = AnoMech.Scenarios.M6s.Wingmark.M6sWingmarkLayout;

namespace AnoMech.Scenarios.M6s.Quicksand;

// M6S desert, second Layer, then Pudding Graf. Quicksand fills the middle (r23) and swallows whoever
// is still in it; only the corners are out of it. Cacti cut one corner off and cover half of each
// other one. The party takes the corner opposite the cut one, the healers one each beside it (light
// party 1's on the left looking from the middle), where their long Heating Up goes off.
// Pudding Graf: quicksand fills one half of the arena and every player is marked with a bomb (a 6y
// spread). One role's bombs have wings and fly 16 forward along the player's facing; the other's
// stay where they fell. Every bomb has to end in the quicksand, which swallows it; one outside
// bursts (r15). So the winged role faces the quicksand from outside it, and the other stands just
// inside it and walks out before it closes.
// The quicksand has no drawing here: retail paints it on the floor.
// UNVERIFIED: the cacti, the healers' Heating Up timer, a loose bomb's burst (here it also kills the
// player who dropped it).
public sealed class M6sQuicksandScenario : IScenario<M6sQuicksandRolls>
{
    public string Name => "Desert: quicksand corners and Pudding Graf";
    public IPhase Phase => M6sZone.SugarRiot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M6sQuicksandAi()];

    public const float QuicksandRadius = 23f;
    public const float LayerAt = 1.00f;
    public const float CornerSandAppears = 8.10f;
    public const float HeatingUp = 16.10f;
    public const float CactiLand = 16.70f;
    public const float CornerSandCloses = 17.16f;
    public const float GrafVisualAt = 17.28f;
    public const float DoubleStyleAt = 24.75f;
    public const float HalfSandAppears = 26.25f;
    public const float GrafLands = 33.65f;
    public const float WingsFly = 34.70f;
    public const float HalfSandCloses = 36.15f;
    public const float LooseBombsBurst = 36.50f;
    public const float MuralAt = 37.75f;

    private const float SprayPainCast = 8.5f;
    private const float PuddingGrafCast = 5f;
    private const float CastShortfall = 0.3f;
    private const float WingFlight = 16f;

    private static readonly float NorthwestBearing = 1.75f * MathF.PI;

    public static float PartyCorner(float cut) => cut + MathF.PI;

    public static float CornerOf(int corner, float cut) => PartyCorner(cut) + corner switch { 0 => 0f, 1 => -MathF.PI / 2f, _ => MathF.PI / 2f };

    public static Vector3 InCorner(Vector3 northwest, float bearing) => Layout.Rotate(northwest, bearing - NorthwestBearing);

    public static Vector3 CornerCactus(bool clockwise, float bearing) => InCorner(clockwise ? new(-9f, 0f, -20f) : new(-20f, 0f, -9f), bearing);

    public static Vector3 CornerSpot(bool clockwise, float bearing) => InCorner(clockwise ? new(-19.5f, 0f, -14.5f) : new(-14.5f, 0f, -19.5f), bearing);

    public static Vector3 HalfSandCentre(float edge) => Layout.Rotate(new Vector3(0f, 0f, -20f), edge);

    private SimWorld world = null!;
    private Rolls<M6sQuicksandRolls> rolls = null!;
    private SimEnemy? riot;
    private readonly List<(SimEnemy Bomb, bool Winged, Vector3 Facing, SimCharacter Owner)> bombs = [];

    public void Run(SimWorld worldParam, Rolls<M6sQuicksandRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M6sQuicksandRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => riot = Spawn(BNpcBaseId.SugarRiot, BNpcNameId.SugarRiot, new Placement(Vector3.Zero, MathF.PI), true));
        world.Events.Add(0.50f, () =>
        {
            foreach (var role in new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer })
                world.Party.Get(role)?.AddStatus(StatusId.HeatingUp, HeatingUp - 0.5f);
        });
        world.Events.Add(LayerAt, () => riot?.Cast(ActionId.LayerDesert2, animationLock: 1.1f));
        world.Events.Add(CactiLand - SprayPainCast + CastShortfall, () =>
        {
            riot?.CastFromHelper(M6sActions.SprayPain2, at: new Placement(InCorner(new(-16f, 0f, -16f), rolls.CutCorner), 0f));
            for (var c = 0; c < 3; c++)
                riot?.CastFromHelper(M6sActions.SprayPain2, at: new Placement(CornerCactus(rolls.CactusClockwise(c), CornerOf(c, rolls.CutCorner)), 0f));
        });
        world.Events.Add(HeatingUp, () =>
        {
            foreach (var role in new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer })
                if (world.Party.Get(role) is { } healer && healer.IsAlive())
                    riot?.CastFromHelper(M6sActions.Brulee, healer, at: healer.Placement());
        });
        world.Events.Add(CornerSandCloses, () => Swallow(Vector3.Zero));
        world.Events.Add(GrafVisualAt, () => riot?.Cast(ActionId.PuddingGrafVisual, animationLock: 1.1f));
        world.Events.Add(DoubleStyleAt, () => riot?.Cast(ActionId.DoubleStyleBombs, animationLock: 1.1f));
        world.Events.Add(GrafLands - PuddingGrafCast + CastShortfall, () =>
        {
            foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()))
                riot?.CastFromHelper(M6sActions.PuddingGraf, member);
        });
        world.Events.Add(GrafLands, DropBombs);
        world.Events.Add(WingsFly, () =>
        {
            foreach (var (bomb, _, facing, _) in bombs.Where(b => b.Winged))
                bomb.TeleportTo(new Placement(bomb.Position + facing * WingFlight, bomb.Rotation));
        });
        world.Events.Add(HalfSandCloses, () =>
        {
            var centre = HalfSandCentre(rolls.QuicksandEdge);
            Swallow(centre);
            foreach (var (bomb, _, _, _) in bombs.Where(b => Flat(b.Bomb.Position - centre) < QuicksandRadius).ToList())
            {
                bomb.FadeOut();
                bombs.RemoveAll(b => b.Bomb == bomb);
            }
        });
        world.Events.Add(LooseBombsBurst, () =>
        {
            foreach (var (bomb, winged, _, owner) in bombs)
            {
                bomb.CastFromHelper(winged ? M6sActions.HeavenBombBurst : M6sActions.PaintBombBurst, at: bomb.Placement());
                if (owner.IsAlive())
                    owner.Die(winged ? ActionId.HeavenBombBurst : ActionId.PaintBombBurst,
                        winged ? "your winged bomb flew short of the quicksand: face it from just outside" : "your bomb fell outside the quicksand: stand just inside it, then walk out");
            }
        });
        world.Events.Add(MuralAt, () => riot?.Cast(ActionId.MousseMural, animationLock: 1.1f));
    }

    private void DropBombs()
    {
        foreach (var role in Enum.GetValues<PartyRole>())
        {
            if (world.Party.Get(role) is not { } member || !member.IsAlive()) continue;
            var winged = rolls.HasWinged(role);
            var facing = new Vector3(MathF.Sin(member.Rotation), 0f, MathF.Cos(member.Rotation));
            if (Spawn(winged ? BNpcBaseId.HeavenBomb : BNpcBaseId.PaintBomb, winged ? BNpcNameId.HeavenBomb : BNpcNameId.PaintBomb,
                    new Placement(member.Position, member.Rotation), false) is { } bomb)
                bombs.Add((bomb, winged, facing, member));
        }
    }

    private void Swallow(Vector3 centre)
    {
        foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive() && Flat(m.Position - centre) < QuicksandRadius))
            member.Die(ActionId.LayerDesert2, "the quicksand swallows whoever is still in it when it closes");
    }

    private static float Flat(Vector3 d) => new Vector2(d.X, d.Z).Length();

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at, bool boss) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: boss,
        EnemyList: boss ? EnemyListMode.Always : EnemyListMode.Never,
        Placement: at));
}
