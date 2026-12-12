using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.EnemyActions;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M1s.Mouser.M1sMouserRolls;

namespace AnoMech.Scenarios.M1s.Mouser;

public sealed record MouserPattern(string Label, bool Mirrored) : IRollValue
{
    public static readonly MouserPattern SouthwestHitOnce = new("SW middle tile hit once", false);
    public static readonly MouserPattern SoutheastHitOnce = new("SE middle tile hit once", true);
}

public sealed record EviscerateVariant(string Label, uint CastActionId, EnemyAction Hit, EnemyAction Impact, bool Launches) : IRollValue
{
    public static readonly EviscerateVariant Uppercut = new("Uppercut", M1sConstants.ActionId.ElevateAndEviscerateLaunch,
        M1sActions.ElevateAndEviscerateLaunchHit, M1sActions.ImpactLaunch, true);

    public static readonly EviscerateVariant Smash = new("Smash", M1sConstants.ActionId.ElevateAndEviscerateSmash,
        M1sActions.ElevateAndEviscerateSmashHit, M1sActions.ImpactSmash, false);

    public override string ToString() => Label;
}

public sealed record ShockwaveCorners(string Label, bool Northwest) : IRollValue
{
    public static readonly ShockwaveCorners NorthwestAndSoutheast = new("NW / SE", true);
    public static readonly ShockwaveCorners NortheastAndSouthwest = new("NE / SW", false);
}

// Two patterns of Mouser, mirror images; Copy Cat takes the four of one role group in turn, two
// uppercuts and two smashes in any order; the tiles by two opposite corners rebuild first.
public sealed class M1sMouserRolls : RollsDefinition<M1sMouserRolls>
{
    public static readonly Roll<MouserPattern> Pattern = Roll.AnyOf<MouserPattern>().Ui("Mouser");

    public static readonly Roll<RoleGroup> EviscerateGroup = Roll.SupportsOrDps().Ui("Elevate and Eviscerate on");

    public static readonly Roll<IReadOnlyList<int>> EviscerateOrder = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<IReadOnlyList<EviscerateVariant>> Variants = Roll.Shuffle(
        EviscerateVariant.Uppercut, EviscerateVariant.Uppercut, EviscerateVariant.Smash, EviscerateVariant.Smash);

    public static readonly Roll<ShockwaveCorners> Corners = Roll.AnyOf<ShockwaveCorners>().Ui("Shockwave rebuilds first");
}

public static class M1sMouserRollsExtensions
{
    extension(Rolls<M1sMouserRolls> rolls)
    {
        public MouserPattern Pattern => rolls.Get(Pattern);
        public RoleGroup EviscerateGroup => rolls.Get(EviscerateGroup);
        public IReadOnlyList<EviscerateVariant> Variants => rolls.Get(Variants);
        public ShockwaveCorners Corners => rolls.Get(Corners);

        public IReadOnlyList<PartyRole> EviscerateTargets
            => rolls.Get(EviscerateOrder).Select(i => rolls.EviscerateGroup.Roles[i]).ToList();

        public IReadOnlyList<IReadOnlyList<int>> MouserWaves
            => M1sConstants.MouserWaves
                .Select(wave => (IReadOnlyList<int>)wave.Select(t => rolls.Pattern.Mirrored ? M1sConstants.Floor.MirrorEastWest(t) : t).ToList())
                .ToList();

        public IReadOnlyList<int> FastRebuildTiles
            => rolls.Corners.Northwest ? [0x00, 0x01, 0x0E, 0x0F] : [0x02, 0x03, 0x0C, 0x0D];
    }
}
