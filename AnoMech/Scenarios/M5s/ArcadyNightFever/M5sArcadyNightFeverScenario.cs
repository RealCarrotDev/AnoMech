using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M5s.M5sConstants;
using GetDown = AnoMech.Scenarios.M5s.M5sGetDown;

namespace AnoMech.Scenarios.M5s.ArcadyNightFever;

// M5S Arcady Night Fever: Get Down! (see M5sGetDown), and each player its cone takes gets Wavelength
// A (first four) or B (last four). The first and last hit share the longest timer, the fourth and
// fifth the shortest; each pair must stack, just the two of them, when theirs runs out. Meanwhile
// the eight frogs point east or west in turn, and Let's Dance! sweeps those halves in that order.
public sealed class M5sArcadyNightFeverScenario : IScenario<M5sArcadyNightFeverRolls>
{
    public string Name => "Arcady Night Fever";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sArcadyNightFeverAi()];

    public const float CleaveEvery = 2.455f;
    public const int Cleaves = 8;
    // By pair: the fourth and fifth hit first, the first and last hit last.
    public static readonly float[] FreakOuts = [53.11f, 48.08f, 43.09f, 38.10f];
    // UNVERIFIED: the stack's radius.
    public const float FreakOutRadius = 2f;

    public static float Cleave(int k) => GetDown.FirstCleave + k * CleaveEvery;
    public static int Pair(int hit) => Math.Min(hit, 7 - hit);

    private SimWorld world = null!;
    private Rolls<M5sArcadyNightFeverRolls> rolls = null!;
    private SimEnemy? dancer;
    private IReadOnlyList<SimEnemy> frogs = [];

    public void Run(SimWorld worldParam, Rolls<M5sArcadyNightFeverRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sArcadyNightFeverRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            dancer = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.DancingGreen,
                NameId: BNpcNameId.DancingGreen,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(Vector3.Zero, MathF.PI)));
            frogs = GetDown.SpawnFrogs(world);
        });
        world.Events.Add(GetDown.FeverAt, () => dancer?.Cast(ActionId.ArcadyNightFever, animationLock: 1.1f));
        GetDown.Schedule(world, () => dancer, rolls.Target, Wavelength);
        for (var k = 0; k < Cleaves; k++)
        {
            var cleave = k;
            var east = rolls.CleaveEast(k);
            world.Events.Add(GetDown.FrogPoints[k], () =>
            {
                if (cleave < frogs.Count) frogs[cleave].Cast(east ? ActionId.FroggyRight : ActionId.FroggyLeft, animationLock: 1.1f);
            });
            world.Events.Add(Cleave(k), () => dancer?.CastFromHelper(M5sActions.LetsDance, at: new Placement(Vector3.Zero, east ? MathF.PI / 2f : -MathF.PI / 2f)));
        }
        world.Events.Add(GetDown.DanceCastAt, () => dancer?.Cast(ActionId.LetsDance, animationLock: 1.1f));
        for (var p = 0; p < FreakOuts.Length; p++)
        {
            var pair = p;
            world.Events.Add(FreakOuts[p], () => FreakOut(pair));
        }
    }

    private void Wavelength(int hit, SimCharacter member)
        => member.AddStatus(hit < 4 ? StatusId.WavelengthA : StatusId.WavelengthB, FreakOuts[Pair(hit)] - GetDown.Proteans[hit]);

    private void FreakOut(int pair)
    {
        if (world.Party.Get(rolls.Target(pair)) is not { } a || world.Party.Get(rolls.Target(7 - pair)) is not { } b) return;
        if (!a.IsAlive() || !b.IsAlive()) return;
        dancer?.CastFromHelper(M5sActions.MinorFreakOut, at: new Placement((a.Position + b.Position) / 2f, 0f));
        var others = world.Party.ActiveMembers().Where(m => m.IsAlive() && m != a && m != b).ToList();
        var apart = Flat(a.Position - b.Position) > FreakOutRadius;
        foreach (var holder in new[] { a, b })
        {
            if (apart)
                holder.Die(ActionId.FreakOut, "Wavelength: stack with your partner, the A and B whose timers match");
            else if (others.Any(o => Flat(o.Position - holder.Position) <= FreakOutRadius))
                holder.Die(ActionId.FreakOut, "Wavelength: only the two partners may share the stack");
        }
    }

    private static float Flat(Vector3 d) => new Vector2(d.X, d.Z).Length();
}
