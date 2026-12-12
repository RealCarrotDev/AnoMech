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
using static AnoMech.Scenarios.M11s.M11sConstants;

namespace AnoMech.Scenarios.M11s.AssaultEvolved;

// Trophy Weapons into Assault Evolved: the Tyrant dashes to three spots in turn and strikes with the
// axe (circle, then a party stack), the scythe (donut, then a cleave at everyone) or the sword (a cross
// along the dash, then a line stack on each healer).
public sealed class M11sAssaultEvolvedScenario : IScenario<M11sAssaultEvolvedRolls>
{
    public string Name => "Trophy Weapons: Assault Evolved";
    public IPhase Phase => M11sZone.Tyrant;

    public IReadOnlyList<IScenarioAi> AiStrats => [new M11sAssaultEvolvedAi()];

    public static readonly float[] AssaultStarts = [8.25f, 13.38f, 18.5f];
    public const float AssaultCast = 2.0f;
    public const float FollowUpLead = 0.3f;

    private SimWorld world = null!;
    private Rolls<M11sAssaultEvolvedRolls> rolls = null!;
    private SimEnemy? tyrant;

    public void Run(SimWorld worldParam, Rolls<M11sAssaultEvolvedRolls> rollsParam, int? selectedAi)
    {
        world = worldParam;
        rolls = rollsParam;
        if (selectedAi is { } idx && idx < AiStrats.Count)
            ((IScenarioAi<Rolls<M11sAssaultEvolvedRolls>>)AiStrats[idx]).Run(rolls, world);

        world.Events.Add(0.00f, () => tyrant = world.SpawnEnemy(new EnemySpawnConfig(
            BNpcBaseId: BNpcBaseId.Tyrant,
            NameId: BNpcNameId.Tyrant,
            Level: Level,
            Targetable: true,
            Placement: new Placement(Vector3.Zero, MathF.PI))));
        world.Events.Add(2.00f, () => tyrant?.Cast(ActionId.AssaultEvolved, animationLock: 1.1f));
        for (var step = 0; step < AssaultStarts.Length; step++)
        {
            var s = step;
            var weapon = rolls.Order[s];
            var landing = rolls.Landing(s);
            var dash = rolls.DashDirection(s);
            var facing = MathF.Atan2(dash.X, dash.Z);
            world.Events.Add(AssaultStarts[s], () =>
            {
                tyrant?.TeleportTo(new Placement(landing, facing));
                tyrant?.Cast(weapon.Dash, animationLock: 0.6f);
                tyrant?.CastFromHelper(weapon.Assault, at: new Placement(landing, facing));
            });
            world.Events.Add(AssaultStarts[s] + AssaultCast - FollowUpLead, () => FollowUp(weapon, landing));
        }
    }

    private void FollowUp(TrophyWeapon weapon, Vector3 landing)
    {
        if (weapon == TrophyWeapon.Scythe)
            foreach (var member in Alive())
                ConeAt(M11sActions.SweepingVictory, landing, member);
        else if (weapon == TrophyWeapon.Sword)
            foreach (var healer in new[] { PartyRole.ShieldHealer, PartyRole.RegenHealer }.Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList())
                ConeAt(M11sActions.SharpTaste, landing, healer);
        else if (world.Party.Get(PartyRole.ShieldHealer) is { } stack && stack.IsAlive())
            tyrant?.CastFromHelper(M11sActions.HeavyWeight, stack, at: stack.Placement());
    }

    private List<SimCharacter> Alive() =>
        Enum.GetValues<PartyRole>().Select(world.Party.Get).OfType<SimCharacter>().Where(m => m.IsAlive()).ToList();

    private void ConeAt(EnemyAction action, Vector3 from, SimCharacter target)
    {
        var d = target.Position - from;
        tyrant?.CastFromHelper(action, target, at: new Placement(from, MathF.Atan2(d.X, d.Z)));
    }
}
