using System.Collections.Generic;
using System.Linq;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using static AnoMech.Scenarios.M4s.IonCluster.M4sIonClusterRolls;

namespace AnoMech.Scenarios.M4s.IonCluster;

// Positron goes to one tank, one healer and two DPS. Each Electron Stream gives each side a current,
// a collider and two conductors; UNVERIFIED: both sides' currents are always the same kind, and all
// four conductors too (the guide's static spots only work that way).
public sealed class M4sIonClusterRolls : RollsDefinition<M4sIonClusterRolls>
{
    public static readonly Roll<bool> AimRight = Roll.Bool().Ui("Cannon spares the east column");

    public static readonly Roll<bool> PositronMainTank = Roll.Bool().Ui("Positron on the main tank");

    public static readonly Roll<bool> PositronShieldHealer = Roll.Bool().Ui("Positron on the shield healer");

    public static readonly Roll<IReadOnlyList<int>> DpsCharges = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<bool> FirstPositronNorth = Roll.Bool().Ui("Stream 1: positron north");
    public static readonly Roll<bool> FirstRemote = Roll.Bool().Ui("Stream 1: remote currents");
    public static readonly Roll<bool> FirstRoundhouse = Roll.Bool().Ui("Stream 1: roundhouse conductors");
    public static readonly Roll<IReadOnlyList<int>> FirstPositronJobs = Roll.Shuffle(0, 1, 2, 3);
    public static readonly Roll<IReadOnlyList<int>> FirstNegatronJobs = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<bool> SecondPositronNorth = Roll.Bool().Ui("Stream 2: positron north");
    public static readonly Roll<bool> SecondRemote = Roll.Bool().Ui("Stream 2: remote currents");
    public static readonly Roll<bool> SecondRoundhouse = Roll.Bool().Ui("Stream 2: roundhouse conductors");
    public static readonly Roll<IReadOnlyList<int>> SecondPositronJobs = Roll.Shuffle(0, 1, 2, 3);
    public static readonly Roll<IReadOnlyList<int>> SecondNegatronJobs = Roll.Shuffle(0, 1, 2, 3);

    public static readonly Roll<bool> ThirdPositronNorth = Roll.Bool().Ui("Stream 3: positron north");
    public static readonly Roll<bool> ThirdRemote = Roll.Bool().Ui("Stream 3: remote currents");
    public static readonly Roll<bool> ThirdRoundhouse = Roll.Bool().Ui("Stream 3: roundhouse conductors");
    public static readonly Roll<IReadOnlyList<int>> ThirdPositronJobs = Roll.Shuffle(0, 1, 2, 3);
    public static readonly Roll<IReadOnlyList<int>> ThirdNegatronJobs = Roll.Shuffle(0, 1, 2, 3);

    internal static readonly Roll<bool>[] PositronNorths = [FirstPositronNorth, SecondPositronNorth, ThirdPositronNorth];
    internal static readonly Roll<bool>[] Remotes = [FirstRemote, SecondRemote, ThirdRemote];
    internal static readonly Roll<bool>[] Roundhouses = [FirstRoundhouse, SecondRoundhouse, ThirdRoundhouse];
    internal static readonly Roll<IReadOnlyList<int>>[] PositronJobs = [FirstPositronJobs, SecondPositronJobs, ThirdPositronJobs];
    internal static readonly Roll<IReadOnlyList<int>>[] NegatronJobs = [FirstNegatronJobs, SecondNegatronJobs, ThirdNegatronJobs];
}

public enum IonJob { Current, Collider, Conductor }

public static class M4sIonClusterRollsExtensions
{
    extension(Rolls<M4sIonClusterRolls> rolls)
    {
        public bool AimRight => rolls.Get(AimRight);
        public bool PositronNorth(int stream) => rolls.Get(PositronNorths[stream]);
        public bool Remote(int stream) => rolls.Get(Remotes[stream]);
        public bool Roundhouse(int stream) => rolls.Get(Roundhouses[stream]);

        public bool Positron(PartyRole role) => role switch
        {
            PartyRole.MainTank => rolls.Get(PositronMainTank),
            PartyRole.OffTank => !rolls.Get(PositronMainTank),
            PartyRole.ShieldHealer => rolls.Get(PositronShieldHealer),
            PartyRole.RegenHealer => !rolls.Get(PositronShieldHealer),
            _ => rolls.Get(DpsCharges).Take(2).Contains(RoleGroup.Dps.Roles.ToList().IndexOf(role)),
        };

        public IReadOnlyList<PartyRole> Group(bool positron)
            => System.Enum.GetValues<PartyRole>().Where(r => rolls.Positron(r) == positron).ToList();

        public IonJob Job(int stream, PartyRole role)
        {
            var positron = rolls.Positron(role);
            var order = rolls.Get(positron ? PositronJobs[stream] : NegatronJobs[stream]);
            var slot = order.ToList().IndexOf(rolls.Group(positron).ToList().IndexOf(role));
            return slot switch { 0 => IonJob.Current, 1 => IonJob.Collider, _ => IonJob.Conductor };
        }

        public float Side(int stream, PartyRole role) => rolls.Positron(role) == rolls.PositronNorth(stream) ? 1f : -1f;
    }
}
