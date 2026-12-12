using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game;
using AnoMech.Core.Game.Party;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M5s.M5sConstants;

namespace AnoMech.Scenarios.M5s;

// Get Down!, shared by Arcady Night Fever and Encore: Dancing Green alternates a circle and a donut
// eight times, starting with the circle, while a cone takes each player once, supports and DPS by
// turns, and strikes again where it hit one beat later. Times count from the boss's cast at 2.00.
public static class M5sGetDown
{
    public const float FeverAt = 2.00f;
    public static readonly float[] InOut = [7.17f, 9.94f, 12.38f, 14.83f, 17.28f, 19.73f, 22.18f, 24.64f];
    public static readonly float[] Proteans = [7.48f, 9.94f, 12.38f, 14.83f, 17.28f, 19.73f, 22.18f, 24.64f];
    public const float RepeatAfter = 2.59f;
    public static readonly float[] FrogPoints = [8.20f, 10.65f, 13.10f, 15.55f, 18.00f, 20.45f, 22.90f, 25.35f];
    public const float DanceCastAt = 28.78f;
    public const float FirstCleave = 35.60f;

    private const float CastShortfall = 0.3f;
    private const float FirstCast = 5.2f;
    private const float RepeatCast = 2.5f;

    // Supports hold the north half, DPS the south, 45 degrees apart.
    public static float SlotBearing(PartyRole role) => role switch
    {
        PartyRole.RegenHealer => -67.5f,
        PartyRole.MainTank => -22.5f,
        PartyRole.OffTank => 22.5f,
        PartyRole.ShieldHealer => 67.5f,
        PartyRole.PhysRangedDps => 112.5f,
        PartyRole.MeleeDpsA => 157.5f,
        PartyRole.MeleeDpsB => 202.5f,
        _ => 247.5f,
    } * MathF.PI / 180f;

    // The slot beside it in the same half, toward that half's middle.
    public static float NeighbourBearing(PartyRole role)
    {
        var degrees = SlotBearing(role) * 180f / MathF.PI;
        var offset = role.IsDps() ? degrees - 180f : degrees;
        var step = MathF.Abs(offset) > 45f ? -MathF.Sign(offset) * 45f : (offset < 0 ? 45f : -45f);
        return (degrees + step) * MathF.PI / 180f;
    }

    public static IReadOnlyList<SimEnemy> SpawnFrogs(SimWorld world) =>
        Enumerable.Range(0, 8).Select(i => world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Frogtourage,
            NameId: BNpcNameId.Frogtourage,
            Level: Level,
            Targetable: false,
            EnemyList: EnemyListMode.Never,
            Placement: new Placement(new Vector3(-17.5f + 5f * i, 0f, -23f), 0f)))).ToList();

    public static void Schedule(SimWorld world, Func<SimEnemy?> dancer, Func<int, PartyRole> target, Action<int, SimCharacter>? onHit = null)
    {
        world.Events.Add(InOut[0] - FirstCast + CastShortfall, () => dancer()?.CastFromHelper(M5sActions.GetDownFirst, at: new Placement(Vector3.Zero, 0f)));
        for (var k = 1; k < InOut.Length; k++)
        {
            var donut = k % 2 == 1;
            world.Events.Add(InOut[k], () => dancer()?.CastFromHelper(donut ? M5sActions.GetDownDonut : M5sActions.GetDownCircle, at: new Placement(Vector3.Zero, 0f)));
        }
        for (var k = 0; k < Proteans.Length; k++)
        {
            var hit = k;
            world.Events.Add(Proteans[k], () =>
            {
                if (world.Party.Get(target(hit)) is not { } member || !member.IsAlive()) return;
                var aim = new Placement(Vector3.Zero, MathF.Atan2(member.Position.X, member.Position.Z));
                dancer()?.CastFromHelper(M5sActions.GetDownProtean, member, at: aim);
                onHit?.Invoke(hit, member);
                world.Events.Add(RepeatAfter - RepeatCast + CastShortfall, () => dancer()?.CastFromHelper(M5sActions.GetDownRepeat, at: aim));
            });
        }
    }

    public static Vector3 OnBearing(float bearing, float radius) => new(MathF.Sin(bearing) * radius, 0f, -MathF.Cos(bearing) * radius);
}
