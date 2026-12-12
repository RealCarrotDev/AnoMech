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
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s.DiscoInfernal;

// M5S Disco Infernal: everyone gets Burn Baby Burn, one role short and the other long, and must be
// alone in a spotlight when it runs out. Funky Floor lights one checkerboard, then the other, every
// four seconds, and Inside Out or Outside In comes in the middle of it.
public sealed class M5sDiscoInfernalScenario : IScenario<M5sDiscoInfernalRolls>
{
    public string Name => "Disco Infernal and Funky Floor";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sDiscoInfernalAi()];

    public const float DiscoLands = 5.97f;
    public const float BurnAt = 7.00f;
    public const float ShortExpiry = 30.00f;
    public const float LongExpiry = 38.00f;
    public const float FunkyFloorAt = 8.11f;
    public const float FirstFlash = 11.14f;
    public const float FlashEvery = 4.06f;
    public const int Flashes = 8;
    public const float InOutCastAt = 14.27f;
    public const float FirstInOut = 19.35f;
    public const float SecondInOut = 21.80f;

    // UNVERIFIED: the spotlights' places and size; this layout leaves one far and one near
    // spotlight on each half on the first flash's colour.
    public const float SpotlightRadius = 2.5f;
    public static readonly Vector3[] Spotlights =
    [
        new(-12.5f, 0f, -12.5f), new(12.5f, 0f, -12.5f), new(12.5f, 0f, 12.5f), new(-12.5f, 0f, 12.5f),
        new(-2.5f, 0f, -7.5f), new(2.5f, 0f, -7.5f), new(2.5f, 0f, 7.5f), new(-2.5f, 0f, 7.5f),
    ];

    private const float CastShortfall = 0.3f;
    private const float DiscoCast = 4f;

    public static float Flash(int k) => FirstFlash + k * FlashEvery;

    private SimWorld world = null!;
    private Rolls<M5sDiscoInfernalRolls> rolls = null!;
    private SimEnemy? dancer;

    public void Run(SimWorld worldParam, Rolls<M5sDiscoInfernalRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sDiscoInfernalRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => dancer = Spawn(BNpcBaseId.DancingGreen, BNpcNameId.DancingGreen, new Placement(Vector3.Zero, MathF.PI), true));
        world.Events.Add(DiscoLands - DiscoCast + CastShortfall, () => dancer?.Cast(M5sActions.DiscoInfernal));
        world.Events.Add(BurnAt, () =>
        {
            foreach (var spot in Spotlights)
                Spawn(BNpcBaseId.Spotlight, BNpcNameId.Spotlight, new Placement(spot, 0f), false);
            foreach (var role in Enum.GetValues<PartyRole>())
                world.Party.Get(role)?.AddStatus(StatusId.BurnBabyBurn, (rolls.ShortBurn.Contains(role) ? ShortExpiry : LongExpiry) - BurnAt);
        });
        world.Events.Add(FunkyFloorAt, () => dancer?.Cast(ActionId.FunkyFloor, animationLock: 1.1f));
        for (var k = 0; k < Flashes; k++)
        {
            var flash = k;
            world.Events.Add(Flash(k), () => FlashFloor(flash));
        }
        var inOut = rolls.InsideOut;
        world.Events.Add(InOutCastAt, () => dancer?.Cast(inOut ? ActionId.InsideOutVisual : ActionId.OutsideInVisual, animationLock: 1.1f));
        world.Events.Add(FirstInOut, () => dancer?.CastFromHelper(inOut ? M5sActions.InsideOutCircle : M5sActions.OutsideInDonut, at: new Placement(Vector3.Zero, 0f)));
        world.Events.Add(SecondInOut, () => dancer?.CastFromHelper(inOut ? M5sActions.InsideOutDonut : M5sActions.OutsideInCircle, at: new Placement(Vector3.Zero, 0f)));
        world.Events.Add(ShortExpiry, () => Burn(shortBurns: true));
        world.Events.Add(LongExpiry, () => Burn(shortBurns: false));
    }

    private void FlashFloor(int k)
    {
        dancer?.CastFromHelper(M5sActions.FunkyFloorFlash, at: new Placement(Vector3.Zero, 0f));
        var litEven = rolls.LitEven(k);
        foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList())
            if (M5sFloor.IsEven(member.Position) == litEven)
                member.Die(ActionId.FunkyFloorActivate, "Funky Floor: stand on the tiles that are not lit, and switch colour every flash");
    }

    private void Burn(bool shortBurns)
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList();
        foreach (var role in Enum.GetValues<PartyRole>())
        {
            if (rolls.ShortBurn.Contains(role) != shortBurns || world.Party.Get(role) is not { } member || !member.IsAlive()) continue;
            var spot = Spotlights.Where(s => Flat(member.Position - s) <= SpotlightRadius).Cast<Vector3?>().FirstOrDefault();
            if (spot is not { } lit)
                member.Die(ActionId.Shame, "Burn Baby Burn: be in a spotlight when it runs out");
            else if (living.Any(o => o != member && Flat(o.Position - lit) <= SpotlightRadius))
                member.Die(ActionId.Shame, "Burn Baby Burn: the spotlight must hold you alone");
        }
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
