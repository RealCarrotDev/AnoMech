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
using static AnoMech.Scenarios.M10s.M10sConstants;

namespace AnoMech.Scenarios.M10s.DeepVarial;

// Deep Varial: Deep Blue jumps to the middle of a wall and cleaves 120° in from it; the orbs on his
// wave then resolve, four for a 5y spread on everyone, one for a stack on a healer.
// The orbs show on the north or south wave (MapEffect slot 2 or 4, cactbot), so only those walls.
// UNVERIFIED: that he lands mid-wall, the delay before the orbs (2.5 s here), and when the orbs
// appear (here with his cast).
public sealed class M10sDeepVarialScenario : IScenario<M10sDeepVarialRolls>
{
    public string Name => "Deep Varial";
    public IPhase Phase => M10sZone.RedHot;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M10sDeepVarialAi()];

    public const float BossCastAt = 1.0f;
    public const float JumpAt = 7.3f;
    public const float VarialLands = 8.9f;
    public const float OrbsLand = 11.4f;

    private const float VarialCast = 6.8f;
    private const float CastShortfall = 0.3f;

    public static Vector2 FromWall(float wall, float depth, float lateral)
    {
        var outward = new Vector2(MathF.Sin(wall), -MathF.Cos(wall));
        var right = new Vector2(outward.Y, -outward.X);
        return outward * (20f - depth) + right * lateral;
    }

    private SimWorld world = null!;
    private Rolls<M10sDeepVarialRolls> rolls = null!;
    private SimEnemy? deepBlue;

    public void Run(SimWorld worldParam, Rolls<M10sDeepVarialRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M10sDeepVarialRolls>>)AiStrats[idx]).Run(rolls, world);

        var at = FromWall(rolls.Wall, 0f, 0f);
        var inward = MathF.Atan2(-at.X, -at.Y);
        var wall = new Placement(new Vector3(at.X, 0f, at.Y), inward);

        world.Events.Add(0.00f, () => deepBlue = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.DeepBlue,
            NameId: BNpcNameId.DeepBlue,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, 0f))));
        world.Events.Add(BossCastAt, () =>
        {
            deepBlue?.Cast(ActionId.DeepVarialBoss, animationLock: 1.1f);
            world.Map.AddEffect(rolls.Spread ? MapEffect.WaveSpreads : MapEffect.WaveStack, at.Y < 0f ? MapEffect.NorthWave : MapEffect.SouthWave);
        });
        world.Events.Add(VarialLands - VarialCast + CastShortfall, () => deepBlue?.CastFromHelper(M10sActions.DeepVarial, at: wall));
        world.Events.Add(JumpAt, () => M10sFx.Jump(world, deepBlue, wall));
        world.Events.Add(OrbsLand, () =>
        {
            if (rolls.Spread)
                foreach (var member in Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList())
                    deepBlue?.CastFromHelper(M10sActions.AwesomeSplash2, member);
            else if (world.Party.Get(rolls.StackOn) is { } healer && healer.IsAlive())
                deepBlue?.CastFromHelper(M10sActions.AwesomeSlab2, healer);
        });
    }
}
