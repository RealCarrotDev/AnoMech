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

namespace AnoMech.Scenarios.M5s.RideTheWaves;

// M5S Ride the Waves: glowing rows roll down the floor from the north, one row every two seconds,
// each lit but for two columns three apart; the safe columns shift over by one, through a row that
// spares both. Quarter Beats (pair stacks on one role) and Eighth Beats (spreads on everyone) come
// one after the other while it runs.
// UNVERIFIED: the rows' order. Here three rows of the opening lanes, a row sparing both, three rows
// of the middle lanes, another, then the closing lanes; a row only goes off once it has reached that
// far south.
public sealed class M5sRideTheWavesScenario : IScenario<M5sRideTheWavesRolls>
{
    public string Name => "Ride the Waves";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sRideTheWavesAi()];

    public const float WavesCastAt = 2.00f;
    public const float FirstWave = 9.48f;
    public const float WaveEvery = 2.05f;
    public const int Waves = 9;
    public static readonly float[] BeatsCastAt = [10.64f, 18.79f];
    public static readonly float[] BeatsLand = [15.63f, 23.78f];

    private const float CastShortfall = 0.3f;
    private const float BeatsCast = 5f;

    public static float Wave(int s) => FirstWave + s * WaveEvery;

    private SimWorld world = null!;
    private Rolls<M5sRideTheWavesRolls> rolls = null!;
    private SimEnemy? dancer;

    public void Run(SimWorld worldParam, Rolls<M5sRideTheWavesRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sRideTheWavesRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => dancer = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.DancingGreen,
            NameId: BNpcNameId.DancingGreen,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(WavesCastAt, () => dancer?.Cast(ActionId.RideTheWavesVisual, animationLock: 1.1f));
        for (var s = 0; s < Waves; s++)
        {
            var step = s;
            world.Events.Add(Wave(s), () => Roll(step));
        }
        for (var b = 0; b < 2; b++)
        {
            var quarter = rolls.QuarterFirst == (b == 0);
            world.Events.Add(BeatsCastAt[b], () => dancer?.Cast(quarter ? ActionId.QuarterBeatsBoss : ActionId.EighthBeatsBoss, animationLock: 1.1f));
            world.Events.Add(BeatsLand[b] - BeatsCast + CastShortfall, () =>
            {
                foreach (var role in Enum.GetValues<PartyRole>())
                    if ((!quarter || rolls.QuarterTargets.Contains(role)) && world.Party.Get(role) is { } member && member.IsAlive())
                        dancer?.CastFromHelper(quarter ? M5sActions.QuarterBeats : M5sActions.EighthBeats, member);
            });
        }
    }

    private void Roll(int step)
    {
        dancer?.CastFromHelper(M5sActions.RideTheWavesFlash, at: new Placement(Vector3.Zero, 0f));
        foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList())
        {
            var (col, row) = M5sFloor.TileAt(member.Position);
            if (row <= step && !rolls.Safe(step - row, col))
                member.Die(ActionId.RideTheWaves, "Ride the Waves: keep to the unlit columns of the row you stand on as each wave rolls through");
        }
    }
}
