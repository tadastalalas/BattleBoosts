using System;

namespace BattleBoosts.Data;

// Shape of ModConfiguration.xml and the only place where defaults and ranges live (MCMSettings uses them too).
public class ModConfiguration
{
    #region Main settings
    public const bool EnableThisModificationDefault = true;
    public const string CheerKeyDefault = "V";
    public const string CheerControllerKeyDefault = "ControllerLRight";
    public const float BoostDurationDefault = 30f;
    public const float BoostDurationMin = 5f;
    public const float BoostDurationMax = 120f;
    public const float BoostCooldownDefault = 60f;
    public const float BoostCooldownMin = 10f;
    public const float BoostCooldownMax = 300f;
    #endregion

    #region AI Boosting
    public const bool EnableAIBoostingDefault = true;
    public const bool AnnounceFriendlyAIBoostsDefault = true;
    public const bool AnnounceEnemyAIBoostsDefault = false;
    public const float AIBoostDecisionChanceDefault = 0.40f;
    public const float AIBoostDecisionChanceMin = 0f;
    public const float AIBoostDecisionChanceMax = 1f;
    #endregion

    #region Personality (Traits)
    public const int TraitInfluenceStrengthDefault = 2;
    public const int TraitInfluenceStrengthMin = 0;
    public const int TraitInfluenceStrengthMax = 3;
    #endregion

    #region Boost Benefits
    public const int MaxMoraleGainDefault = 25;
    public const int MaxMoraleGainMin = 1;
    public const int MaxMoraleGainMax = 100;
    public const float HealthRegenerationAmountDefault = 2f;
    public const float HealthRegenerationAmountMin = 1f;
    public const float HealthRegenerationAmountMax = 20f;
    public const float HealthRegenerationIntervalDefault = 5f;
    public const float HealthRegenerationIntervalMin = 1f;
    public const float HealthRegenerationIntervalMax = 30f;
    public const float MaxBoostBonusMultiplierDefault = 1f;
    public const float MaxBoostBonusMultiplierMin = 0f;
    public const float MaxBoostBonusMultiplierMax = 3f;
    #endregion

    #region Boost Conditions: General
    public const int SkillLevelForMaximumBoostDefault = 300;
    public const int SkillLevelForMaximumBoostMin = 50;
    public const int SkillLevelForMaximumBoostMax = 500;
    #endregion

    #region Boost Conditions: Attack Damage, Attack Speed & Defence
    public const float EnemyDistanceMin = 5f;
    public const float EnemyDistanceMax = 500f;
    public const float AttackDamageBoostMaxEnemyDistanceDefault = 20f;
    public const float AttackDamageBoostMaxEnemyDistanceCavalryDefault = 50f;
    public const float AttackDamageBoostMaxEnemyDistanceRangedDefault = 150f;
    public const float AttackDamageBoostMaxEnemyDistanceMountedArchersDefault = 150f;
    public const float TroopRatioMin = 0f;
    public const float TroopRatioMax = 1f;
    public const float AttackDamageBoostRangedTroopRatioThresholdDefault = 0.40f;
    public const float AttackDamageBoostMountedArcherTroopRatioThresholdDefault = 0.30f;
    #endregion

    #region Boost Conditions: Movement Speed
    public const float MinimumEnemyDistanceMin = 0f;
    public const float MinimumEnemyDistanceMax = 500f;
    public const float EnemyRadiusMin = 50f;
    public const float EnemyRadiusMax = 2000f;
    public const float MovementSpeedBoostMinimumEnemyDistanceDefault = 50f;
    public const float MovementSpeedBoostEnemyRadiusDefault = 200f;
    public const float MovementSpeedBoostMinimumEnemyDistanceCavalryDefault = 50f;
    public const float MovementSpeedBoostEnemyRadiusCavalryDefault = 200f;
    public const float MovementSpeedBoostMinimumEnemyDistanceRangedDefault = 30f;
    public const float MovementSpeedBoostEnemyRadiusRangedDefault = 200f;
    public const float MovementSpeedBoostMinimumEnemyDistanceMountedArchersDefault = 50f;
    public const float MovementSpeedBoostEnemyRadiusMountedArchersDefault = 300f;
    #endregion

