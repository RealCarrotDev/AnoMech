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

namespace AnoMech.Scenarios.M5s.FinalFloor;

// M5S's last Funky Floor: the checkerboards flash by turns eight times while Quarter or Eighth
// Beats lands, then Inside Out or Outside In, then the other Beats.
public sealed class M5sFinalFloorScenario : IScenario<M5sFinalFloorRolls>
{
    public string Name => "Final Funky Floor with Beats";
    public IPhase Phase => M5sZone.DancingGreen;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M5sFinalFloorAi()];

    public const float FunkyFloorAt = 2.00f;
    public const float FirstFlash = 5.03f;
    public const float FlashEvery = 4.06f;
    public const int Flashes = 8;
    public static readonly float[] BeatsCastAt = [7.70f, 27.93f];
    public static readonly float[] BeatsLand = [12.70f, 32.93f];
    public const float InOutCastAt = 15.80f;
    public const float FirstInOut = 20.88f;
    public const float SecondInOut = 23.33f;

    private const float CastShortfall = 0.3f;
    private const float BeatsCast = 5f;

    public static float Flash(int k) => FirstFlash + k * FlashEvery;

    private SimWorld world = null!;
    private Rolls<M5sFinalFloorRolls> rolls = null!;
    private SimEnemy? dancer;

    public void Run(SimWorld worldParam, Rolls<M5sFinalFloorRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M5sFinalFloorRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => dancer = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.DancingGreen,
            NameId: BNpcNameId.DancingGreen,
            Level: Level,
            Targetable: true,
            EnemyList: EnemyListMode.Always,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(FunkyFloorAt, () => dancer?.Cast(ActionId.FunkyFloor, animationLock: 1.1f));
        for (var k = 0; k < Flashes; k++)
        {
            var flash = k;
            world.Events.Add(Flash(k), () => FlashFloor(flash));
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
        var inOut = rolls.InsideOut;
        world.Events.Add(InOutCastAt, () => dancer?.Cast(inOut ? ActionId.InsideOutVisual : ActionId.OutsideInVisual, animationLock: 1.1f));
        world.Events.Add(FirstInOut, () => dancer?.CastFromHelper(inOut ? M5sActions.InsideOutCircle : M5sActions.OutsideInDonut, at: new Placement(Vector3.Zero, 0f)));
        world.Events.Add(SecondInOut, () => dancer?.CastFromHelper(inOut ? M5sActions.InsideOutDonut : M5sActions.OutsideInCircle, at: new Placement(Vector3.Zero, 0f)));
    }

    private void FlashFloor(int k)
    {
        dancer?.CastFromHelper(M5sActions.FunkyFloorFlash, at: new Placement(Vector3.Zero, 0f));
        var litEven = rolls.LitEven(k);
        foreach (var member in world.Party.ActiveMembers().Where(m => m.IsAlive()).ToList())
            if (M5sFloor.IsEven(member.Position) == litEven)
                member.Die(ActionId.FunkyFloorActivate, "Funky Floor: stand on the tiles that are not lit, and switch colour every flash");
    }
}
