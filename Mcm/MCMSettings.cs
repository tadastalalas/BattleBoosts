using BattleBoosts.Core;
using BattleBoosts.Data;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace BattleBoosts.Mcm;

// Compiled into BattleBoosts.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
// Property names are released MCM save keys: never rename them.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "BattleBoostsSettings";
    private const string SaveFormat = "json2";
    private const string WholeNumberFormat = "0";
    private const string OneDecimalFormat = "0.0";
    private const string TwoDecimalFormat = "0.00";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    #region Main settings
    [SettingPropertyBool(Texts.Ids.EnableThisModification, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableThisModificationHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public bool EnableThisModification { get; set; } = ModConfiguration.EnableThisModificationDefault;

    [SettingPropertyText(Texts.Ids.CheerKey, Order = 1, RequireRestart = false, HintText = Texts.Ids.CheerKeyHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public string CheerKey { get; set; } = ModConfiguration.CheerKeyDefault;

    [SettingPropertyText(Texts.Ids.CheerControllerKey, Order = 2, RequireRestart = false, HintText = Texts.Ids.CheerControllerKeyHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public string CheerControllerKey { get; set; } = ModConfiguration.CheerControllerKeyDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.BoostDurationSetting, ModConfiguration.BoostDurationMin, ModConfiguration.BoostDurationMax, OneDecimalFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.BoostDurationHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public float BoostDuration { get; set; } = ModConfiguration.BoostDurationDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.BoostCooldownSetting, ModConfiguration.BoostCooldownMin, ModConfiguration.BoostCooldownMax, OneDecimalFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.BoostCooldownHint)]
    [SettingPropertyGroup(Texts.Ids.GroupMain, GroupOrder = 0)]
    public float BoostCooldown { get; set; } = ModConfiguration.BoostCooldownDefault;
    #endregion

    #region AI Boosting
    [SettingPropertyBool(Texts.Ids.EnableAIBoosting, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableAIBoostingHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAIBoosting, GroupOrder = 1)]
    public bool EnableAIBoosting { get; set; } = ModConfiguration.EnableAIBoostingDefault;

    [SettingPropertyBool(Texts.Ids.AnnounceFriendlyAIBoosts, Order = 1, RequireRestart = false, HintText = Texts.Ids.AnnounceFriendlyAIBoostsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAIBoosting, GroupOrder = 1)]
    public bool AnnounceFriendlyAIBoosts { get; set; } = ModConfiguration.AnnounceFriendlyAIBoostsDefault;

    [SettingPropertyBool(Texts.Ids.AnnounceEnemyAIBoosts, Order = 2, RequireRestart = false, HintText = Texts.Ids.AnnounceEnemyAIBoostsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAIBoosting, GroupOrder = 1)]
    public bool AnnounceEnemyAIBoosts { get; set; } = ModConfiguration.AnnounceEnemyAIBoostsDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.AIBoostDecisionChance, ModConfiguration.AIBoostDecisionChanceMin, ModConfiguration.AIBoostDecisionChanceMax, TwoDecimalFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.AIBoostDecisionChanceHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAIBoosting, GroupOrder = 1)]
    public float AIBoostDecisionChance { get; set; } = ModConfiguration.AIBoostDecisionChanceDefault;
    #endregion

    #region Personality (Traits)
    [SettingPropertyInteger(Texts.Ids.TraitInfluenceStrength, ModConfiguration.TraitInfluenceStrengthMin, ModConfiguration.TraitInfluenceStrengthMax, WholeNumberFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.TraitInfluenceStrengthHint)]
    [SettingPropertyGroup(Texts.Ids.GroupPersonalityTraits, GroupOrder = 1)]
    public int TraitInfluenceStrength { get; set; } = ModConfiguration.TraitInfluenceStrengthDefault;
    #endregion

    #region Boost Benefits
    [SettingPropertyInteger(Texts.Ids.MaxMoraleGain, ModConfiguration.MaxMoraleGainMin, ModConfiguration.MaxMoraleGainMax, WholeNumberFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.MaxMoraleGainHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostBenefits, GroupOrder = 2)]
    public int MaxMoraleGain { get; set; } = ModConfiguration.MaxMoraleGainDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.HealthRegenerationAmount, ModConfiguration.HealthRegenerationAmountMin, ModConfiguration.HealthRegenerationAmountMax, OneDecimalFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.HealthRegenerationAmountHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostBenefits, GroupOrder = 2)]
    public float HealthRegenerationAmount { get; set; } = ModConfiguration.HealthRegenerationAmountDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.HealthRegenerationInterval, ModConfiguration.HealthRegenerationIntervalMin, ModConfiguration.HealthRegenerationIntervalMax, OneDecimalFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.HealthRegenerationIntervalHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostBenefits, GroupOrder = 2)]
    public float HealthRegenerationInterval { get; set; } = ModConfiguration.HealthRegenerationIntervalDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MaxBoostBonusMultiplier, ModConfiguration.MaxBoostBonusMultiplierMin, ModConfiguration.MaxBoostBonusMultiplierMax, TwoDecimalFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.MaxBoostBonusMultiplierHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostBenefits, GroupOrder = 2)]
    public float MaxBoostBonusMultiplier { get; set; } = ModConfiguration.MaxBoostBonusMultiplierDefault;
    #endregion

    #region Boost Conditions: General
    [SettingPropertyInteger(Texts.Ids.SkillLevelForMaximumBoost, ModConfiguration.SkillLevelForMaximumBoostMin, ModConfiguration.SkillLevelForMaximumBoostMax, WholeNumberFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.SkillLevelForMaximumBoostHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsGeneral, GroupOrder = 3)]
    public int SkillLevelForMaximumBoost { get; set; } = ModConfiguration.SkillLevelForMaximumBoostDefault;
    #endregion

    #region Boost Conditions: Attack Damage, Attack Speed & Defence
    [SettingPropertyFloatingInteger(Texts.Ids.EnemyDistanceInfantry, ModConfiguration.EnemyDistanceMin, ModConfiguration.EnemyDistanceMax, OneDecimalFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnemyDistanceInfantryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsCombat, GroupOrder = 4)]
    public float AttackDamageBoostMaxEnemyDistance { get; set; } = ModConfiguration.AttackDamageBoostMaxEnemyDistanceDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.EnemyDistanceCavalry, ModConfiguration.EnemyDistanceMin, ModConfiguration.EnemyDistanceMax, OneDecimalFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.EnemyDistanceCavalryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsCombat, GroupOrder = 4)]
    public float AttackDamageBoostMaxEnemyDistanceCavalry { get; set; } = ModConfiguration.AttackDamageBoostMaxEnemyDistanceCavalryDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.EnemyDistanceArchers, ModConfiguration.EnemyDistanceMin, ModConfiguration.EnemyDistanceMax, OneDecimalFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.EnemyDistanceArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsCombat, GroupOrder = 4)]
    public float AttackDamageBoostMaxEnemyDistanceRanged { get; set; } = ModConfiguration.AttackDamageBoostMaxEnemyDistanceRangedDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.EnemyDistanceMountedArchers, ModConfiguration.EnemyDistanceMin, ModConfiguration.EnemyDistanceMax, OneDecimalFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.EnemyDistanceMountedArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsCombat, GroupOrder = 4)]
    public float AttackDamageBoostMaxEnemyDistanceMountedArchers { get; set; } = ModConfiguration.AttackDamageBoostMaxEnemyDistanceMountedArchersDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.RangedTroopRatio, ModConfiguration.TroopRatioMin, ModConfiguration.TroopRatioMax, TwoDecimalFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.RangedTroopRatioHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsCombat, GroupOrder = 4)]
    public float AttackDamageBoostRangedTroopRatioThreshold { get; set; } = ModConfiguration.AttackDamageBoostRangedTroopRatioThresholdDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MountedArcherTroopRatio, ModConfiguration.TroopRatioMin, ModConfiguration.TroopRatioMax, TwoDecimalFormat, Order = 5, RequireRestart = false, HintText = Texts.Ids.MountedArcherTroopRatioHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsCombat, GroupOrder = 4)]
    public float AttackDamageBoostMountedArcherTroopRatioThreshold { get; set; } = ModConfiguration.AttackDamageBoostMountedArcherTroopRatioThresholdDefault;
    #endregion

    #region Boost Conditions: Movement Speed
    [SettingPropertyFloatingInteger(Texts.Ids.MinimumEnemyDistanceInfantry, ModConfiguration.MinimumEnemyDistanceMin, ModConfiguration.MinimumEnemyDistanceMax, OneDecimalFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.MinimumEnemyDistanceInfantryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMovementSpeed, GroupOrder = 7)]
    public float MovementSpeedBoostMinimumEnemyDistance { get; set; } = ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.EnemyRadiusInfantry, ModConfiguration.EnemyRadiusMin, ModConfiguration.EnemyRadiusMax, OneDecimalFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.EnemyRadiusInfantryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMovementSpeed, GroupOrder = 7)]
    public float MovementSpeedBoostEnemyRadius { get; set; } = ModConfiguration.MovementSpeedBoostEnemyRadiusDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MinimumEnemyDistanceCavalry, ModConfiguration.MinimumEnemyDistanceMin, ModConfiguration.MinimumEnemyDistanceMax, OneDecimalFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.MinimumEnemyDistanceCavalryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMovementSpeed, GroupOrder = 7)]
    public float MovementSpeedBoostMinimumEnemyDistanceCavalry { get; set; } = ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceCavalryDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.EnemyRadiusCavalry, ModConfiguration.EnemyRadiusMin, ModConfiguration.EnemyRadiusMax, OneDecimalFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.EnemyRadiusCavalryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMovementSpeed, GroupOrder = 7)]
    public float MovementSpeedBoostEnemyRadiusCavalry { get; set; } = ModConfiguration.MovementSpeedBoostEnemyRadiusCavalryDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MinimumEnemyDistanceArchers, ModConfiguration.MinimumEnemyDistanceMin, ModConfiguration.MinimumEnemyDistanceMax, OneDecimalFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.MinimumEnemyDistanceArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMovementSpeed, GroupOrder = 7)]
    public float MovementSpeedBoostMinimumEnemyDistanceRanged { get; set; } = ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceRangedDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.EnemyRadiusArchers, ModConfiguration.EnemyRadiusMin, ModConfiguration.EnemyRadiusMax, OneDecimalFormat, Order = 5, RequireRestart = false, HintText = Texts.Ids.EnemyRadiusArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMovementSpeed, GroupOrder = 7)]
    public float MovementSpeedBoostEnemyRadiusRanged { get; set; } = ModConfiguration.MovementSpeedBoostEnemyRadiusRangedDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MinimumEnemyDistanceMountedArchers, ModConfiguration.MinimumEnemyDistanceMin, ModConfiguration.MinimumEnemyDistanceMax, OneDecimalFormat, Order = 6, RequireRestart = false, HintText = Texts.Ids.MinimumEnemyDistanceMountedArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMovementSpeed, GroupOrder = 7)]
    public float MovementSpeedBoostMinimumEnemyDistanceMountedArchers { get; set; } = ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceMountedArchersDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.EnemyRadiusMountedArchers, ModConfiguration.EnemyRadiusMin, ModConfiguration.EnemyRadiusMax, OneDecimalFormat, Order = 7, RequireRestart = false, HintText = Texts.Ids.EnemyRadiusMountedArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMovementSpeed, GroupOrder = 7)]
    public float MovementSpeedBoostEnemyRadiusMountedArchers { get; set; } = ModConfiguration.MovementSpeedBoostEnemyRadiusMountedArchersDefault;
    #endregion

    #region Boost Conditions: Morale
    [SettingPropertyFloatingInteger(Texts.Ids.MoraleThreshold, ModConfiguration.MoraleBoostMoraleThresholdMin, ModConfiguration.MoraleBoostMoraleThresholdMax, OneDecimalFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.MoraleThresholdHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMorale, GroupOrder = 8)]
    public float MoraleBoostMoraleThreshold { get; set; } = ModConfiguration.MoraleBoostMoraleThresholdDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.GeneralSafeDistance, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.GeneralSafeDistanceHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMorale, GroupOrder = 8)]
    public float MoraleBoostGeneralSafeDistance { get; set; } = ModConfiguration.MoraleBoostGeneralSafeDistanceDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.CaptainSafeDistanceInfantry, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.CaptainSafeDistanceInfantryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMorale, GroupOrder = 8)]
    public float MoraleBoostCaptainMinSafeDistance { get; set; } = ModConfiguration.MoraleBoostCaptainMinSafeDistanceDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.CaptainSafeDistanceCavalry, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.CaptainSafeDistanceCavalryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMorale, GroupOrder = 8)]
    public float MoraleBoostCaptainMinSafeDistanceCavalry { get; set; } = ModConfiguration.MoraleBoostCaptainMinSafeDistanceCavalryDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.CaptainSafeDistanceArchers, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.CaptainSafeDistanceArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMorale, GroupOrder = 8)]
    public float MoraleBoostCaptainMinSafeDistanceArchers { get; set; } = ModConfiguration.MoraleBoostCaptainMinSafeDistanceArchersDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.CaptainSafeDistanceMountedArchers, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 5, RequireRestart = false, HintText = Texts.Ids.CaptainSafeDistanceMountedArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsMorale, GroupOrder = 8)]
    public float MoraleBoostCaptainMinSafeDistanceMountedArchers { get; set; } = ModConfiguration.MoraleBoostCaptainMinSafeDistanceMountedArchersDefault;
    #endregion

    #region Boost Conditions: Health Regeneration
    [SettingPropertyFloatingInteger(Texts.Ids.WoundedTroopRatio, ModConfiguration.HealthRegenerationWoundedTroopRatioThresholdMin, ModConfiguration.HealthRegenerationWoundedTroopRatioThresholdMax, TwoDecimalFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.WoundedTroopRatioHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsHealthRegeneration, GroupOrder = 9)]
    public float HealthRegenerationWoundedTroopRatioThreshold { get; set; } = ModConfiguration.HealthRegenerationWoundedTroopRatioThresholdDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MinimumSafeDistanceInfantry, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.MinimumSafeDistanceInfantryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsHealthRegeneration, GroupOrder = 9)]
    public float HealthRegenerationBoostMinSafeDistance { get; set; } = ModConfiguration.HealthRegenerationBoostMinSafeDistanceDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MinimumSafeDistanceCavalry, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.MinimumSafeDistanceCavalryHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsHealthRegeneration, GroupOrder = 9)]
    public float HealthRegenerationBoostMinSafeDistanceCavalry { get; set; } = ModConfiguration.HealthRegenerationBoostMinSafeDistanceCavalryDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MinimumSafeDistanceArchers, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.MinimumSafeDistanceArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsHealthRegeneration, GroupOrder = 9)]
    public float HealthRegenerationBoostMinSafeDistanceRanged { get; set; } = ModConfiguration.HealthRegenerationBoostMinSafeDistanceRangedDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.MinimumSafeDistanceMountedArchers, ModConfiguration.SafeDistanceMin, ModConfiguration.SafeDistanceMax, OneDecimalFormat, Order = 4, RequireRestart = false, HintText = Texts.Ids.MinimumSafeDistanceMountedArchersHint)]
    [SettingPropertyGroup(Texts.Ids.GroupConditionsHealthRegeneration, GroupOrder = 9)]
    public float HealthRegenerationBoostMinSafeDistanceMountedArchers { get; set; } = ModConfiguration.HealthRegenerationBoostMinSafeDistanceMountedArchersDefault;
    #endregion

    #region Boost Refills
    [SettingPropertyBool(Texts.Ids.EnableKillRewards, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableKillRewardsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostRefills, GroupOrder = 10)]
    public bool EnableKillRewards { get; set; } = ModConfiguration.EnableKillRewardsDefault;

    [SettingPropertyInteger(Texts.Ids.KillsRequiredForAIBoost, ModConfiguration.KillsRequiredMin, ModConfiguration.KillsRequiredMax, WholeNumberFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.KillsRequiredForAIBoostHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostRefills, GroupOrder = 10)]
    public int KillsRequiredForAIBoost { get; set; } = ModConfiguration.KillsRequiredForAIBoostDefault;

    [SettingPropertyInteger(Texts.Ids.KillsRequiredForPlayerBoost, ModConfiguration.KillsRequiredMin, ModConfiguration.KillsRequiredMax, WholeNumberFormat, Order = 2, RequireRestart = false, HintText = Texts.Ids.KillsRequiredForPlayerBoostHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostRefills, GroupOrder = 10)]
    public int KillsRequiredForPlayerBoost { get; set; } = ModConfiguration.KillsRequiredForPlayerBoostDefault;

    [SettingPropertyInteger(Texts.Ids.MaxUsesPerBoostType, ModConfiguration.MaxUsesPerBoostTypeMin, ModConfiguration.MaxUsesPerBoostTypeMax, WholeNumberFormat, Order = 3, RequireRestart = false, HintText = Texts.Ids.MaxUsesPerBoostTypeHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostRefills, GroupOrder = 10)]
    public int MaxUsesPerBoostType { get; set; } = ModConfiguration.MaxUsesPerBoostTypeDefault;

    [SettingPropertyBool(Texts.Ids.AnnounceAIHeroKillBonus, Order = 4, RequireRestart = false, HintText = Texts.Ids.AnnounceAIHeroKillBonusHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostRefills, GroupOrder = 10)]
    public bool AnnounceAIHeroKillBonus { get; set; } = ModConfiguration.AnnounceAIHeroKillBonusDefault;
    #endregion

    #region Formation Captain Assignment
    [SettingPropertyBool(Texts.Ids.AdoptIBFormationCaptains, Order = 0, RequireRestart = false, HintText = Texts.Ids.AdoptIBFormationCaptainsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFormationCaptains, GroupOrder = 11)]
    public bool AdoptIBFormationCaptains { get; set; } = ModConfiguration.AdoptIBFormationCaptainsDefault;

    [SettingPropertyBool(Texts.Ids.AssignFallbackFormationCaptains, Order = 1, RequireRestart = false, HintText = Texts.Ids.AssignFallbackFormationCaptainsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFormationCaptains, GroupOrder = 11)]
    public bool AssignFallbackFormationCaptains { get; set; } = ModConfiguration.AssignFallbackFormationCaptainsDefault;
    #endregion

    #region Boost Icons
    [SettingPropertyBool(Texts.Ids.EnableBoostIcons, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnableBoostIconsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostIcons, GroupOrder = 12)]
    public bool EnableBoostIcons { get; set; } = ModConfiguration.EnableBoostIconsDefault;

    [SettingPropertyFloatingInteger(Texts.Ids.BoostIconMaxOpacity, ModConfiguration.BoostIconMaxOpacityMin, ModConfiguration.BoostIconMaxOpacityMax, TwoDecimalFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.BoostIconMaxOpacityHint)]
    [SettingPropertyGroup(Texts.Ids.GroupBoostIcons, GroupOrder = 12)]
    public float BoostIconMaxOpacity { get; set; } = ModConfiguration.BoostIconMaxOpacityDefault;
    #endregion

    #region Technical settings
    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LogForPlayerOnly, Order = 0, RequireRestart = false, HintText = Texts.Ids.LogForPlayerOnlyHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 13)]
    public bool LogForPlayerOnly { get; set; } = ModConfiguration.LogForPlayerOnlyDefault;

    [SettingPropertyBool(Texts.Ids.InfiniteBoosts, Order = 1, RequireRestart = false, HintText = Texts.Ids.InfiniteBoostsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 13)]
    public bool InfiniteBoosts { get; set; } = ModConfiguration.InfiniteBoostsDefault;

    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 2, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 13)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
    #endregion
}
