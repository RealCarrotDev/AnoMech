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
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s.GreatWallOfFire;

// Great Wall of Fire: two 6-wide lines from the Tyrant at his target, 3.2s apart, shared by the tanks.
// The first player along each line takes a fire vulnerability, so the tanks swap who stands in front.
// About 0.8s after each line a 6-wide explosion locks onto the Tyrant's facing and goes off 3s later.
public sealed class M11sGreatWallOfFireScenario : IScenario<M11sGreatWallOfFireRolls>
{
    public string Name => "Great Wall of Fire";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sGreatWallOfFireAi()];

    public static readonly float[] LineHits = [6.21f, 9.42f];
    public const float ExplosionLocks = 0.8f;
    public const float ExplosionCast = 2.7f;
    public const float LineHalfWidth = 3f;
    public const float LineLength = 60f;

    private SimWorld world = null!;
    private SimEnemy? tyrant;
    private SimCharacter? burned;

    public void Run(SimWorld worldParam, Rolls<M11sGreatWallOfFireRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sGreatWallOfFireRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(1.00f, () => tyrant?.Cast(ActionId.GreatWallOfFire, animationLock: 1.1f));
        foreach (var hit in LineHits)
        {
            world.Events.Add(hit, Line);
            var facing = 0f;
            world.Events.Add(hit + ExplosionLocks, () => facing = TowardTarget());
            world.Events.Add(hit + ExplosionLocks + 0.29f, () =>
                tyrant?.CastFromHelper(M11sActions.WallExplosion, at: new Placement(Vector3.Zero, facing)));
        }
    }

    private float TowardTarget()
    {
        var facing = world.Party.Get(PartyRole.MainTank) is { } tank && tank.IsAlive()
            ? MathF.Atan2(tank.Position.X, tank.Position.Z)
            : tyrant?.Placement().Rotation ?? 0f;
        tyrant?.TeleportTo(new Placement(Vector3.Zero, facing));
        return facing;
    }

    private void Line()
    {
        var facing = TowardTarget();
        tyrant?.Cast(ActionId.GreatWallOfFireLine, animationLock: 0.6f);
        var forward = new Vector2(MathF.Sin(facing), MathF.Cos(facing));
        var inLine = Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>()
            .Where(m => m.IsAlive())
            .Select(m => (Member: m, Along: Vector2.Dot(new Vector2(m.Position.X, m.Position.Z), forward),
                Across: MathF.Abs(Cross(forward, new Vector2(m.Position.X, m.Position.Z)))))
            .Where(x => x.Along >= 0f && x.Along <= LineLength && x.Across <= LineHalfWidth + 0.5f)
            .OrderBy(x => x.Along)
            .Select(x => x.Member)
            .ToList();
        if (inLine.Count == 0) return;
        var tanks = inLine.Count(m => m is ISimPartyMember p && p.Role.IsTank());
        foreach (var member in inLine)
            if (member is ISimPartyMember p && !p.Role.IsTank())
                member.Die(ActionId.GreatWallOfFireLine, "Great Wall of Fire is a line the two tanks share: everyone else stays out of it");
        var first = inLine[0];
        if (tanks < 2)
            first.Die(ActionId.GreatWallOfFireLine, "Great Wall of Fire must be shared by both tanks");
        else if (first == burned)
            first.Die(ActionId.GreatWallOfFireLine, "the first tank along the line keeps a fire vulnerability: the other tank stands in front for the second line");
        burned = first;
    }

    private static float Cross(Vector2 a, Vector2 b) => a.X * b.Y - a.Y * b.X;
}
