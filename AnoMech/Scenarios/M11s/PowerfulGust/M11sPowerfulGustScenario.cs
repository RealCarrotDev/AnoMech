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

namespace AnoMech.Scenarios.M11s.PowerfulGust;

// Powerful Gust, after Assault Apex: the last four weapons leave tornadoes near the cardinals, and
// each cones (90°) the two players nearest to it. Tornado positions from FFLogs tfgDFL4vWjhm7GwV
// fight 5. UNVERIFIED: that they always land there.
public sealed class M11sPowerfulGustScenario : IScenario<M11sPowerfulGustRolls>
{
    public string Name => "Powerful Gust";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sPowerfulGustAi()];

    public static readonly Vector2[] Tornadoes = [new(0f, -12f), new(10.6f, 0.1f), new(-1.4f, 12.1f), new(-8.9f, -0.85f)];
    public const float GustLands = 7.3f;

    private SimWorld world = null!;
    private SimEnemy? tyrant;

    public void Run(SimWorld worldParam, Rolls<M11sPowerfulGustRolls> rolls, int? selectedAi)
    {
        world = worldParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sPowerfulGustRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(GustLands, () =>
        {
            var living = Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
            foreach (var tornado in Tornadoes)
                foreach (var member in living.OrderBy(m => Vector2.Distance(new Vector2(m.Position.X, m.Position.Z), tornado)).Take(2))
                {
                    var toward = new Vector2(member.Position.X, member.Position.Z) - tornado;
                    tyrant?.CastFromHelper(M11sActions.PowerfulGust, at: new Placement(new Vector3(tornado.X, 0f, tornado.Y), MathF.Atan2(toward.X, toward.Y)));
                }
        });
    }
}
