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

namespace AnoMech.Scenarios.M12s.BloodMana;

// Lindwurm II, Blood Mana into Blood Wakening and Netherworld. With the guide's soaks, each black hole
// (10 west and east of the middle) has swallowed one bowtie and one round shape per wave: in each wave one
// hole fires east-west cones and a donut (safe within 5, off its cones) while the other fires north-south
// cones and an 8y circle, and in the second wave they swap. Then Netherworld Near or Far drops a 6y stack
// on the player nearest to (or furthest from) Lindwurm, which only the four Mutation Beta players may share.
// Timings from FFLogs vD268VxTrPX9dFKf fight 12, shapes from the VBM module.
// UNVERIFIED: the shapes moving into the holes and the soaks that slow them are not simulated (the
// result is rolled), and Mutation Alpha taking any other hit is not judged.
public sealed class M12sBloodManaScenario : IScenario<M12sBloodManaRolls>
{
    public string Name => "Lindwurm II: Blood Wakening and Netherworld";
    public IPhase Phase => M12sZone.LindwurmII;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M12sBloodManaAi()];

    public const float WakeningAt = 0f;
    public static readonly float[] WavesAt = [4.76f, 9.82f];
    public const float NetherworldCastAt = 9.15f;
    public const float StackLands = 15.42f;

    public const float HoleX = 10f;
    public const float WaterRadius = 8f, DonutInner = 5f;
    public static readonly float BowtieHalfAngle = MathF.PI / 3f;
    public const float BowtieLength = 40f;
    public const float StackRadius = 6f;

    private SimWorld world = null!;
    private Rolls<M12sBloodManaRolls> rolls = null!;
    private SimEnemy? lindwurm;

    public void Run(SimWorld worldParam, Rolls<M12sBloodManaRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M12sBloodManaRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () =>
        {
            lindwurm = world.SpawnEnemy(new EnemySpawnConfig(
                BNpcBaseId: BNpcBaseId.LindwurmII, NameId: BNpcNameId.LindwurmII, Level: Level, Targetable: true,
                Placement: new Placement(Vector3.Zero, MathF.PI)));
            foreach (var role in Enum.GetValues<PartyRole>())
                world.Party.Get(role)?.AddStatus(rolls.IsBeta(role) ? StatusId.MutationBeta : StatusId.MutationAlpha, 30f);
        });
        world.Events.Add(WakeningAt, () => lindwurm?.Cast(ActionId.BloodWakening, animationLock: 1.1f));

        for (var w = 0; w < WavesAt.Length; w++)
        {
            var side = w == 0 ? rolls.First : -rolls.First;
            world.Events.Add(WavesAt[w], () => Wave(new Vector2(side * HoleX, 0f), new Vector2(-side * HoleX, 0f)));
        }

        world.Events.Add(NetherworldCastAt, () => lindwurm?.Cast(rolls.Near ? ActionId.NetherworldNear : ActionId.NetherworldFar, animationLock: 1.1f));
        world.Events.Add(StackLands, () =>
        {
            var living = Alive();
            var ordered = living.OrderBy(m => Flat(m).Length()).ToList();
            var target = rolls.Near ? ordered.FirstOrDefault() : ordered.LastOrDefault();
            if (target is null) return;
            lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.WailingWave), at: target.Placement());
            var inside = living.Where(m => Vector2.Distance(Flat(m), Flat(target)) <= StackRadius).ToList();
            foreach (var member in inside.Where(m => m.HasStatus(StatusId.MutationAlpha)))
                member.Die(ActionId.WailingWave, "Netherworld: Mutation Alpha must not share the stack: only the four Betas take it");
            if (inside.Count(m => m.HasStatus(StatusId.MutationBeta)) < 4)
                foreach (var member in inside.Where(m => m.IsAlive()))
                    member.Die(ActionId.WailingWave, "Netherworld: all four Betas share the stack, under Lindwurm for Near and far in front for Far");
        });
    }

    private void Wave(Vector2 sideways, Vector2 straight)
    {
        lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.SidewaysFireII), at: Spot(sideways, MathF.PI / 2f));
        lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.LindwurmsAeroIII), at: Spot(sideways, 0f));
        lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.StraightforwardThunderII), at: Spot(straight, 0f));
        lindwurm?.CastFromHelper(M12sActions.Visual(ActionId.LindwurmsWaterIII), at: Spot(straight, 0f));
        foreach (var member in Alive())
        {
            var p = Flat(member);
            if (Vector2.Distance(p, sideways) > DonutInner)
                member.Die(ActionId.LindwurmsAeroIII, "the donut covers everything but 5 round its black hole: stand next to that hole");
            else if (InBowtie(p, sideways, new Vector2(1f, 0f)))
                member.Die(ActionId.SidewaysFireII, "Sideways Fire cleaves east and west of its hole: stand north or south of it");
            else if (Vector2.Distance(p, straight) <= WaterRadius)
                member.Die(ActionId.LindwurmsWaterIII, "Lindwurm's Water III covers 8 round its hole");
            else if (InBowtie(p, straight, new Vector2(0f, 1f)))
                member.Die(ActionId.StraightforwardThunderII, "Straightforward Thunder cleaves north and south of its hole");
        }
    }

    private static bool InBowtie(Vector2 p, Vector2 hole, Vector2 axis)
    {
        var off = p - hole;
        var len = off.Length();
        return len > 0.01f && len <= BowtieLength && MathF.Abs(Vector2.Dot(off / len, axis)) >= MathF.Cos(BowtieHalfAngle);
    }

    private static Placement Spot(Vector2 at, float rotation) => new(new Vector3(at.X, 0f, at.Y), rotation);

    private static Vector2 Flat(SimCharacter member) => new(member.Position.X, member.Position.Z);

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();
}
