using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Map;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.AetherialConversion;

// M4S Aetherial Conversion: Wicked Thunder stores fire or water in her tails, one side then the
// other. Tail Thrust then sets them off at the red dots ten yalms either side of the middle: fire
// bursts round the dot, water knocks everyone away from it.
public sealed class M4sAetherialConversionScenario : IScenario<M4sAetherialConversionRolls>
{
    public string Name => "Aetherial Conversion into Tail Thrust";
    public IPhase Phase => M4sSecondZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sAetherialConversionAi()];

    public const float ConversionAt = 2.00f;
    public const float TailThrustAt = 12.13f;
    public const float FirstSwitch = 18.18f;
    public const float SecondThrust = 21.22f;
    public const float SecondSwitch = 22.25f;
    public const float DotOffset = 10f;

    private const float CastShortfall = 0.3f;
    private const float SwitchCast = 1f;

    private SimWorld world = null!;
    private Rolls<M4sAetherialConversionRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sAetherialConversionRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sAetherialConversionRolls>>)AiStrats[idx]).Run(rolls, world);

        var fire = rolls.Fire;
        var west = rolls.WestFirst;
        world.Events.Add(0.00f, () =>
        {
            world.EnforceArenaBoundary(new RectArena(-20f, 20f, -15f, 15f));
            witch = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.WickedThunderSecond,
                NameId: BNpcNameId.WickedThunderSecond,
                Level: Level,
                Targetable: true,
                EnemyList: EnemyListMode.Always,
                Placement: new Placement(new Vector3(0f, 0f, -15f), 0f)));
        });
        world.Events.Add(ConversionAt, () => witch?.Cast(
            fire ? (west ? ActionId.AetherialConversionFireWestFirst : ActionId.AetherialConversionFireEastFirst)
                 : (west ? ActionId.AetherialConversionWaterWestFirst : ActionId.AetherialConversionWaterEastFirst), animationLock: 1.1f));
        world.Events.Add(TailThrustAt, () => witch?.Cast(
            fire ? (west ? ActionId.TailThrustFireWest : ActionId.TailThrustFireEast)
                 : (west ? ActionId.TailThrustWaterWest : ActionId.TailThrustWaterEast), animationLock: 1.1f));
        world.Events.Add(FirstSwitch - SwitchCast + CastShortfall, () => Switch(rolls.FirstSide));
        world.Events.Add(SecondThrust, () => witch?.Cast(
            fire ? (west ? ActionId.TailThrustSecondFireEast : ActionId.TailThrustSecondFireWest)
                 : (west ? ActionId.TailThrustSecondWaterEast : ActionId.TailThrustSecondWaterWest), animationLock: 1.1f));
        world.Events.Add(SecondSwitch - SwitchCast + CastShortfall, () => Switch(-rolls.FirstSide));
    }

    private void Switch(float side)
        => witch?.CastFromHelper(rolls.Fire ? M4sActions.SwitchOfFlame : M4sActions.SwitchOfTides, at: new Placement(new Vector3(side * DotOffset, 0f, 0f), 0f));
}
