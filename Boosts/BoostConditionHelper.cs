using BattleBoosts.Core;
using BattleBoosts.Data;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts;

internal static class BoostConditionHelper
{
    // Attack Damage, Attack Speed and Defence: the enemy is close enough (settings group "Attack Damage, Attack Speed & Defence").
    public static bool IsCombatConditionMet(Agent leader)
    {
        CategoryDistances thresholds = new(
            ModSettings.AttackDamageBoostMaxEnemyDistance,
            ModSettings.AttackDamageBoostMaxEnemyDistanceCavalry,
            ModSettings.AttackDamageBoostMaxEnemyDistanceRanged,
            ModSettings.AttackDamageBoostMaxEnemyDistanceMountedArchers);

        RatioGate ratioGate = new(ModSettings.AttackDamageBoostRangedTroopRatioThreshold, ModSettings.AttackDamageBoostMountedArcherTroopRatioThreshold);
        return IsMaxDistanceConditionMet(leader, thresholds, ratioGate);
    }

    public static bool IsMaxDistanceConditionMet(Agent leader, CategoryDistances thresholds, RatioGate? ratioGate = null)
    {
        Team? team = leader.Team;
        if (team != null && team.GeneralAgent == leader)
            return IsGeneralMaxDistanceConditionMet(team, thresholds, ratioGate);
        Formation? formation = leader.GetCaptainedFormation();
        return formation != null && formation.IsClosestEnemyFormationWithin(thresholds.Get(formation.GetTroopCategory()));
    }

    private static bool IsGeneralMaxDistanceConditionMet(Team team, CategoryDistances thresholds, RatioGate? ratioGate)
    {
        Formation? infantry = team.GetBiggestFormation(TroopCategory.Infantry);
        if (infantry != null && infantry.IsClosestEnemyFormationWithin(thresholds.Infantry))
            return true;

        Formation? cavalry = team.GetBiggestFormation(TroopCategory.Cavalry);
        if (cavalry != null && cavalry.IsClosestEnemyFormationWithin(thresholds.Cavalry))
            return true;

        if ((ratioGate == null || team.GetTroopRatio(TroopCategory.Archers) > ratioGate.Value.ArchersRatioThreshold)
            && team.AnyFormationSatisfies(TroopCategory.Archers, f => f.IsClosestEnemyFormationWithin(thresholds.Archers)))
            return true;

        if ((ratioGate == null || team.GetTroopRatio(TroopCategory.MountedArchers) > ratioGate.Value.MountedArchersRatioThreshold)
            && team.AnyFormationSatisfies(TroopCategory.MountedArchers, f => f.IsClosestEnemyFormationWithin(thresholds.MountedArchers)))
            return true;

        return false;
    }

    public static bool IsRangeBandConditionMet(Agent leader, CategoryRanges thresholds)
    {
        Team? team = leader.Team;
        if (team != null && team.GeneralAgent == leader)
            return IsGeneralRangeBandConditionMet(team, thresholds);
        Formation? formation = leader.GetCaptainedFormation();
        return formation != null && IsInMovementRangeBand(formation, thresholds.Get(formation.GetTroopCategory()));
    }

    private static bool IsGeneralRangeBandConditionMet(Team team, CategoryRanges thresholds)
    {
        Formation? infantry = team.GetBiggestFormation(TroopCategory.Infantry);
        if (infantry != null && IsInMovementRangeBand(infantry, thresholds.Infantry))
            return true;

        Formation? cavalry = team.GetBiggestFormation(TroopCategory.Cavalry);
        if (cavalry != null && IsInMovementRangeBand(cavalry, thresholds.Cavalry))
            return true;

        if (team.AnyFormationSatisfies(TroopCategory.Archers, f => IsInMovementRangeBand(f, thresholds.Archers)))
            return true;

        if (team.AnyFormationSatisfies(TroopCategory.MountedArchers, f => IsInMovementRangeBand(f, thresholds.MountedArchers)))
            return true;

        return false;
    }

    private static bool IsInMovementRangeBand(Formation formation, CategoryRange range) =>
        formation.IsMoving() && formation.IsClosestEnemyFormationInRange(range.Min, range.Max);

    public static bool IsHealthRegenConditionMet(Agent leader, CategoryDistances minSafeDistances, float woundedRatioThreshold)
    {
        Team? team = leader.Team;
        if (team != null && team.GeneralAgent == leader)
            return IsGeneralHealthRegenConditionMet(team, minSafeDistances, woundedRatioThreshold);
        Formation? formation = leader.GetCaptainedFormation();
        return formation != null && IsHealthRegenBranchMet(formation, minSafeDistances.Get(formation.GetTroopCategory()), woundedRatioThreshold);
    }

    private static bool IsGeneralHealthRegenConditionMet(Team team, CategoryDistances minSafeDistances, float woundedRatioThreshold)
    {
        Formation? infantry = team.GetBiggestFormation(TroopCategory.Infantry);
        if (infantry != null && IsHealthRegenBranchMet(infantry, minSafeDistances.Infantry, woundedRatioThreshold))
            return true;

        if (team.AnyFormationSatisfies(TroopCategory.Cavalry, f => IsHealthRegenBranchMet(f, minSafeDistances.Cavalry, woundedRatioThreshold)))
            return true;

        if (team.AnyFormationSatisfies(TroopCategory.Archers, f => IsHealthRegenBranchMet(f, minSafeDistances.Archers, woundedRatioThreshold)))
            return true;

        if (team.AnyFormationSatisfies(TroopCategory.MountedArchers, f => IsHealthRegenBranchMet(f, minSafeDistances.MountedArchers, woundedRatioThreshold)))
            return true;

        return false;
    }

    private static bool IsHealthRegenBranchMet(Formation formation, float minSafeDistance, float woundedRatioThreshold) =>
        formation.GetWoundedTroopRatio() >= woundedRatioThreshold
        && formation.IsSafeFromClosestEnemyFormation(minSafeDistance, excludeMountedArcherEnemies: true);
}