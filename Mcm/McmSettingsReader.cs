using BattleBoosts.Core;
using BattleBoosts.Data;
using TaleWorlds.InputSystem;

namespace BattleBoosts.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool EnableThisModification() => MCMSettings.Instance?.EnableThisModification ?? ModConfiguration.EnableThisModificationDefault;

    internal override string CheerKey() => MCMSettings.Instance?.CheerKey ?? ModConfiguration.CheerKeyDefault;

    internal override string CheerControllerKey() => MCMSettings.Instance?.CheerControllerKey ?? ModConfiguration.CheerControllerKeyDefault;

    internal override float BoostDuration() => MCMSettings.Instance?.BoostDuration ?? ModConfiguration.BoostDurationDefault;

    internal override float BoostCooldown() => MCMSettings.Instance?.BoostCooldown ?? ModConfiguration.BoostCooldownDefault;

    internal override bool EnableAIBoosting() => MCMSettings.Instance?.EnableAIBoosting ?? ModConfiguration.EnableAIBoostingDefault;

    internal override bool AnnounceFriendlyAIBoosts() => MCMSettings.Instance?.AnnounceFriendlyAIBoosts ?? ModConfiguration.AnnounceFriendlyAIBoostsDefault;

    internal override bool AnnounceEnemyAIBoosts() => MCMSettings.Instance?.AnnounceEnemyAIBoosts ?? ModConfiguration.AnnounceEnemyAIBoostsDefault;

    internal override float AIBoostDecisionChance() => MCMSettings.Instance?.AIBoostDecisionChance ?? ModConfiguration.AIBoostDecisionChanceDefault;

    internal override int TraitInfluenceStrength() => MCMSettings.Instance?.TraitInfluenceStrength ?? ModConfiguration.TraitInfluenceStrengthDefault;

    internal override int MaxMoraleGain() => MCMSettings.Instance?.MaxMoraleGain ?? ModConfiguration.MaxMoraleGainDefault;

    internal override float HealthRegenerationAmount() => MCMSettings.Instance?.HealthRegenerationAmount ?? ModConfiguration.HealthRegenerationAmountDefault;

    internal override float HealthRegenerationInterval() => MCMSettings.Instance?.HealthRegenerationInterval ?? ModConfiguration.HealthRegenerationIntervalDefault;

    internal override float MaxBoostBonusMultiplier() => MCMSettings.Instance?.MaxBoostBonusMultiplier ?? ModConfiguration.MaxBoostBonusMultiplierDefault;

    internal override int SkillLevelForMaximumBoost() => MCMSettings.Instance?.SkillLevelForMaximumBoost ?? ModConfiguration.SkillLevelForMaximumBoostDefault;

    internal override float AttackDamageBoostMaxEnemyDistance() => MCMSettings.Instance?.AttackDamageBoostMaxEnemyDistance ?? ModConfiguration.AttackDamageBoostMaxEnemyDistanceDefault;

    internal override float AttackDamageBoostMaxEnemyDistanceCavalry() => MCMSettings.Instance?.AttackDamageBoostMaxEnemyDistanceCavalry ?? ModConfiguration.AttackDamageBoostMaxEnemyDistanceCavalryDefault;

    internal override float AttackDamageBoostMaxEnemyDistanceRanged() => MCMSettings.Instance?.AttackDamageBoostMaxEnemyDistanceRanged ?? ModConfiguration.AttackDamageBoostMaxEnemyDistanceRangedDefault;

    internal override float AttackDamageBoostMaxEnemyDistanceMountedArchers() => MCMSettings.Instance?.AttackDamageBoostMaxEnemyDistanceMountedArchers ?? ModConfiguration.AttackDamageBoostMaxEnemyDistanceMountedArchersDefault;

    internal override float AttackDamageBoostRangedTroopRatioThreshold() => MCMSettings.Instance?.AttackDamageBoostRangedTroopRatioThreshold ?? ModConfiguration.AttackDamageBoostRangedTroopRatioThresholdDefault;

    internal override float AttackDamageBoostMountedArcherTroopRatioThreshold() => MCMSettings.Instance?.AttackDamageBoostMountedArcherTroopRatioThreshold ?? ModConfiguration.AttackDamageBoostMountedArcherTroopRatioThresholdDefault;

    internal override float MovementSpeedBoostMinimumEnemyDistance() => MCMSettings.Instance?.MovementSpeedBoostMinimumEnemyDistance ?? ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceDefault;

    internal override float MovementSpeedBoostEnemyRadius() => MCMSettings.Instance?.MovementSpeedBoostEnemyRadius ?? ModConfiguration.MovementSpeedBoostEnemyRadiusDefault;

    internal override float MovementSpeedBoostMinimumEnemyDistanceCavalry() => MCMSettings.Instance?.MovementSpeedBoostMinimumEnemyDistanceCavalry ?? ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceCavalryDefault;

    internal override float MovementSpeedBoostEnemyRadiusCavalry() => MCMSettings.Instance?.MovementSpeedBoostEnemyRadiusCavalry ?? ModConfiguration.MovementSpeedBoostEnemyRadiusCavalryDefault;

    internal override float MovementSpeedBoostMinimumEnemyDistanceRanged() => MCMSettings.Instance?.MovementSpeedBoostMinimumEnemyDistanceRanged ?? ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceRangedDefault;

    internal override float MovementSpeedBoostEnemyRadiusRanged() => MCMSettings.Instance?.MovementSpeedBoostEnemyRadiusRanged ?? ModConfiguration.MovementSpeedBoostEnemyRadiusRangedDefault;

    internal override float MovementSpeedBoostMinimumEnemyDistanceMountedArchers() => MCMSettings.Instance?.MovementSpeedBoostMinimumEnemyDistanceMountedArchers ?? ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceMountedArchersDefault;

    internal override float MovementSpeedBoostEnemyRadiusMountedArchers() => MCMSettings.Instance?.MovementSpeedBoostEnemyRadiusMountedArchers ?? ModConfiguration.MovementSpeedBoostEnemyRadiusMountedArchersDefault;

    internal override float MoraleBoostMoraleThreshold() => MCMSettings.Instance?.MoraleBoostMoraleThreshold ?? ModConfiguration.MoraleBoostMoraleThresholdDefault;

    internal override float MoraleBoostGeneralSafeDistance() => MCMSettings.Instance?.MoraleBoostGeneralSafeDistance ?? ModConfiguration.MoraleBoostGeneralSafeDistanceDefault;

    internal override float MoraleBoostCaptainMinSafeDistance() => MCMSettings.Instance?.MoraleBoostCaptainMinSafeDistance ?? ModConfiguration.MoraleBoostCaptainMinSafeDistanceDefault;

    internal override float MoraleBoostCaptainMinSafeDistanceCavalry() => MCMSettings.Instance?.MoraleBoostCaptainMinSafeDistanceCavalry ?? ModConfiguration.MoraleBoostCaptainMinSafeDistanceCavalryDefault;

    internal override float MoraleBoostCaptainMinSafeDistanceArchers() => MCMSettings.Instance?.MoraleBoostCaptainMinSafeDistanceArchers ?? ModConfiguration.MoraleBoostCaptainMinSafeDistanceArchersDefault;

    internal override float MoraleBoostCaptainMinSafeDistanceMountedArchers() => MCMSettings.Instance?.MoraleBoostCaptainMinSafeDistanceMountedArchers ?? ModConfiguration.MoraleBoostCaptainMinSafeDistanceMountedArchersDefault;

    internal override float HealthRegenerationWoundedTroopRatioThreshold() => MCMSettings.Instance?.HealthRegenerationWoundedTroopRatioThreshold ?? ModConfiguration.HealthRegenerationWoundedTroopRatioThresholdDefault;

    internal override float HealthRegenerationBoostMinSafeDistance() => MCMSettings.Instance?.HealthRegenerationBoostMinSafeDistance ?? ModConfiguration.HealthRegenerationBoostMinSafeDistanceDefault;

    internal override float HealthRegenerationBoostMinSafeDistanceCavalry() => MCMSettings.Instance?.HealthRegenerationBoostMinSafeDistanceCavalry ?? ModConfiguration.HealthRegenerationBoostMinSafeDistanceCavalryDefault;

    internal override float HealthRegenerationBoostMinSafeDistanceRanged() => MCMSettings.Instance?.HealthRegenerationBoostMinSafeDistanceRanged ?? ModConfiguration.HealthRegenerationBoostMinSafeDistanceRangedDefault;

    internal override float HealthRegenerationBoostMinSafeDistanceMountedArchers() => MCMSettings.Instance?.HealthRegenerationBoostMinSafeDistanceMountedArchers ?? ModConfiguration.HealthRegenerationBoostMinSafeDistanceMountedArchersDefault;

    internal override bool EnableKillRewards() => MCMSettings.Instance?.EnableKillRewards ?? ModConfiguration.EnableKillRewardsDefault;

    internal override int KillsRequiredForAIBoost() => MCMSettings.Instance?.KillsRequiredForAIBoost ?? ModConfiguration.KillsRequiredForAIBoostDefault;

    internal override int KillsRequiredForPlayerBoost() => MCMSettings.Instance?.KillsRequiredForPlayerBoost ?? ModConfiguration.KillsRequiredForPlayerBoostDefault;

    internal override int MaxUsesPerBoostType() => MCMSettings.Instance?.MaxUsesPerBoostType ?? ModConfiguration.MaxUsesPerBoostTypeDefault;

    internal override bool AnnounceAIHeroKillBonus() => MCMSettings.Instance?.AnnounceAIHeroKillBonus ?? ModConfiguration.AnnounceAIHeroKillBonusDefault;

    internal override bool AdoptIBFormationCaptains() => MCMSettings.Instance?.AdoptIBFormationCaptains ?? ModConfiguration.AdoptIBFormationCaptainsDefault;

    internal override bool AssignFallbackFormationCaptains() => MCMSettings.Instance?.AssignFallbackFormationCaptains ?? ModConfiguration.AssignFallbackFormationCaptainsDefault;

    internal override bool EnableBoostIcons() => MCMSettings.Instance?.EnableBoostIcons ?? ModConfiguration.EnableBoostIconsDefault;

    internal override float BoostIconMaxOpacity() => MCMSettings.Instance?.BoostIconMaxOpacity ?? ModConfiguration.BoostIconMaxOpacityDefault;

    internal override bool LogForPlayerOnly() => MCMSettings.Instance?.LogForPlayerOnly ?? ModConfiguration.LogForPlayerOnlyDefault;

    internal override bool InfiniteBoosts() => MCMSettings.Instance?.InfiniteBoosts ?? ModConfiguration.InfiniteBoostsDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
