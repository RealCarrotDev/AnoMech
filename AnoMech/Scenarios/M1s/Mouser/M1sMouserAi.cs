using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Ai;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Scenarios.Rolls;
using AnoMech.Core.SimObjects;
using static AnoMech.Scenarios.M1s.M1sConstants;

namespace AnoMech.Scenarios.M1s.Mouser;

public sealed class M1sMouserAi(MouserTimings timings, bool second) : IScenarioAi<Rolls<M1sMouserRolls>>
{
    public string Name => second
        ? "Stack south middle, launch within the tile, nails tanks-healers-DPS, light parties into the rebuilt corners"
        : "Stack south middle, launch within the tile, light parties into the rebuilt corners";

    private const int SouthwestMiddle = 0x09;
    private const int SoutheastMiddle = 0x0A;
    private static readonly float[] KnockbackBearings = [10f, 35f, 60f, 80f];
    private const float KnockbackStartRadius = 3f;
    private const float LaunchRunUp = 5f;
    private const float NailsSpreadDegrees = 25f;

    private static readonly PartyRole[] FirstLightParty =
        [PartyRole.MainTank, PartyRole.RegenHealer, PartyRole.MeleeDpsA, PartyRole.PhysRangedDps];

    private Rolls<M1sMouserRolls> rolls = null!;

    public void Run(Rolls<M1sMouserRolls> rollsParam, SimWorld world)
    {
        rolls = rollsParam;
        var ai = new AiManager(world);

        foreach (var (time, tile) in MouserStackMoves())
            ai.Move(time, () => Everyone(Floor.Center(tile)));

        var freshTiles = TilesLeftFreshAfterMouser();
        for (var i = 0; i < timings.EviscerateAt.Length; i++)
        {
            var target = rolls.EviscerateTargets[i];
            var landing = freshTiles[i];
            var launches = rolls.Variants[i].Launches;
            var moveAt = timings.EviscerateAt[i] + 0.2f;
            var nails = second && rolls.Specials[i].IsNails;
            ai.Move(moveAt, () => ByRole(role => role == target ? null : nails ? NailsSpot(StackTileAwayFrom(landing), role) : Floor.Center(StackTileAwayFrom(landing))));
            ai.Move(moveAt, () => ByRole(role => role == target ? LaunchStart(landing, launches) : null), jitter: 0.1f, facing: MathF.PI / 4f);
        }

        ai.Move(timings.ShockwaveAt - 11.89f, () => ByRole(role => KnockbackSpot(role, KnockbackStartRadius)), jitter: 0.05f);
    }

    private IEnumerable<(float Time, int Tile)> MouserStackMoves()
    {
        var waves = rolls.MouserWaves;
        int FirstHit(int tile) => Enumerable.Range(0, waves.Count).First(w => waves[w].Contains(tile));
        var current = FirstHit(SouthwestMiddle) > FirstHit(SoutheastMiddle) ? SouthwestMiddle : SoutheastMiddle;
        yield return (0.5f, current);
        for (var wave = 0; wave < waves.Count; wave++)
        {
            if (!waves[wave].Contains(current)) continue;
            var other = current == SouthwestMiddle ? SoutheastMiddle : SouthwestMiddle;
            var lastHitOnOther = Enumerable.Range(0, wave).LastOrDefault(w => waves[w].Contains(other), -1);
            current = other;
            yield return (lastHitOnOther < 0 ? 0.5f : M1sMouserScenario.HitAt[lastHitOnOther] + 0.2f, current);
        }
    }

    private List<int> TilesMouserCracksOnlyOnce()
        => Enumerable.Range(0, Floor.Count).Where(t => rolls.MouserWaves.Sum(w => w.Count(x => x == t)) == 1).ToList();

    private List<int> TilesLeftFreshAfterMouser()
        => Enumerable.Range(0, Floor.Count).Where(t => IsMiddleRow(t) && !TilesMouserCracksOnlyOnce().Contains(t)).ToList();

    private static int StackTileAwayFrom(int landing)
    {
        var row = Floor.Row(landing) == 1 ? 2 : 1;
        var column = Floor.Column(landing) == 1 ? 2 : 1;
        return Floor.TileOf(row, column);
    }

    private static Vector3 LaunchStart(int landing, bool launches)
    {
        var centre = Floor.Center(landing);
        if (!launches) return centre;
        var diagonal = Vector3.Normalize(new Vector3(1f, 0f, 1f));
        return centre - diagonal * LaunchRunUp;
    }

    private Vector3 KnockbackSpot(PartyRole role, float radius)
    {
        var first = FirstLightParty.Contains(role);
        var lineup = Enum.GetValues<PartyRole>().Where(r => FirstLightParty.Contains(r) == first).ToList();
        var bearing = KnockbackBearings[lineup.IndexOf(role)] * MathF.PI / 180f;
        var west = rolls.Corners.Northwest ? -1f : 1f;
        var spot = new Vector3(west * MathF.Cos(bearing), 0f, -MathF.Sin(bearing)) * radius;
        return first ? spot : -spot;
    }

    private static Vector3 NailsSpot(int tile, PartyRole role)
    {
        var centre = Floor.Center(tile);
        var bearing = MathF.Atan2(centre.X, centre.Z);
        var offset = role.IsTank() ? -NailsSpreadDegrees : role.IsDps() ? NailsSpreadDegrees : 0f;
        var theta = bearing + offset * MathF.PI / 180f;
        return new Vector3(MathF.Sin(theta), 0f, MathF.Cos(theta)) * centre.Length();
    }

    private static IAiMove Everyone(Vector3 spot) => ByRole(_ => spot);

    private static IAiMove ByRole(Func<PartyRole, Vector3?> at) =>
        AiMove.Create(Enum.GetValues<PartyRole>().Select(role => at(role) is { } p ? new Vector2(p.X, p.Z) : (Vector2?)null).ToArray()).NaturalOrder();
}
