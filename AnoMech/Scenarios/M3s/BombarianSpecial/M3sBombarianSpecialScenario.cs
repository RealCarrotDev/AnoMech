using System;
using System.Collections.Generic;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M3s.M3sConstants;

namespace AnoMech.Scenarios.M3s.BombarianSpecial;

// M3S second Doping Draught: Octoboom or Quadroboom Bombarian Special. Six raidwides, with a circle
// out of the middle after the fifth and a donut after it, then a circle in the middle that pushes
// everyone ten yalms out, and a spread (Octo) or partner stacks on one role group (Quadro). Only the
// diagonals leave room for the push in the square arena.
public sealed class M3sBombarianSpecialScenario : IScenario<M3sBombarianSpecialRolls>
{
    public string Name => "Bombarian Special";
    public IPhase Phase => M3sZone.BruteBomber;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M3sBombarianSpecialAi()];

    public const float SpecialAt = 2.00f;
    public const float OutAt = SpecialAt + 15.8f;
    public const float InAt = SpecialAt + 18.3f;
    public const float PushAt = SpecialAt + 26.5f;
    public const float BoomAt = PushAt + 3.6f;

    private SimWorld world = null!;
    private Rolls<M3sBombarianSpecialRolls> rolls = null!;
    private SimEnemy? bomber;

    public void Run(SimWorld worldParam, Rolls<M3sBombarianSpecialRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M3sBombarianSpecialRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => bomber = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.BruteBomber,
            NameId: BNpcNameId.BruteBomber,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(SpecialAt, Special);
        world.Events.Add(BoomAt, Boom);
    }

    private void Special()
    {
        bomber?.Cast(rolls.Octoboom ? ActionId.OctoboomBombarianSpecial : ActionId.QuadroboomBombarianSpecial, animationLock: 1.1f);
        var middle = new Placement(Vector3.Zero, 0f);
        foreach (var raidwide in M3sActions.SpecialRaidwides)
            bomber?.CastFromHelper(raidwide, at: middle);
        bomber?.CastFromHelper(M3sActions.SpecialOut, at: middle);
        bomber?.CastFromHelper(M3sActions.SpecialIn, at: middle);
        bomber?.CastFromHelper(M3sActions.SpecialMiddle, at: middle);
        bomber?.CastFromHelper(M3sActions.SpecialKnockback, at: middle);
    }

    private void Boom()
    {
        var roles = rolls.Octoboom ? Enum.GetValues<PartyRole>() : rolls.PairGroup.Roles;
        var action = rolls.Octoboom ? M3sActions.BombariboomSpread : M3sActions.BombariboomPair;
        foreach (var role in roles)
            if (world.Party.Get(role) is { } member && member.IsAlive())
                bomber?.CastFromHelper(action, member, at: member.Placement());
    }
}
