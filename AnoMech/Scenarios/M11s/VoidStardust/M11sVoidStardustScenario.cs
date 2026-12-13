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

namespace AnoMech.Scenarios.M11s.VoidStardust;

// Void Stardust: from the middle, three sets of Cometite (6y circles) drop under every player two
// seconds apart, then Comet hits everyone (6y spread) or Crushing Comet stacks on a healer.
public sealed class M11sVoidStardustScenario : IScenario<M11sVoidStardustRolls>
{
    public string Name => "Void Stardust";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sVoidStardustAi()];

    public const float VoidCastAt = 0.8f;
    public static readonly float[] CometiteLands = [8.9f, 10.9f, 12.9f];
    public const float CometLands = 14.9f;

    private const float CometiteCast = 3.0f;
    private const float CometCast = 5.0f;
    private const float CastShortfall = 0.3f;

    public static float CometiteMarked(int set) => CometiteLands[set] - CometiteCast + CastShortfall;

    private SimWorld world = null!;
    private Rolls<M11sVoidStardustRolls> rolls = null!;
    private SimEnemy? tyrant;

    public void Run(SimWorld worldParam, Rolls<M11sVoidStardustRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sVoidStardustRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(VoidCastAt, () => tyrant?.Cast(ActionId.VoidStardust, animationLock: 1.1f));
        for (var set = 0; set < CometiteLands.Length; set++)
            world.Events.Add(CometiteMarked(set), () =>
            {
                foreach (var member in Alive())
                    tyrant?.CastFromHelper(M11sActions.Cometite, at: member.Placement());
            });
        world.Events.Add(CometLands - CometCast + CastShortfall, () =>
        {
            if (rolls.Spread)
                foreach (var member in Alive())
                    tyrant?.CastFromHelper(M11sActions.CometSpread, member);
            else if (world.Party.Get(rolls.StackOn) is { } healer && healer.IsAlive())
                tyrant?.CastFromHelper(M11sActions.CrushingCometStack, healer);
        });
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
