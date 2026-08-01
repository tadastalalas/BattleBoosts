using BattleBoosts.Enums;

namespace BattleBoosts.Boosts
{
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

    internal readonly record struct CategoryRange(float Min, float Max);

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

    internal readonly record struct RatioGate(float ArchersRatioThreshold, float MountedArchersRatioThreshold);
}