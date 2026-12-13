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

namespace AnoMech.Scenarios.M11s.RawSteel;

// Raw Steel Trophy. Axe: a buster the two tanks share, then a 6y spread on every non-tank.
// Scythe: a 90° cone on each tank (a buster) and a 45° cone on one other player that four share.
// UNVERIFIED: that the axe buster always goes on the main tank (vbm: either of the top two).
public sealed class M11sRawSteelScenario : IScenario<M11sRawSteelRolls>
{
    public string Name => "Raw Steel Trophy";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sRawSteelAi()];

    public const float TrophyAt = 1.0f;
    public const float AxeBusterLands = 9.3f;
    public const float SecondHitLands = 10.4f;

    private SimWorld world = null!;
    private Rolls<M11sRawSteelRolls> rolls = null!;
    private SimEnemy? tyrant;

    public void Run(SimWorld worldParam, Rolls<M11sRawSteelRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sRawSteelRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(TrophyAt, () => tyrant?.Cast(rolls.Axe ? ActionId.RawSteelTrophyAxe : ActionId.RawSteelTrophyScythe, animationLock: 1.1f));

        if (rolls.Axe)
        {
            world.Events.Add(AxeBusterLands, () =>
            {
                if (world.Party.Get(PartyRole.MainTank) is { } tank && tank.IsAlive())
                    tyrant?.CastFromHelper(M11sActions.RawSteelAxeBuster, tank);
            });
            world.Events.Add(SecondHitLands, () =>
            {
                foreach (var member in Alive().Where(m => m is ISimPartyMember p && !p.Role.IsTank()))
                    tyrant?.CastFromHelper(M11sActions.RawSteelAxeImpact, member);
            });
            return;
        }

        world.Events.Add(SecondHitLands, () =>
        {
            foreach (var role in new[] { PartyRole.MainTank, PartyRole.OffTank })
                if (world.Party.Get(role) is { } tank && tank.IsAlive())
                    tyrant?.CastFromHelper(M11sActions.RawSteelScytheBuster, at: Toward(tank));
            if (world.Party.Get(rolls.ScytheThird) is { } third && third.IsAlive())
                tyrant?.CastFromHelper(M11sActions.RawSteelScytheHeavyHitter, at: Toward(third));
        });
    }

    private static Placement Toward(SimCharacter member) => new(Vector3.Zero, MathF.Atan2(member.Position.X, member.Position.Z));

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
