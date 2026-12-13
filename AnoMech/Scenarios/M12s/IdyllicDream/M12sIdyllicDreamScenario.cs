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
using static AnoMech.Scenarios.M12s.M12sConstants;

namespace AnoMech.Scenarios.M12s.IdyllicDream;

// Lindwurm II, Idyllic Dream: the stored Replication 3. Three clones start casting: one 12 north and one 12
// south fire two 90° cones each (one pair east-west, the other north-south) and one 4.5 off the middle a
// 10y point-blank. Twisted Vision stores them before they go off; about half a minute later the next
// Twisted Vision brings them back and they fire at once, so the safe spots must be remembered.
// Timings and positions from FFLogs vD268VxTrPX9dFKf fight 12.
// UNVERIFIED: that the point-blank clone can be north of the middle. Not modelled: Replication 4, the
// meteor platforms and towers, and the rest of Idyllic Dream between the two casts.
public sealed class M12sIdyllicDreamScenario : IScenario<M12sIdyllicDreamRolls>
{
    public string Name => "Lindwurm II: Idyllic Dream stored clones";
    public IPhase Phase => M12sZone.LindwurmII;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sIdyllicDreamAi()];

    public const float ClonesCastAt = 0f;
    public const float StoredAt = 3.96f;
    public const float ReturnAt = 29.64f;
    public const float KickLands = 34.06f;
    public const float GushersLand = 34.28f;

    public const float CloneZ = 12f, KickZ = 4.5f, KickRadius = 10f;
    public static readonly float GusherHalfAngle = MathF.PI / 4f;
    public const float GusherLength = 60f;

    private SimWorld world = null!;
    private Rolls<M12sIdyllicDreamRolls> rolls = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sIdyllicDreamRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sIdyllicDreamRolls>>)AiStrats[idx]).Run(rolls, world);

        var sideways = new Vector2(0f, rolls.Sideways * CloneZ);
        var straight = new Vector2(0f, -rolls.Sideways * CloneZ);
        var kick = new Vector2(0f, rolls.Kick * KickZ);

        world.Events.Add(0.00f, () => lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.LindwurmII, NameId: BNpcNameId.LindwurmII, Level: Level, Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(ClonesCastAt, () =>
        {
            lindwurm?.Cast(ActionId.TwistedVision, animationLock: 1.1f);
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.PowerGusherHorizontal), at: Spot(sideways, MathF.PI / 2f));
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.PowerGusherVertical), at: Spot(straight, 0f));
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.CloneSnakingKick), at: Spot(kick, 0f));
        });
        world.Events.Add(ReturnAt, () => lindwurm?.Cast(ActionId.TwistedVision, animationLock: 1.1f));
        world.Events.Add(KickLands, () =>
        {
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.CloneSnakingKickHit), at: Spot(kick, 0f));
            foreach (var member in Alive().Where(m => Vector2.Distance(Flat(m), kick) <= KickRadius))
                member.Die(ActionId.CloneSnakingKickHit, "the clone just off the middle stored a 10y point-blank: remember it and stay away");
        });
        world.Events.Add(GushersLand, () =>
        {
            foreach (var (source, axis) in new[] { (sideways, new Vector2(1f, 0f)), (straight, new Vector2(0f, 1f)) })
            {
                foreach (var dir in new[] { axis, -axis })
                    lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.PowerGusher), at: Spot(source, MathF.Atan2(dir.X, dir.Y)));
                foreach (var member in Alive())
                {
                    var off = Flat(member) - source;
                    var len = off.Length();
                    if (len > 0.01f && len <= GusherLength && MathF.Abs(Vector2.Dot(off / len, axis)) >= MathF.Cos(GusherHalfAngle))
                        member.Die(ActionId.PowerGusher, "Power Gusher: one clone stored east-west cones and the other north-south: remember both and stand where neither reaches");
                }
            }
        });
    }

    private static Placement Spot(Vector2 at, float rotation) => new(new Vector3(at.X, 0f, at.Y), rotation);

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
