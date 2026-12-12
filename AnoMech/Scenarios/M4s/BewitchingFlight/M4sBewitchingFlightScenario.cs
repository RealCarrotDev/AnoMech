using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M4s.M4sConstants;

namespace AnoMech.Scenarios.M4s.BewitchingFlight;

// M4S Bewitching Flight: from the north wall Wicked Thunder's wings fire five lines down the arena
// while gun batteries on the west wall fire four across it. The wing lines then burst sixteen yalms
// wide, the inner three and the outer two in turn. Electrifying Witch Hunt spreads on one role group,
// giving it Forked Lightning, as the batteries fire again from the east with one more down the middle.
// Witch Hunt then takes the nearest or farthest four, which must be the other role.
public sealed class M4sBewitchingFlightScenario : IScenario<M4sBewitchingFlightRolls>
{
    public string Name => "Bewitching Flight into Electrifying Witch Hunt";
    public IPhase Phase => M4sZone.WickedThunder;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M4sBewitchingFlightAi()];

    public const float FlightAt = 2.00f;
    public const float CrissCross = 8.99f;
    public const float ToCentre = 11.13f;
    public const float FirstBurst = 19.50f;
    public const float ElectrifyingAt = 14.48f;
    public const float SpreadLands = 19.55f;
    public const float SecondElectray = 19.46f;
    public const float WitchHuntAt = 22.63f;
    public const float BaitLands = 27.71f;
    public const float SecondBurst = 27.75f;
    public const float ForkedLands = 28.11f;

    public const float LineSpacing = 8f;
    public const float FirstLine = -17.5f;
    public const float BurstHalfWidth = 8f;
    public const float LineHalfWidth = 2.5f;
    public static readonly float[] Rows = [17.5f, 7.5f, -2.5f, -12.5f];

    private const float CastShortfall = 0.3f;

    private SimWorld world = null!;
    private Rolls<M4sBewitchingFlightRolls> rolls = null!;
    private SimEnemy? witch;

    public void Run(SimWorld worldParam, Rolls<M4sBewitchingFlightRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M4sBewitchingFlightRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => witch = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.WickedThunder,
            NameId: BNpcNameId.WickedThunder,
            Level: Level,
            Targetable: true,
            Placement: new Placement(new Vector3(0f, 0f, -FirstArenaHalfWidth), 0f))));
        world.Events.Add(FlightAt, () => witch?.Cast(rolls.RightHanded ? ActionId.BewitchingFlightRight : ActionId.BewitchingFlightLeft, animationLock: 1.1f));
        world.Events.Add(CrissCross - 7f + CastShortfall, () =>
        {
            foreach (var x in Lines(rolls))
                witch?.CastFromHelper(M4sActions.BewitchingFlightLine, at: new Placement(new Vector3(x, 0f, -FirstArenaHalfWidth), 0f));
        });
        world.Events.Add(CrissCross - 2f + CastShortfall, () => Electray(fromWest: true, middle: false));
        world.Events.Add(ToCentre, () => witch?.TeleportTo(new Placement(Vector3.Zero, 0f)));
        world.Events.Add(FirstBurst - 6f + CastShortfall, () => Burst(rolls.InnerFirst));
        world.Events.Add(ElectrifyingAt, () => witch?.Cast(ActionId.ElectrifyingWitchHunt, animationLock: 1.1f));
        world.Events.Add(SecondElectray - 2f + CastShortfall, () => Electray(fromWest: false, middle: true));
        world.Events.Add(SpreadLands, () => AtRoles(rolls.Forked.Roles, M4sActions.ElectrifyingWitchHuntSpread));
        world.Events.Add(WitchHuntAt, () => witch?.Cast(ActionId.WitchHunt, animationLock: 1.1f));
        world.Events.Add(SecondBurst - 6f + CastShortfall, () => Burst(!rolls.InnerFirst));
        world.Events.Add(BaitLands, Bait);
        world.Events.Add(ForkedLands, () => AtRoles(rolls.Forked.Roles, M4sActions.ForkedLightning));
    }

    public static float[] Lines(Rolls<M4sBewitchingFlightRolls> rolls)
        => Enumerable.Range(0, 5).Select(i => (FirstLine + i * LineSpacing) * rolls.Mirror).ToArray();

    public static float[] Bursting(Rolls<M4sBewitchingFlightRolls> rolls, bool inner)
    {
        var lines = Lines(rolls);
        return inner ? [lines[1], lines[2], lines[3]] : [lines[0], lines[4]];
    }

    private void Burst(bool inner)
    {
        foreach (var x in Bursting(rolls, inner))
            witch?.CastFromHelper(M4sActions.ElectrifyingBurst, at: new Placement(new Vector3(x, 0f, -FirstArenaHalfWidth), 0f));
    }

    private void Electray(bool fromWest, bool middle)
    {
        var wall = fromWest ? -FirstArenaHalfWidth : FirstArenaHalfWidth;
        foreach (var z in Rows)
            witch?.CastFromHelper(M4sActions.Electray, at: new Placement(new Vector3(wall, 0f, z), 0f).Face(new Vector3(-wall, 0f, z)));
        if (middle)
            witch?.CastFromHelper(M4sActions.Electray, at: new Placement(new Vector3(0f, 0f, -FirstArenaHalfWidth), 0f));
    }

    private void AtRoles(IEnumerable<PartyRole> roles, EnemyAction action)
    {
        foreach (var role in roles)
            if (world.Party.Get(role) is { } target && target.IsAlive())
                witch?.CastFromHelper(action, target, at: target.Placement());
    }

    private void Bait()
    {
        var living = world.Party.ActiveMembers().Where(m => m.IsAlive()).OrderBy(m => m.Position.Length()).ToList();
        var baited = rolls.Near ? living.Take(4) : living.Skip(Math.Max(0, living.Count - 4));
        foreach (var target in baited.ToList())
            witch?.CastFromHelper(M4sActions.ElectrifyingWitchHuntBait, target, at: target.Placement());
    }
}
