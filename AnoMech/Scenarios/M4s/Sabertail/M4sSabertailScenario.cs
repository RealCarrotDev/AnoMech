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
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.Sabertail;

// M4S phase 2 opener: Sabertail starts an exaflare on each of sixteen grid points, running along
// the rows or columns to the wall, while Wicked Blaze stacks on both healers four times. Then
// Wicked Special cleaves either the middle or both sides of the platform.
public sealed class M4sSabertailScenario : IScenario<M4sSabertailRolls>
{
    public string Name => "Sabertail into Wicked Special";
    public IPhase Phase => M4sSecondZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sSabertailAi()];

    public const float HalfWidth = 20f;
    public const float HalfDepth = 15f;
    public const float WickedBlazeAt = 4.80f;
    public static readonly float[] Steps = [9.96f, 10.68f, 11.34f, 12.01f, 12.68f, 13.35f];
    public static readonly float[] BlazeHits = [9.83f, 11.34f, 12.86f, 14.34f];
    public const float WickedSpecialAt = 14.96f;
    public const float WickedSpecialLands = 20.92f;
    public const float ExaflareRadius = 6f;
    public const float Advance = 6.5f;

    private const float CastShortfall = 0.3f;
    private const float SabertailCast = 8f;
    private const float SpecialLineCast = 6f;

    private static readonly Vector3 North = new(0f, 0f, -1f);
    private static readonly Vector3 South = new(0f, 0f, 1f);
    private static readonly Vector3 East = new(1f, 0f, 0f);
    private static readonly Vector3 West = new(-1f, 0f, 0f);

    private SimWorld world = null!;
    private Rolls<M4sSabertailRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sSabertailRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sSabertailRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            world.EnforceArenaBoundary(new RectArena(-HalfWidth, HalfWidth, -HalfDepth, HalfDepth));
            witch = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.WickedThunderSecond,
                NameId: BNpcNameId.WickedThunderSecond,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(new Vector3(0f, 0f, -HalfDepth), 0f)));
        });
        world.Events.Add(Steps[0] - SabertailCast + CastShortfall, () =>
        {
            foreach (var (start, direction) in Exaflares(rolls))
                witch?.CastFromHelper(M4sActions.SabertailFirst, at: new Placement(start, 0f).Face(start + direction));
        });
        world.Events.Add(WickedBlazeAt, () => witch?.Cast(ActionId.WickedBlaze, animationLock: 1.1f));
        world.Events.Add(BlazeHits[0], Blaze);
        for (var k = 1; k < Steps.Length; k++)
        {
            var step = k;
            world.Events.Add(Steps[k], () =>
            {
                foreach (var spot in Explosions(rolls).Where(e => e.Step == step))
                    witch?.CastFromHelper(M4sActions.SabertailRest, at: new Placement(spot.At, 0f));
            });
        }
        world.Events.Add(BlazeHits[1], Blaze);
        world.Events.Add(BlazeHits[2], Blaze);
        world.Events.Add(BlazeHits[3], Blaze);
        world.Events.Add(WickedSpecialAt, () => witch?.Cast(rolls.SidesCleaved ? ActionId.WickedSpecialSides : ActionId.WickedSpecialCenter, animationLock: 1.1f));
        world.Events.Add(WickedSpecialLands - SpecialLineCast + CastShortfall, () =>
        {
            if (rolls.SidesCleaved)
                foreach (var x in new[] { -12.5f, 12.5f })
                    witch?.CastFromHelper(M4sActions.WickedSpecialSidesLine, at: new Placement(new Vector3(x, 0f, -HalfDepth), 0f));
            else
                witch?.CastFromHelper(M4sActions.WickedSpecialCenterLine, at: new Placement(new Vector3(0f, 0f, -HalfDepth), 0f));
        });
    }

    public static (Vector3 Start, Vector3 Direction)[] Exaflares(Rolls<M4sSabertailRolls> rolls) =>
    [
        (new(15f, 0f, 15f), West), (new(5f, 0f, 15f), North), (new(-5f, 0f, 15f), North), (new(-15f, 0f, 15f), East),
        (new(15f, 0f, 5f), West), (new(5f, 0f, 5f), South), (new(-5f, 0f, 5f), South), (new(-15f, 0f, 5f), rolls.WestDudSouth ? West : East),
        (new(15f, 0f, -5f), West), (new(5f, 0f, -5f), North), (new(-5f, 0f, -5f), North), (new(-15f, 0f, -5f), rolls.WestDudSouth ? East : West),
        (new(15f, 0f, -15f), East), (new(5f, 0f, -15f), South), (new(-5f, 0f, -15f), South), (new(-15f, 0f, -15f), East),
    ];

    public static IEnumerable<(int Step, float Time, Vector3 At)> Explosions(Rolls<M4sSabertailRolls> rolls)
    {
        foreach (var (start, direction) in Exaflares(rolls))
        {
            var count = (int)(ToWall(start, direction) / Advance) + 1;
            for (var k = 0; k < count && k < Steps.Length; k++)
                yield return (k, Steps[k], start + direction * (Advance * k));
        }
    }

    private static float ToWall(Vector3 start, Vector3 direction)
    {
        if (direction.X > 0f) return HalfWidth - start.X;
        if (direction.X < 0f) return HalfWidth + start.X;
        var z = start.Z * 0.99f;
        return direction.Z > 0f ? HalfDepth - z : HalfDepth + z;
    }

    private void Blaze()
    {
        foreach (var role in new[] { PartyRole.RegenHealer, PartyRole.ShieldHealer })
            if (world.Party.Get(role) is { } healer && healer.IsAlive())
                witch?.CastFromHelper(M4sActions.WickedBlazeStack, healer, at: healer.Placement());
    }
}
