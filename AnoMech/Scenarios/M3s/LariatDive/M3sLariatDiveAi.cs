using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.M3s.LariatDive;

public sealed class M3sLariatDiveAi : IScenarioAi<Rolls<M3sLariatDiveRolls>>
{
    public string Name => "Clock spots for the Lariat, then the far side of the Dive in two rows";

    private const float OutsideCircle = 12f;
    private const float InsideDonut = 3f;
    private const float PairDepth = 9f;
    private const float NearRowDepth = 6f;
    private const float FarRowDepth = 12f;
    private static readonly float[] Columns = [-12f, -4f, 4f, 12f];

    private static readonly Dictionary<PartyRole, float> ClockSpot = new()
    {
        [PartyRole.MainTank] = 0f, [PartyRole.OffTank] = 90f, [PartyRole.ShieldHealer] = 180f, [PartyRole.RegenHealer] = 270f,
        [PartyRole.MeleeDpsA] = 315f, [PartyRole.MeleeDpsB] = 45f, [PartyRole.CasterDps] = 135f, [PartyRole.PhysRangedDps] = 225f,
    };

    private static readonly Dictionary<PartyRole, int> Pair = new()
    {
        [PartyRole.MainTank] = 0, [PartyRole.MeleeDpsA] = 0,
        [PartyRole.OffTank] = 1, [PartyRole.MeleeDpsB] = 1,
        [PartyRole.ShieldHealer] = 2, [PartyRole.CasterDps] = 2,
        [PartyRole.RegenHealer] = 3, [PartyRole.PhysRangedDps] = 3,
    };

    private static readonly float[] PairBearing = [0f, 90f, 180f, 270f];

    public void Run(Rolls<M3sLariatDiveRolls> rolls, SimWorld world)
    {
        var ai = new AiManager(world);
        var radius = rolls.Burning ? InsideDonut : OutsideCircle;
        var spread = rolls.LariatKind.OnEveryone;
        ai.Move(1f, () => ByRole(role => OnBearing(spread ? ClockSpot[role] : PairBearing[Pair[role]], radius)), jitter: 0.2f);

        var wall = rolls.DiveWallBearing;
        var octo = rolls.DiveKind.OnEveryone;
        ai.Move(M3sLariatDiveScenario.DiveAt + 0.6f, () => ByRole(role => octo ? SpreadAwayFrom(wall, role) : PairAwayFrom(wall, role)),
            jitter: 0.2f, sprint: true);
    }

    private static Vector3 SpreadAwayFrom(float wall, PartyRole role)
    {
        var index = (int)role;
        return AwayFrom(wall, Columns[index % 4], index < 4 ? FarRowDepth : NearRowDepth);
    }

    private static Vector3 PairAwayFrom(float wall, PartyRole role) => AwayFrom(wall, Columns[Pair[role]], PairDepth);

    private static Vector3 AwayFrom(float wall, float lateral, float depth)
    {
        var away = new Vector3(-MathF.Sin(wall), 0f, MathF.Cos(wall));
        var side = new Vector3(MathF.Cos(wall), 0f, MathF.Sin(wall));
        return away * depth + side * lateral;
    }

    private static Vector3 OnBearing(float degrees, float radius)
    {
        var r = degrees * MathF.PI / 180f;
        return new Vector3(MathF.Sin(r), 0f, -MathF.Cos(r)) * radius;
    }

    private static IAiMove ByRole(Func<PartyRole, Vector3> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => (Vector2?)new Vector2(at(role).X, at(role).Z)).ToArray()).NaturalOrder();
}
