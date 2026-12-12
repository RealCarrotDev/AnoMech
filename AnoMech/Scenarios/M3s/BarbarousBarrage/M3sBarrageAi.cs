using System.Numerics;
using AnoMech.Core.Game.Party;

namespace AnoMech.Scenarios.M3s.BarbarousBarrage;

public static class M3sBarrageAi
{
    private const float FourTowerKnock = 23f;
    private const float FourTowerOvershoot = 0.9f;
    private const float CornerInset = 0.3f;

    public static bool TanksAndMelee(PartyRole role) => role.IsTank() || role is PartyRole.MeleeDpsA or PartyRole.MeleeDpsB;

    public static Vector3 FourTower(bool northSouth, PartyRole role) => M3sBarrage.FourTowers(northSouth)[TanksAndMelee(role) ? 0 : 1];

    public static Vector3 Corner(bool northSouth, PartyRole role)
    {
        var tower = FourTower(northSouth, role);
        var facing = Vector3.Normalize(-tower);
        var left = new Vector3(facing.Z, 0f, -facing.X);
        var side = role.IsDps() ? -left : left;
        return -tower + side * M3sBarrage.TowerOffset;
    }

    public static Vector3 FourTowerSpot(bool northSouth, PartyRole role)
    {
        var tower = FourTower(northSouth, role);
        var toCorner = Corner(northSouth, role) - tower;
        var stand = toCorner.Length() - FourTowerKnock + FourTowerOvershoot;
        return tower + Vector3.Normalize(toCorner) * stand;
    }

    public static Vector3 CornerSpot(bool northSouth, PartyRole role)
    {
        var corner = Corner(northSouth, role);
        return corner - Vector3.Normalize(corner) * CornerInset;
    }
}
