using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using Scenario = AnoMech.Scenarios.M10s.HotAerial.M10sHotAerialScenario;

namespace AnoMech.Scenarios.M10s.HotAerial;

public sealed class M10sHotAerialAi : IScenarioAi<Rolls<M10sHotAerialRolls>>
{
    public string Name => "Fire team baits in order tank, healer, melee, ranged, alternating north-east and south-east; each steps back toward the middle once hit, the next goes out once the one before has baited";

    private static readonly Vector2 Waiting = new(-2f, 0f);
    private static readonly Vector2 WaterTeam = new(-14f, 0f);

    private static readonly Dictionary<PartyRole, (Vector2 Bait, Vector2 After)> Fire = new()
    {
        [PartyRole.OffTank] = (new(14f, -14f), new(-3f, -3f)),
        [PartyRole.ShieldHealer] = (new(11f, 11f), new(-3f, 3f)),
        [PartyRole.MeleeDpsB] = (new(4f, -17f), new(-2f, -4f)),
        [PartyRole.CasterDps] = (new(4f, 17f), new(-2f, 4f)),
    };

    public void Run(Rolls<M10sHotAerialRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        ai.Move(0.5f, () => ByRole(role => role switch
        {
            PartyRole.OffTank or PartyRole.ShieldHealer => Fire[role].Bait,
            _ when Scenario.FireTeam.Contains(role) => Waiting,
            _ => WaterTeam,
        }), jitter: 0.2f, sprint: true);

        for (var jump = 0; jump < Scenario.FireTeam.Length; jump++)
        {
            var baited = Scenario.FireTeam[jump];
            var next = jump + 2 < Scenario.FireTeam.Length ? Scenario.FireTeam[jump + 2] : (PartyRole?)null;
            ai.Move(Scenario.JumpsLand[jump] + 0.1f, () => ByRole(role =>
                role == baited ? Fire[role].After : role == next ? Fire[role].Bait : (Vector2?)null), jitter: 0.2f, sprint: true);
        }
    }

    private static IAiMove ByRole(Func<PartyRole, Vector2?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(at).ToArray()).NaturalOrder();
}
