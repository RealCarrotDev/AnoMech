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
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s.ArcadionAvalanche;

// After Flatliner's arena split: Massive Meteor stacks five times on one player per platform, the
// knockback towers return, and Arcadion Avalanche grabs the platform the Tyrant faces (killing anyone
// left on it) and throws it at the other one: a 40x40 rect from the middle, angled 29 degrees towards
// the side he swings from, leaving only the far edge of the safe platform.
// Timings and the throw angle from one logged pull. UNVERIFIED: the other three grab/swing variants
// mirror the logged one.
public sealed class M11sArcadionAvalancheScenario : IScenario<M11sArcadionAvalancheRolls>
{
    public string Name => "Majestic Meteor 2: Arcadion Avalanche";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sArcadionAvalancheAi()];

    public static readonly float[] StackHits = [7.15f, 8.62f, 10.08f, 11.55f, 13.02f];
    public const float TowersCall = 10.10f;
    public const float TowersLand = 19.80f;
    public const float AvalancheCast = 14.18f;
    public const float PlatformGrabbed = 20.70f;
    public const float PlatformThrown = 29.64f;
    public static readonly float ThrowAngle = 29f * MathF.PI / 180f;

    public static readonly PartyRole[] LightPartyOne = [PartyRole.MainTank, PartyRole.ShieldHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];
    public static readonly PartyRole[] LightPartyTwo = [PartyRole.OffTank, PartyRole.RegenHealer, PartyRole.MeleeDpsB, PartyRole.CasterDps];

    public static Vector2 ThrowDirection(float grabbedSide, float swingSide) =>
        new(-grabbedSide * MathF.Cos(ThrowAngle), swingSide * MathF.Sin(ThrowAngle));

    private SimWorld world = null!;
    private SimEnemy? tyrant;

    public void Run(SimWorld worldParam, Rolls<M11sArcadionAvalancheRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sArcadionAvalancheRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            tyrant = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.Tyrant,
                NameId: BNpcNameId.Tyrant,
                Level: Level,
                Targetable: true,
                Placement: new Placement(Vector3.Zero, MathF.PI)));
            world.EnforceArenaBoundary(new RectArena(-26f, 26f, -20f, 20f), "fell off the platform");
        });
        for (var t = 4f; t < PlatformThrown + 1f; t += 0.25f)
            if (t < TowersLand || t > TowersLand + 0.8f)
                world.Events.Add(t, () =>
                {
                    foreach (var member in Alive().Where(m => MathF.Abs(m.Position.X) < 6f))
                        member.Die(ActionId.ArcadionAvalanche, "the middle of the arena is gone after Flatliner: stay on a platform");
                });

        world.Events.Add(1.00f, () => tyrant?.Cast(ActionId.MassiveMeteor, animationLock: 1.1f));
        foreach (var hit in StackHits)
            world.Events.Add(hit, () =>
            {
                foreach (var target in new[] { LightPartyOne[rolls.WestStack], LightPartyTwo[rolls.EastStack] }
                    .Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()))
                    tyrant?.CastFromHelper(M11sActions.MassiveMeteorStack, target, at: target.Placement());
            });

        world.Events.Add(TowersCall, () =>
        {
            for (var pair = 0; pair < 4; pair++)
            {
                var t = Flatliner.M11sFlatlinerScenario.Tower(pair);
                tyrant?.CastFromHelper(M11sActions.ExplosionTower, at: new Placement(new Vector3(t.X, 0f, t.Y), 0f));
            }
        });
        var facing = rolls.GrabbedSide * MathF.PI / 2f;
        var throwDir = ThrowDirection(rolls.GrabbedSide, rolls.SwingSide);
        world.Events.Add(AvalancheCast, () =>
        {
            tyrant?.TeleportTo(new Placement(Vector3.Zero, facing));
            tyrant?.Cast(ActionId.ArcadionAvalanche, animationLock: 1.1f);
            tyrant?.CastFromHelper(M11sActions.ArcadionAvalanchePlatform, at: new Placement(Vector3.Zero, MathF.Atan2(throwDir.X, throwDir.Y)));
        });
        world.Events.Add(TowersLand, () =>
        {
            for (var pair = 0; pair < 4; pair++)
            {
                var t = Flatliner.M11sFlatlinerScenario.Tower(pair);
                foreach (var member in Alive().Where(m => Vector2.Distance(Flat(m), t) <= Flatliner.M11sFlatlinerScenario.TowerRadius + 0.5f))
                {
                    var away = Flat(member) - t;
                    member.Push(MathF.Atan2(away.X, away.Y), Flatliner.M11sFlatlinerScenario.TowerPush, 0.6f);
                }
            }
        });
        world.Events.Add(PlatformGrabbed, () =>
        {
            foreach (var member in Alive().Where(m => MathF.Sign(m.Position.X) == MathF.Sign(rolls.GrabbedSide)))
                member.Die(ActionId.ArcadionAvalanche, "Arcadion Avalanche takes the platform the Tyrant faces: get knocked to the other one");
        });
        world.Events.Add(PlatformThrown, () =>
        {
            foreach (var member in Alive())
            {
                var p = Flat(member);
                var along = Vector2.Dot(p, throwDir);
                var across = MathF.Abs(throwDir.X * p.Y - throwDir.Y * p.X);
                if (along >= 0f && along <= 40f && across <= 20f + 0.5f)
                    member.Die(ActionId.ArcadionAvalanchePlatform, "the thrown platform lands on all but the far edge from the side he swings from");
            }
        });
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();

    private static Vector2 Flat(SimCharacter m) => new(m.Position.X, m.Position.Z);
}
