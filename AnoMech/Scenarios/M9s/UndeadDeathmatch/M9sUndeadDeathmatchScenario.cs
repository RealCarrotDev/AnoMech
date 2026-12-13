using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M9s.M9sConstants;

namespace AnoMech.Scenarios.M9s.UndeadDeathmatch;

// Undead Deathmatch: two towers, north and south, each for four. The soakers are tethered to bats
// that travel half way round the arena while Sanguine Scratch fires eight 30° cones from the middle,
// five sets 2.5 s apart, each turned 22.5° the way the bats go. The bats then burst: a circle on
// the bat (go to the boss) or a donut round it (stand on the bat).
// UNVERIFIED: the towers' and bats' positions, the bats' speed and that the cones turn with them,
// and that the bats burst only after the last set. The bats are not drawn.
public sealed class M9sUndeadDeathmatchScenario : IScenario<M9sUndeadDeathmatchRolls>
{
    public string Name => "Undead Deathmatch and Sanguine Scratch";
    public IPhase Phase => M9sZone.VampFatale;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M9sUndeadDeathmatchAi()];

    public const float TowersAt = 1.00f;
    public const float TowersLand = 6.00f;
    public const float FirstScratchLands = 9.00f;
    public const float ScratchInterval = 2.50f;
    public const int ScratchSets = 5;
    public const float BatsBurst = 22.00f;

    public const float PathRadius = 12f;
    public const float TowerRadius = 6f;
    public const float Step = MathF.PI / 8f;

    private const float TowerCast = 5.0f;
    private const float ScratchCast = 3.0f;
    private const float BurstCast = 1.0f;
    private const float CastShortfall = 0.3f;

    public static float ScratchLands(int set) => FirstScratchLands + set * ScratchInterval;

    public static float BatBearing(float home, float turn) => home + turn * ScratchSets * Step;

    public static Vector3 AtBearing(float bearing, float radius) => new(MathF.Sin(bearing) * radius, 0f, -MathF.Cos(bearing) * radius);

    private SimWorld world = null!;
    private Rolls<M9sUndeadDeathmatchRolls> rolls = null!;
    private SimEnemy? vamp;

    public void Run(SimWorld worldParam, Rolls<M9sUndeadDeathmatchRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M9sUndeadDeathmatchRolls>>)AiStrats[idx]).Run(rolls, world);

        var turn = rolls.Turn;
        world.Events.Add(0.00f, () => vamp = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.VampFatale,
            NameId: BNpcNameId.VampFatale,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(TowersAt, () => vamp?.Cast(ActionId.UndeadDeathmatch, animationLock: 1.1f));
        world.Events.Add(TowersLand - TowerCast + CastShortfall, () =>
        {
            foreach (var home in new[] { 0f, MathF.PI })
                vamp?.CastFromHelper(M9sActions.BloodyBondageParty, at: new Placement(AtBearing(home, PathRadius), 0f));
        });
        world.Events.Add(TowersLand, () =>
        {
            foreach (var home in new[] { 0f, MathF.PI })
            {
                var tower = AtBearing(home, PathRadius);
                if (world.Party.ActiveMembers().Any(m => m.IsAlive() && Vector2.Distance(new Vector2(m.Position.X, m.Position.Z), new Vector2(tower.X, tower.Z)) <= TowerRadius)) continue;
                foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()))
                    member.Die(ActionId.BloodyBondageParty, "Undead Deathmatch: an empty tower explodes on everyone");
            }
        });

        world.Events.Add(ScratchLands(0) - 3f, () => vamp?.Cast(ActionId.SanguineScratchCast, animationLock: 1.1f));
        for (var set = 0; set < ScratchSets; set++)
        {
            var offset = set * Step * turn;
            var action = set == 0 ? M9sActions.SanguineScratchFirst : M9sActions.SanguineScratchRepeat;
            world.Events.Add(set == 0 ? ScratchLands(0) - ScratchCast + CastShortfall : ScratchLands(set), () =>
            {
                for (var k = 0; k < 8; k++)
                    vamp?.CastFromHelper(action, at: new Placement(Vector3.Zero, MathF.PI - (offset + k * MathF.PI / 4f)));
            });
        }

        var burst = rolls.Donut ? M9sActions.BreakwingBeat : M9sActions.BreakdownDrop;
        world.Events.Add(BatsBurst - BurstCast + CastShortfall, () =>
        {
            foreach (var home in new[] { 0f, MathF.PI })
                vamp?.CastFromHelper(burst, at: new Placement(AtBearing(BatBearing(home, turn), PathRadius), 0f));
        });
    }
}
