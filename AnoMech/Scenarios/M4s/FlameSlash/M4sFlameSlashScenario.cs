using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.FlameSlash;

// M4S Flame Slash: a line burns down the middle of the platform and breaks it away, leaving a
// column each side. Raining Swords drops four towers down each column, one player each, leaving
// swords behind. Chain Lightning then runs through them to show its order and sets off three of
// one column's swords at a time, the columns taking turns, the fourth sword spared each time.
public sealed class M4sFlameSlashScenario : IScenario<M4sFlameSlashRolls>
{
    public string Name => "Flame Slash, Raining Swords, Chain Lightning";
    public IPhase Phase => M4sSecondZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sFlameSlashAi()];

    public const float FlameSlashAt = 2.00f;
    public const float SlashLands = 8.96f;
    public const float RainingSwordsAt = 11.14f;
    public const float TowersLand = 14.12f;
    public const float ChainLightningAt = 18.26f;
    public const float FirstStep = 35.07f;
    public const float StepInterval = 2.7f;
    public const int Steps = 8;
    public const float CentreRestored = 55.00f;
    public const float ColumnX = 15f;
    public static readonly float[] SwordZ = [-11.25f, -3.75f, 3.75f, 11.25f];

    // UNVERIFIED: tethers from the swords about to go off stand in for the lightning's run through them.
    private const float TellInterval = 2f;
    private const float TellLength = 1.8f;

    private const float CastShortfall = 0.3f;
    private const float SlashCast = 7f;
    private const float TowerCast = 3f;

    private SimWorld world = null!;
    private Rolls<M4sFlameSlashRolls> rolls = null!;
    private SimEnemy? witch;
    private readonly SimEnemy?[] swords = new SimEnemy?[8];

    public void Run(SimWorld worldParam, Rolls<M4sFlameSlashRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sFlameSlashRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            world.EnforceArenaBoundary(new RectArena(-20f, 20f, -15f, 15f));
            witch = Spawn(BNpcBaseId.WickedThunderSecond, BNpcNameId.WickedThunderSecond, new Placement(new Vector3(0f, 0f, -15f), 0f));
        });
        world.Events.Add(FlameSlashAt, () => witch?.Cast(ActionId.FlameSlash, animationLock: 1.1f));
        world.Events.Add(SlashLands - SlashCast + CastShortfall, () => witch?.CastFromHelper(M4sActions.FlameSlashLine, at: new Placement(new Vector3(0f, 0f, -15f), 0f)));
        world.Events.Add(SlashLands + 0.1f, () => world.EnforceArenaBoundary(new UnionArena(
            new RectArena(-20f, -10f, -15f, 15f), new RectArena(10f, 20f, -15f, 15f))));
        world.Events.Add(RainingSwordsAt, () =>
        {
            witch?.Cast(ActionId.RainingSwords, animationLock: 1.1f);
            for (var i = 0; i < swords.Length; i++)
                swords[i] = Spawn(BNpcBaseId.SerpentsTongue, BNpcNameId.SerpentsTongue, new Placement(SwordAt(i < 4, i % 4), 0f));
        });
        world.Events.Add(TowersLand - TowerCast + CastShortfall, () =>
        {
            foreach (var sword in swords)
                sword?.Cast(M4sActions.RainingSwordsTower);
        });
        world.Events.Add(ChainLightningAt, () => witch?.Cast(ActionId.ChainLightning, animationLock: 1.1f));
        for (var k = 0; k < Steps; k++)
        {
            var step = k;
            world.Events.Add(ChainLightningAt + 0.2f + k * TellInterval, () =>
            {
                foreach (var sword in Exploding(step))
                    world.Tether(sword, witch, TetherId.ChainLightning, TellLength);
            });
            world.Events.Add(FirstStep + k * StepInterval, () =>
            {
                foreach (var sword in Exploding(step))
                    witch?.CastFromHelper(step == 0 ? M4sActions.ChainLightningFirst : M4sActions.ChainLightningRest, at: new Placement(sword.Position, 0f));
            });
        }
        world.Events.Add(CentreRestored, () => world.EnforceArenaBoundary(new RectArena(-20f, 20f, -15f, 15f)));
    }

    public static Vector3 SwordAt(bool west, int index) => new(west ? -ColumnX : ColumnX, 0f, SwordZ[index]);

    public void OnActionResolved(ActionResolved resolved)
        => Towers.ResolveTower(world, resolved, ActionId.RainingSwordsTower, M4sActions.RainingSwordsUnsoaked, minSoakers: 1);

    private IEnumerable<SimEnemy> Exploding(int step)
    {
        var west = rolls.StepIsWest(step);
        var spared = rolls.Spared(step);
        for (var i = 0; i < 4; i++)
            if (i != spared && swords[west ? i : 4 + i] is { } sword)
                yield return sword;
    }

    private SimEnemy? Spawn(uint baseId, uint nameId, Placement at) => world.SpawnEnemy(new EnemySpawnConfig(
        BNpcBaseId: baseId,
        NameId: nameId,
        Level: Level,
        Targetable: baseId == BNpcBaseId.WickedThunderSecond,
        EnemyList: baseId == BNpcBaseId.WickedThunderSecond ? EnemyListMode.Always : EnemyListMode.Never,
        Placement: at));
}
