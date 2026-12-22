using BattleBoosts.Data;

namespace BattleBoosts.Boosts;

internal readonly record struct CategoryDistances(float Infantry, float Cavalry, float Archers, float MountedArchers)
{
    public float Get(TroopCategory category) => category switch
    {
        TroopCategory.Cavalry        => Cavalry,
        TroopCategory.Archers        => Archers,
        TroopCategory.MountedArchers => MountedArchers,
        _                            => Infantry,
    };
}