    #region Boost Conditions: Morale
    public const float MoraleBoostMoraleThresholdDefault = 60f;
    public const float MoraleBoostMoraleThresholdMin = 20f;
    public const float MoraleBoostMoraleThresholdMax = 100f;
    public const float SafeDistanceMin = 0f;
    public const float SafeDistanceMax = 300f;
    public const float MoraleBoostGeneralSafeDistanceDefault = 50f;
    public const float MoraleBoostCaptainMinSafeDistanceDefault = 100f;
    public const float MoraleBoostCaptainMinSafeDistanceCavalryDefault = 100f;
    public const float MoraleBoostCaptainMinSafeDistanceArchersDefault = 100f;
    public const float MoraleBoostCaptainMinSafeDistanceMountedArchersDefault = 50f;
    #endregion

    #region Boost Conditions: Health Regeneration
    public const float HealthRegenerationWoundedTroopRatioThresholdDefault = 0.20f;
    public const float HealthRegenerationWoundedTroopRatioThresholdMin = 0f;
    public const float HealthRegenerationWoundedTroopRatioThresholdMax = 0.6f;
    public const float HealthRegenerationBoostMinSafeDistanceDefault = 150f;
    public const float HealthRegenerationBoostMinSafeDistanceCavalryDefault = 100f;
    public const float HealthRegenerationBoostMinSafeDistanceRangedDefault = 150f;
    public const float HealthRegenerationBoostMinSafeDistanceMountedArchersDefault = 100f;
    #endregion

    #region Boost Refills
    public const bool EnableKillRewardsDefault = true;
    public const int KillsRequiredMin = 1;
    public const int KillsRequiredMax = 20;
    public const int KillsRequiredForAIBoostDefault = 1;
    public const int KillsRequiredForPlayerBoostDefault = 5;
    public const int MaxUsesPerBoostTypeDefault = 5;
    public const int MaxUsesPerBoostTypeMin = 1;
    public const int MaxUsesPerBoostTypeMax = 10;
    public const bool AnnounceAIHeroKillBonusDefault = true;
    #endregion

    #region Formation Captain Assignment
    public const bool AdoptIBFormationCaptainsDefault = true;
    public const bool AssignFallbackFormationCaptainsDefault = true;
    #endregion

    #region Boost Icons
    public const bool EnableBoostIconsDefault = true;
    public const float BoostIconMaxOpacityDefault = 1f;
    public const float BoostIconMaxOpacityMin = 0.1f;
    public const float BoostIconMaxOpacityMax = 1f;
    #endregion

    #region Technical settings
    public const bool LogForPlayerOnlyDefault = false;
    public const bool InfiniteBoostsDefault = false;
    public const bool LoggingEnabledDefault = false;
    #endregion

