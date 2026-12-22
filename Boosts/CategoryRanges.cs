using BattleBoosts.Data;

namespace BattleBoosts.Boosts;

internal readonly record struct CategoryRanges(CategoryRange Infantry, CategoryRange Cavalry, CategoryRange Archers, CategoryRange MountedArchers)
{
    public CategoryRange Get(TroopCategory category) => category switch
    {
        TroopCategory.Cavalry        => Cavalry,
        TroopCategory.Archers        => Archers,
        TroopCategory.MountedArchers => MountedArchers,
        _                            => Infantry,
    };
}