    public MainSettingsSection MainSettings { get; set; } = new();
    public AIBoostingSection AIBoosting { get; set; } = new();
    public PersonalityTraitsSection PersonalityTraits { get; set; } = new();
    public BoostBenefitsSection BoostBenefits { get; set; } = new();
    public BoostConditionsGeneralSection BoostConditionsGeneral { get; set; } = new();
    public BoostConditionsCombatSection BoostConditionsAttackDamageAttackSpeedDefence { get; set; } = new();
    public BoostConditionsMovementSpeedSection BoostConditionsMovementSpeed { get; set; } = new();
    public BoostConditionsMoraleSection BoostConditionsMorale { get; set; } = new();
    public BoostConditionsHealthRegenerationSection BoostConditionsHealthRegeneration { get; set; } = new();
    public BoostRefillsSection BoostRefills { get; set; } = new();
    public FormationCaptainAssignmentSection FormationCaptainAssignment { get; set; } = new();
    public BoostIconsSection BoostIcons { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp()
    {
        MainSettings.BoostDuration = Clamp(MainSettings.BoostDuration, BoostDurationMin, BoostDurationMax, BoostDurationDefault);
        MainSettings.BoostCooldown = Clamp(MainSettings.BoostCooldown, BoostCooldownMin, BoostCooldownMax, BoostCooldownDefault);

        AIBoosting.AIBoostDecisionChance = Clamp(AIBoosting.AIBoostDecisionChance, AIBoostDecisionChanceMin, AIBoostDecisionChanceMax, AIBoostDecisionChanceDefault);

        PersonalityTraits.TraitInfluenceStrength = Clamp(PersonalityTraits.TraitInfluenceStrength, TraitInfluenceStrengthMin, TraitInfluenceStrengthMax);

        BoostBenefitsSection benefits = BoostBenefits;
        benefits.MaxMoraleGain = Clamp(benefits.MaxMoraleGain, MaxMoraleGainMin, MaxMoraleGainMax);
        benefits.HealthRegenerationAmount = Clamp(benefits.HealthRegenerationAmount, HealthRegenerationAmountMin, HealthRegenerationAmountMax, HealthRegenerationAmountDefault);
        benefits.HealthRegenerationInterval = Clamp(benefits.HealthRegenerationInterval, HealthRegenerationIntervalMin, HealthRegenerationIntervalMax, HealthRegenerationIntervalDefault);
        benefits.MaxBoostBonusMultiplier = Clamp(benefits.MaxBoostBonusMultiplier, MaxBoostBonusMultiplierMin, MaxBoostBonusMultiplierMax, MaxBoostBonusMultiplierDefault);

        BoostConditionsGeneral.SkillLevelForMaximumBoost = Clamp(BoostConditionsGeneral.SkillLevelForMaximumBoost, SkillLevelForMaximumBoostMin, SkillLevelForMaximumBoostMax);

        BoostConditionsCombatSection combat = BoostConditionsAttackDamageAttackSpeedDefence;
        combat.AttackDamageBoostMaxEnemyDistance = Clamp(combat.AttackDamageBoostMaxEnemyDistance, EnemyDistanceMin, EnemyDistanceMax, AttackDamageBoostMaxEnemyDistanceDefault);
        combat.AttackDamageBoostMaxEnemyDistanceCavalry = Clamp(combat.AttackDamageBoostMaxEnemyDistanceCavalry, EnemyDistanceMin, EnemyDistanceMax, AttackDamageBoostMaxEnemyDistanceCavalryDefault);
        combat.AttackDamageBoostMaxEnemyDistanceRanged = Clamp(combat.AttackDamageBoostMaxEnemyDistanceRanged, EnemyDistanceMin, EnemyDistanceMax, AttackDamageBoostMaxEnemyDistanceRangedDefault);
        combat.AttackDamageBoostMaxEnemyDistanceMountedArchers = Clamp(combat.AttackDamageBoostMaxEnemyDistanceMountedArchers, EnemyDistanceMin, EnemyDistanceMax, AttackDamageBoostMaxEnemyDistanceMountedArchersDefault);
        combat.AttackDamageBoostRangedTroopRatioThreshold = Clamp(combat.AttackDamageBoostRangedTroopRatioThreshold, TroopRatioMin, TroopRatioMax, AttackDamageBoostRangedTroopRatioThresholdDefault);
        combat.AttackDamageBoostMountedArcherTroopRatioThreshold = Clamp(combat.AttackDamageBoostMountedArcherTroopRatioThreshold, TroopRatioMin, TroopRatioMax, AttackDamageBoostMountedArcherTroopRatioThresholdDefault);

        BoostConditionsMovementSpeedSection movement = BoostConditionsMovementSpeed;
        movement.MovementSpeedBoostMinimumEnemyDistance = Clamp(movement.MovementSpeedBoostMinimumEnemyDistance, MinimumEnemyDistanceMin, MinimumEnemyDistanceMax, MovementSpeedBoostMinimumEnemyDistanceDefault);
        movement.MovementSpeedBoostEnemyRadius = Clamp(movement.MovementSpeedBoostEnemyRadius, EnemyRadiusMin, EnemyRadiusMax, MovementSpeedBoostEnemyRadiusDefault);
        movement.MovementSpeedBoostMinimumEnemyDistanceCavalry = Clamp(movement.MovementSpeedBoostMinimumEnemyDistanceCavalry, MinimumEnemyDistanceMin, MinimumEnemyDistanceMax, MovementSpeedBoostMinimumEnemyDistanceCavalryDefault);
        movement.MovementSpeedBoostEnemyRadiusCavalry = Clamp(movement.MovementSpeedBoostEnemyRadiusCavalry, EnemyRadiusMin, EnemyRadiusMax, MovementSpeedBoostEnemyRadiusCavalryDefault);
        movement.MovementSpeedBoostMinimumEnemyDistanceRanged = Clamp(movement.MovementSpeedBoostMinimumEnemyDistanceRanged, MinimumEnemyDistanceMin, MinimumEnemyDistanceMax, MovementSpeedBoostMinimumEnemyDistanceRangedDefault);
        movement.MovementSpeedBoostEnemyRadiusRanged = Clamp(movement.MovementSpeedBoostEnemyRadiusRanged, EnemyRadiusMin, EnemyRadiusMax, MovementSpeedBoostEnemyRadiusRangedDefault);
        movement.MovementSpeedBoostMinimumEnemyDistanceMountedArchers = Clamp(movement.MovementSpeedBoostMinimumEnemyDistanceMountedArchers, MinimumEnemyDistanceMin, MinimumEnemyDistanceMax, MovementSpeedBoostMinimumEnemyDistanceMountedArchersDefault);
        movement.MovementSpeedBoostEnemyRadiusMountedArchers = Clamp(movement.MovementSpeedBoostEnemyRadiusMountedArchers, EnemyRadiusMin, EnemyRadiusMax, MovementSpeedBoostEnemyRadiusMountedArchersDefault);

        BoostConditionsMoraleSection morale = BoostConditionsMorale;
        morale.MoraleBoostMoraleThreshold = Clamp(morale.MoraleBoostMoraleThreshold, MoraleBoostMoraleThresholdMin, MoraleBoostMoraleThresholdMax, MoraleBoostMoraleThresholdDefault);
        morale.MoraleBoostGeneralSafeDistance = Clamp(morale.MoraleBoostGeneralSafeDistance, SafeDistanceMin, SafeDistanceMax, MoraleBoostGeneralSafeDistanceDefault);
        morale.MoraleBoostCaptainMinSafeDistance = Clamp(morale.MoraleBoostCaptainMinSafeDistance, SafeDistanceMin, SafeDistanceMax, MoraleBoostCaptainMinSafeDistanceDefault);
        morale.MoraleBoostCaptainMinSafeDistanceCavalry = Clamp(morale.MoraleBoostCaptainMinSafeDistanceCavalry, SafeDistanceMin, SafeDistanceMax, MoraleBoostCaptainMinSafeDistanceCavalryDefault);
        morale.MoraleBoostCaptainMinSafeDistanceArchers = Clamp(morale.MoraleBoostCaptainMinSafeDistanceArchers, SafeDistanceMin, SafeDistanceMax, MoraleBoostCaptainMinSafeDistanceArchersDefault);
        morale.MoraleBoostCaptainMinSafeDistanceMountedArchers = Clamp(morale.MoraleBoostCaptainMinSafeDistanceMountedArchers, SafeDistanceMin, SafeDistanceMax, MoraleBoostCaptainMinSafeDistanceMountedArchersDefault);

        BoostConditionsHealthRegenerationSection health = BoostConditionsHealthRegeneration;
        health.HealthRegenerationWoundedTroopRatioThreshold = Clamp(health.HealthRegenerationWoundedTroopRatioThreshold, HealthRegenerationWoundedTroopRatioThresholdMin, HealthRegenerationWoundedTroopRatioThresholdMax, HealthRegenerationWoundedTroopRatioThresholdDefault);
        health.HealthRegenerationBoostMinSafeDistance = Clamp(health.HealthRegenerationBoostMinSafeDistance, SafeDistanceMin, SafeDistanceMax, HealthRegenerationBoostMinSafeDistanceDefault);
        health.HealthRegenerationBoostMinSafeDistanceCavalry = Clamp(health.HealthRegenerationBoostMinSafeDistanceCavalry, SafeDistanceMin, SafeDistanceMax, HealthRegenerationBoostMinSafeDistanceCavalryDefault);
        health.HealthRegenerationBoostMinSafeDistanceRanged = Clamp(health.HealthRegenerationBoostMinSafeDistanceRanged, SafeDistanceMin, SafeDistanceMax, HealthRegenerationBoostMinSafeDistanceRangedDefault);
        health.HealthRegenerationBoostMinSafeDistanceMountedArchers = Clamp(health.HealthRegenerationBoostMinSafeDistanceMountedArchers, SafeDistanceMin, SafeDistanceMax, HealthRegenerationBoostMinSafeDistanceMountedArchersDefault);

        BoostRefills.KillsRequiredForAIBoost = Clamp(BoostRefills.KillsRequiredForAIBoost, KillsRequiredMin, KillsRequiredMax);
        BoostRefills.KillsRequiredForPlayerBoost = Clamp(BoostRefills.KillsRequiredForPlayerBoost, KillsRequiredMin, KillsRequiredMax);
        BoostRefills.MaxUsesPerBoostType = Clamp(BoostRefills.MaxUsesPerBoostType, MaxUsesPerBoostTypeMin, MaxUsesPerBoostTypeMax);

        BoostIcons.BoostIconMaxOpacity = Clamp(BoostIcons.BoostIconMaxOpacity, BoostIconMaxOpacityMin, BoostIconMaxOpacityMax, BoostIconMaxOpacityDefault);

        MainSettings.CheerKey ??= CheerKeyDefault;
        MainSettings.CheerControllerKey ??= CheerControllerKeyDefault;
    }

    private static int Clamp(int value, int min, int max) => Math.Min(Math.Max(value, min), max);

    private static float Clamp(float value, float min, float max, float fallback) => float.IsNaN(value) ? fallback : Math.Min(Math.Max(value, min), max);

    public class MainSettingsSection
    {
        public bool EnableThisModification { get; set; } = EnableThisModificationDefault;
        public string CheerKey { get; set; } = CheerKeyDefault;
        public string CheerControllerKey { get; set; } = CheerControllerKeyDefault;
        public float BoostDuration { get; set; } = BoostDurationDefault;
        public float BoostCooldown { get; set; } = BoostCooldownDefault;
    }

    public class AIBoostingSection
    {
        public bool EnableAIBoosting { get; set; } = EnableAIBoostingDefault;
        public bool AnnounceFriendlyAIBoosts { get; set; } = AnnounceFriendlyAIBoostsDefault;
        public bool AnnounceEnemyAIBoosts { get; set; } = AnnounceEnemyAIBoostsDefault;
        public float AIBoostDecisionChance { get; set; } = AIBoostDecisionChanceDefault;
    }

    public class PersonalityTraitsSection
    {
        public int TraitInfluenceStrength { get; set; } = TraitInfluenceStrengthDefault;
    }

    public class BoostBenefitsSection
    {
        public int MaxMoraleGain { get; set; } = MaxMoraleGainDefault;
        public float HealthRegenerationAmount { get; set; } = HealthRegenerationAmountDefault;
        public float HealthRegenerationInterval { get; set; } = HealthRegenerationIntervalDefault;
        public float MaxBoostBonusMultiplier { get; set; } = MaxBoostBonusMultiplierDefault;
    }

    public class BoostConditionsGeneralSection
    {
        public int SkillLevelForMaximumBoost { get; set; } = SkillLevelForMaximumBoostDefault;
    }

    public class BoostConditionsCombatSection
    {
        public float AttackDamageBoostMaxEnemyDistance { get; set; } = AttackDamageBoostMaxEnemyDistanceDefault;
        public float AttackDamageBoostMaxEnemyDistanceCavalry { get; set; } = AttackDamageBoostMaxEnemyDistanceCavalryDefault;
        public float AttackDamageBoostMaxEnemyDistanceRanged { get; set; } = AttackDamageBoostMaxEnemyDistanceRangedDefault;
        public float AttackDamageBoostMaxEnemyDistanceMountedArchers { get; set; } = AttackDamageBoostMaxEnemyDistanceMountedArchersDefault;
        public float AttackDamageBoostRangedTroopRatioThreshold { get; set; } = AttackDamageBoostRangedTroopRatioThresholdDefault;
        public float AttackDamageBoostMountedArcherTroopRatioThreshold { get; set; } = AttackDamageBoostMountedArcherTroopRatioThresholdDefault;
    }

    public class BoostConditionsMovementSpeedSection
    {
        public float MovementSpeedBoostMinimumEnemyDistance { get; set; } = MovementSpeedBoostMinimumEnemyDistanceDefault;
        public float MovementSpeedBoostEnemyRadius { get; set; } = MovementSpeedBoostEnemyRadiusDefault;
        public float MovementSpeedBoostMinimumEnemyDistanceCavalry { get; set; } = MovementSpeedBoostMinimumEnemyDistanceCavalryDefault;
        public float MovementSpeedBoostEnemyRadiusCavalry { get; set; } = MovementSpeedBoostEnemyRadiusCavalryDefault;
        public float MovementSpeedBoostMinimumEnemyDistanceRanged { get; set; } = MovementSpeedBoostMinimumEnemyDistanceRangedDefault;
        public float MovementSpeedBoostEnemyRadiusRanged { get; set; } = MovementSpeedBoostEnemyRadiusRangedDefault;
        public float MovementSpeedBoostMinimumEnemyDistanceMountedArchers { get; set; } = MovementSpeedBoostMinimumEnemyDistanceMountedArchersDefault;
        public float MovementSpeedBoostEnemyRadiusMountedArchers { get; set; } = MovementSpeedBoostEnemyRadiusMountedArchersDefault;
    }

    public class BoostConditionsMoraleSection
    {
        public float MoraleBoostMoraleThreshold { get; set; } = MoraleBoostMoraleThresholdDefault;
        public float MoraleBoostGeneralSafeDistance { get; set; } = MoraleBoostGeneralSafeDistanceDefault;
        public float MoraleBoostCaptainMinSafeDistance { get; set; } = MoraleBoostCaptainMinSafeDistanceDefault;
        public float MoraleBoostCaptainMinSafeDistanceCavalry { get; set; } = MoraleBoostCaptainMinSafeDistanceCavalryDefault;
        public float MoraleBoostCaptainMinSafeDistanceArchers { get; set; } = MoraleBoostCaptainMinSafeDistanceArchersDefault;
        public float MoraleBoostCaptainMinSafeDistanceMountedArchers { get; set; } = MoraleBoostCaptainMinSafeDistanceMountedArchersDefault;
    }

    public class BoostConditionsHealthRegenerationSection
    {
        public float HealthRegenerationWoundedTroopRatioThreshold { get; set; } = HealthRegenerationWoundedTroopRatioThresholdDefault;
        public float HealthRegenerationBoostMinSafeDistance { get; set; } = HealthRegenerationBoostMinSafeDistanceDefault;
        public float HealthRegenerationBoostMinSafeDistanceCavalry { get; set; } = HealthRegenerationBoostMinSafeDistanceCavalryDefault;
        public float HealthRegenerationBoostMinSafeDistanceRanged { get; set; } = HealthRegenerationBoostMinSafeDistanceRangedDefault;
        public float HealthRegenerationBoostMinSafeDistanceMountedArchers { get; set; } = HealthRegenerationBoostMinSafeDistanceMountedArchersDefault;
    }

    public class BoostRefillsSection
    {
        public bool EnableKillRewards { get; set; } = EnableKillRewardsDefault;
        public int KillsRequiredForAIBoost { get; set; } = KillsRequiredForAIBoostDefault;
        public int KillsRequiredForPlayerBoost { get; set; } = KillsRequiredForPlayerBoostDefault;
        public int MaxUsesPerBoostType { get; set; } = MaxUsesPerBoostTypeDefault;
        public bool AnnounceAIHeroKillBonus { get; set; } = AnnounceAIHeroKillBonusDefault;
    }

    public class FormationCaptainAssignmentSection
    {
        public bool AdoptIBFormationCaptains { get; set; } = AdoptIBFormationCaptainsDefault;
        public bool AssignFallbackFormationCaptains { get; set; } = AssignFallbackFormationCaptainsDefault;
    }

    public class BoostIconsSection
    {
        public bool EnableBoostIcons { get; set; } = EnableBoostIconsDefault;
        public float BoostIconMaxOpacity { get; set; } = BoostIconMaxOpacityDefault;
    }

    public class TechnicalSettingsSection
    {
        public bool LogForPlayerOnly { get; set; } = LogForPlayerOnlyDefault;
        public bool InfiniteBoosts { get; set; } = InfiniteBoostsDefault;

        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
