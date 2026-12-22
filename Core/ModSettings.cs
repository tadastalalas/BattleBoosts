using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.InputSystem;

namespace BattleBoosts.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private const string McmAssemblyName = "MCMv5";

    // Used when a key setting holds text that is not a key name.
    private const InputKey CheerKeyFallback = InputKey.V;
    private const InputKey CheerControllerKeyFallback = InputKey.ControllerLRight;

    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static bool _useMcm;

    // Last parsed key text and its key: the key settings are read every frame.
    private static string? _cheerKeyText;
    private static InputKey _cheerKey = CheerKeyFallback;
    private static string? _cheerControllerKeyText;
    private static InputKey _cheerControllerKey = CheerControllerKeyFallback;

    #region Main settings
    internal static bool EnableThisModification => _useMcm ? McmEnableThisModification() : _xml.MainSettings.EnableThisModification;

    internal static InputKey CheerKey => ToKey(_useMcm ? McmCheerKey() : _xml.MainSettings.CheerKey, CheerKeyFallback, ref _cheerKeyText, ref _cheerKey);

    internal static InputKey CheerControllerKey => ToKey(_useMcm ? McmCheerControllerKey() : _xml.MainSettings.CheerControllerKey, CheerControllerKeyFallback, ref _cheerControllerKeyText, ref _cheerControllerKey);

    internal static float BoostDuration => _useMcm ? McmBoostDuration() : _xml.MainSettings.BoostDuration;

    internal static float BoostCooldown => _useMcm ? McmBoostCooldown() : _xml.MainSettings.BoostCooldown;
    #endregion

    #region AI Boosting
    internal static bool EnableAIBoosting => _useMcm ? McmEnableAIBoosting() : _xml.AIBoosting.EnableAIBoosting;

    internal static bool AnnounceFriendlyAIBoosts => _useMcm ? McmAnnounceFriendlyAIBoosts() : _xml.AIBoosting.AnnounceFriendlyAIBoosts;

    internal static bool AnnounceEnemyAIBoosts => _useMcm ? McmAnnounceEnemyAIBoosts() : _xml.AIBoosting.AnnounceEnemyAIBoosts;

    internal static float AIBoostDecisionChance => _useMcm ? McmAIBoostDecisionChance() : _xml.AIBoosting.AIBoostDecisionChance;
    #endregion

    #region Personality (Traits)
    internal static int TraitInfluenceStrength => _useMcm ? McmTraitInfluenceStrength() : _xml.PersonalityTraits.TraitInfluenceStrength;
    #endregion

    #region Boost Benefits
    internal static int MaxMoraleGain => _useMcm ? McmMaxMoraleGain() : _xml.BoostBenefits.MaxMoraleGain;

    internal static float HealthRegenerationAmount => _useMcm ? McmHealthRegenerationAmount() : _xml.BoostBenefits.HealthRegenerationAmount;

    internal static float HealthRegenerationInterval => _useMcm ? McmHealthRegenerationInterval() : _xml.BoostBenefits.HealthRegenerationInterval;

    internal static float MaxBoostBonusMultiplier => _useMcm ? McmMaxBoostBonusMultiplier() : _xml.BoostBenefits.MaxBoostBonusMultiplier;
    #endregion

    #region Boost Conditions: General
    internal static int SkillLevelForMaximumBoost => _useMcm ? McmSkillLevelForMaximumBoost() : _xml.BoostConditionsGeneral.SkillLevelForMaximumBoost;
    #endregion

    #region Boost Conditions: Attack Damage, Attack Speed & Defence
    internal static float AttackDamageBoostMaxEnemyDistance => _useMcm ? McmAttackDamageBoostMaxEnemyDistance() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMaxEnemyDistance;

    internal static float AttackDamageBoostMaxEnemyDistanceCavalry => _useMcm ? McmAttackDamageBoostMaxEnemyDistanceCavalry() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMaxEnemyDistanceCavalry;

    internal static float AttackDamageBoostMaxEnemyDistanceRanged => _useMcm ? McmAttackDamageBoostMaxEnemyDistanceRanged() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMaxEnemyDistanceRanged;

    internal static float AttackDamageBoostMaxEnemyDistanceMountedArchers => _useMcm ? McmAttackDamageBoostMaxEnemyDistanceMountedArchers() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMaxEnemyDistanceMountedArchers;

    internal static float AttackDamageBoostRangedTroopRatioThreshold => _useMcm ? McmAttackDamageBoostRangedTroopRatioThreshold() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostRangedTroopRatioThreshold;

    internal static float AttackDamageBoostMountedArcherTroopRatioThreshold => _useMcm ? McmAttackDamageBoostMountedArcherTroopRatioThreshold() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMountedArcherTroopRatioThreshold;
    #endregion

    #region Boost Conditions: Movement Speed
    internal static float MovementSpeedBoostMinimumEnemyDistance => _useMcm ? McmMovementSpeedBoostMinimumEnemyDistance() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostMinimumEnemyDistance;

    internal static float MovementSpeedBoostEnemyRadius => _useMcm ? McmMovementSpeedBoostEnemyRadius() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostEnemyRadius;

    internal static float MovementSpeedBoostMinimumEnemyDistanceCavalry => _useMcm ? McmMovementSpeedBoostMinimumEnemyDistanceCavalry() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostMinimumEnemyDistanceCavalry;

    internal static float MovementSpeedBoostEnemyRadiusCavalry => _useMcm ? McmMovementSpeedBoostEnemyRadiusCavalry() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostEnemyRadiusCavalry;

    internal static float MovementSpeedBoostMinimumEnemyDistanceRanged => _useMcm ? McmMovementSpeedBoostMinimumEnemyDistanceRanged() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostMinimumEnemyDistanceRanged;

    internal static float MovementSpeedBoostEnemyRadiusRanged => _useMcm ? McmMovementSpeedBoostEnemyRadiusRanged() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostEnemyRadiusRanged;

    internal static float MovementSpeedBoostMinimumEnemyDistanceMountedArchers => _useMcm ? McmMovementSpeedBoostMinimumEnemyDistanceMountedArchers() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostMinimumEnemyDistanceMountedArchers;

    internal static float MovementSpeedBoostEnemyRadiusMountedArchers => _useMcm ? McmMovementSpeedBoostEnemyRadiusMountedArchers() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostEnemyRadiusMountedArchers;
    #endregion

    #region Boost Conditions: Morale
    internal static float MoraleBoostMoraleThreshold => _useMcm ? McmMoraleBoostMoraleThreshold() : _xml.BoostConditionsMorale.MoraleBoostMoraleThreshold;

    internal static float MoraleBoostGeneralSafeDistance => _useMcm ? McmMoraleBoostGeneralSafeDistance() : _xml.BoostConditionsMorale.MoraleBoostGeneralSafeDistance;

    internal static float MoraleBoostCaptainMinSafeDistance => _useMcm ? McmMoraleBoostCaptainMinSafeDistance() : _xml.BoostConditionsMorale.MoraleBoostCaptainMinSafeDistance;

    internal static float MoraleBoostCaptainMinSafeDistanceCavalry => _useMcm ? McmMoraleBoostCaptainMinSafeDistanceCavalry() : _xml.BoostConditionsMorale.MoraleBoostCaptainMinSafeDistanceCavalry;

    internal static float MoraleBoostCaptainMinSafeDistanceArchers => _useMcm ? McmMoraleBoostCaptainMinSafeDistanceArchers() : _xml.BoostConditionsMorale.MoraleBoostCaptainMinSafeDistanceArchers;

    internal static float MoraleBoostCaptainMinSafeDistanceMountedArchers => _useMcm ? McmMoraleBoostCaptainMinSafeDistanceMountedArchers() : _xml.BoostConditionsMorale.MoraleBoostCaptainMinSafeDistanceMountedArchers;
    #endregion

    #region Boost Conditions: Health Regeneration
    internal static float HealthRegenerationWoundedTroopRatioThreshold => _useMcm ? McmHealthRegenerationWoundedTroopRatioThreshold() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationWoundedTroopRatioThreshold;

    internal static float HealthRegenerationBoostMinSafeDistance => _useMcm ? McmHealthRegenerationBoostMinSafeDistance() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationBoostMinSafeDistance;

    internal static float HealthRegenerationBoostMinSafeDistanceCavalry => _useMcm ? McmHealthRegenerationBoostMinSafeDistanceCavalry() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationBoostMinSafeDistanceCavalry;

    internal static float HealthRegenerationBoostMinSafeDistanceRanged => _useMcm ? McmHealthRegenerationBoostMinSafeDistanceRanged() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationBoostMinSafeDistanceRanged;

    internal static float HealthRegenerationBoostMinSafeDistanceMountedArchers => _useMcm ? McmHealthRegenerationBoostMinSafeDistanceMountedArchers() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationBoostMinSafeDistanceMountedArchers;
    #endregion

    #region Boost Refills
    internal static bool EnableKillRewards => _useMcm ? McmEnableKillRewards() : _xml.BoostRefills.EnableKillRewards;

    internal static int KillsRequiredForAIBoost => _useMcm ? McmKillsRequiredForAIBoost() : _xml.BoostRefills.KillsRequiredForAIBoost;

    internal static int KillsRequiredForPlayerBoost => _useMcm ? McmKillsRequiredForPlayerBoost() : _xml.BoostRefills.KillsRequiredForPlayerBoost;

    internal static int MaxUsesPerBoostType => _useMcm ? McmMaxUsesPerBoostType() : _xml.BoostRefills.MaxUsesPerBoostType;

    internal static bool AnnounceAIHeroKillBonus => _useMcm ? McmAnnounceAIHeroKillBonus() : _xml.BoostRefills.AnnounceAIHeroKillBonus;
    #endregion

    #region Formation Captain Assignment
    internal static bool AdoptIBFormationCaptains => _useMcm ? McmAdoptIBFormationCaptains() : _xml.FormationCaptainAssignment.AdoptIBFormationCaptains;

    internal static bool AssignFallbackFormationCaptains => _useMcm ? McmAssignFallbackFormationCaptains() : _xml.FormationCaptainAssignment.AssignFallbackFormationCaptains;
    #endregion

    #region Boost Icons
    internal static bool EnableBoostIcons => _useMcm ? McmEnableBoostIcons() : _xml.BoostIcons.EnableBoostIcons;

    internal static float BoostIconMaxOpacity => _useMcm ? McmBoostIconMaxOpacity() : _xml.BoostIcons.BoostIconMaxOpacity;
    #endregion

    #region Technical settings
    internal static bool LogForPlayerOnly => _useMcm ? McmLogForPlayerOnly() : _xml.TechnicalSettings.LogForPlayerOnly;

    internal static bool InfiniteBoosts => _useMcm ? McmInfiniteBoosts() : _xml.TechnicalSettings.InfiniteBoosts;

    internal static bool LoggingEnabled => _useMcm ? McmLoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;
    #endregion

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start (campaign and custom battle).
    internal static void Reload()
    {
        _useMcm = false;
        _xml = new ModConfiguration();

        if (IsMcmLoaded())
        {
            if (McmHasSettings())
            {
                _useMcm = true;
                return;
            }

            BbLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    private static InputKey ToKey(string? text, InputKey fallback, ref string? cachedText, ref InputKey cachedKey)
    {
        if (text == cachedText) return cachedKey;
        cachedText = text;
        cachedKey = Enum.TryParse(text, true, out InputKey key) ? key : fallback;
        return cachedKey;
    }

    private static bool IsMcmLoaded()
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            if (assemblies[i].GetName().Name == McmAssemblyName) return true;
        }

        return false;
    }

    // Every method that touches MCMSettings must be NoInlining and may only be called when MCM is loaded.
    // Otherwise the game tries to load MCM's classes and crashes when MCM is not installed.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmHasSettings() => MCMSettings.Instance != null;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableThisModification() => MCMSettings.Instance?.EnableThisModification ?? ModConfiguration.EnableThisModificationDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string McmCheerKey() => MCMSettings.Instance?.CheerKey ?? ModConfiguration.CheerKeyDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string McmCheerControllerKey() => MCMSettings.Instance?.CheerControllerKey ?? ModConfiguration.CheerControllerKeyDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmBoostDuration() => MCMSettings.Instance?.BoostDuration ?? ModConfiguration.BoostDurationDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmBoostCooldown() => MCMSettings.Instance?.BoostCooldown ?? ModConfiguration.BoostCooldownDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableAIBoosting() => MCMSettings.Instance?.EnableAIBoosting ?? ModConfiguration.EnableAIBoostingDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmAnnounceFriendlyAIBoosts() => MCMSettings.Instance?.AnnounceFriendlyAIBoosts ?? ModConfiguration.AnnounceFriendlyAIBoostsDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmAnnounceEnemyAIBoosts() => MCMSettings.Instance?.AnnounceEnemyAIBoosts ?? ModConfiguration.AnnounceEnemyAIBoostsDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAIBoostDecisionChance() => MCMSettings.Instance?.AIBoostDecisionChance ?? ModConfiguration.AIBoostDecisionChanceDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmTraitInfluenceStrength() => MCMSettings.Instance?.TraitInfluenceStrength ?? ModConfiguration.TraitInfluenceStrengthDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmMaxMoraleGain() => MCMSettings.Instance?.MaxMoraleGain ?? ModConfiguration.MaxMoraleGainDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmHealthRegenerationAmount() => MCMSettings.Instance?.HealthRegenerationAmount ?? ModConfiguration.HealthRegenerationAmountDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmHealthRegenerationInterval() => MCMSettings.Instance?.HealthRegenerationInterval ?? ModConfiguration.HealthRegenerationIntervalDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMaxBoostBonusMultiplier() => MCMSettings.Instance?.MaxBoostBonusMultiplier ?? ModConfiguration.MaxBoostBonusMultiplierDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmSkillLevelForMaximumBoost() => MCMSettings.Instance?.SkillLevelForMaximumBoost ?? ModConfiguration.SkillLevelForMaximumBoostDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAttackDamageBoostMaxEnemyDistance() => MCMSettings.Instance?.AttackDamageBoostMaxEnemyDistance ?? ModConfiguration.AttackDamageBoostMaxEnemyDistanceDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAttackDamageBoostMaxEnemyDistanceCavalry() => MCMSettings.Instance?.AttackDamageBoostMaxEnemyDistanceCavalry ?? ModConfiguration.AttackDamageBoostMaxEnemyDistanceCavalryDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAttackDamageBoostMaxEnemyDistanceRanged() => MCMSettings.Instance?.AttackDamageBoostMaxEnemyDistanceRanged ?? ModConfiguration.AttackDamageBoostMaxEnemyDistanceRangedDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAttackDamageBoostMaxEnemyDistanceMountedArchers() => MCMSettings.Instance?.AttackDamageBoostMaxEnemyDistanceMountedArchers ?? ModConfiguration.AttackDamageBoostMaxEnemyDistanceMountedArchersDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAttackDamageBoostRangedTroopRatioThreshold() => MCMSettings.Instance?.AttackDamageBoostRangedTroopRatioThreshold ?? ModConfiguration.AttackDamageBoostRangedTroopRatioThresholdDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmAttackDamageBoostMountedArcherTroopRatioThreshold() => MCMSettings.Instance?.AttackDamageBoostMountedArcherTroopRatioThreshold ?? ModConfiguration.AttackDamageBoostMountedArcherTroopRatioThresholdDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMovementSpeedBoostMinimumEnemyDistance() => MCMSettings.Instance?.MovementSpeedBoostMinimumEnemyDistance ?? ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMovementSpeedBoostEnemyRadius() => MCMSettings.Instance?.MovementSpeedBoostEnemyRadius ?? ModConfiguration.MovementSpeedBoostEnemyRadiusDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMovementSpeedBoostMinimumEnemyDistanceCavalry() => MCMSettings.Instance?.MovementSpeedBoostMinimumEnemyDistanceCavalry ?? ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceCavalryDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMovementSpeedBoostEnemyRadiusCavalry() => MCMSettings.Instance?.MovementSpeedBoostEnemyRadiusCavalry ?? ModConfiguration.MovementSpeedBoostEnemyRadiusCavalryDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMovementSpeedBoostMinimumEnemyDistanceRanged() => MCMSettings.Instance?.MovementSpeedBoostMinimumEnemyDistanceRanged ?? ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceRangedDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMovementSpeedBoostEnemyRadiusRanged() => MCMSettings.Instance?.MovementSpeedBoostEnemyRadiusRanged ?? ModConfiguration.MovementSpeedBoostEnemyRadiusRangedDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMovementSpeedBoostMinimumEnemyDistanceMountedArchers() => MCMSettings.Instance?.MovementSpeedBoostMinimumEnemyDistanceMountedArchers ?? ModConfiguration.MovementSpeedBoostMinimumEnemyDistanceMountedArchersDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMovementSpeedBoostEnemyRadiusMountedArchers() => MCMSettings.Instance?.MovementSpeedBoostEnemyRadiusMountedArchers ?? ModConfiguration.MovementSpeedBoostEnemyRadiusMountedArchersDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMoraleBoostMoraleThreshold() => MCMSettings.Instance?.MoraleBoostMoraleThreshold ?? ModConfiguration.MoraleBoostMoraleThresholdDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMoraleBoostGeneralSafeDistance() => MCMSettings.Instance?.MoraleBoostGeneralSafeDistance ?? ModConfiguration.MoraleBoostGeneralSafeDistanceDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMoraleBoostCaptainMinSafeDistance() => MCMSettings.Instance?.MoraleBoostCaptainMinSafeDistance ?? ModConfiguration.MoraleBoostCaptainMinSafeDistanceDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMoraleBoostCaptainMinSafeDistanceCavalry() => MCMSettings.Instance?.MoraleBoostCaptainMinSafeDistanceCavalry ?? ModConfiguration.MoraleBoostCaptainMinSafeDistanceCavalryDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMoraleBoostCaptainMinSafeDistanceArchers() => MCMSettings.Instance?.MoraleBoostCaptainMinSafeDistanceArchers ?? ModConfiguration.MoraleBoostCaptainMinSafeDistanceArchersDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmMoraleBoostCaptainMinSafeDistanceMountedArchers() => MCMSettings.Instance?.MoraleBoostCaptainMinSafeDistanceMountedArchers ?? ModConfiguration.MoraleBoostCaptainMinSafeDistanceMountedArchersDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmHealthRegenerationWoundedTroopRatioThreshold() => MCMSettings.Instance?.HealthRegenerationWoundedTroopRatioThreshold ?? ModConfiguration.HealthRegenerationWoundedTroopRatioThresholdDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmHealthRegenerationBoostMinSafeDistance() => MCMSettings.Instance?.HealthRegenerationBoostMinSafeDistance ?? ModConfiguration.HealthRegenerationBoostMinSafeDistanceDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmHealthRegenerationBoostMinSafeDistanceCavalry() => MCMSettings.Instance?.HealthRegenerationBoostMinSafeDistanceCavalry ?? ModConfiguration.HealthRegenerationBoostMinSafeDistanceCavalryDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmHealthRegenerationBoostMinSafeDistanceRanged() => MCMSettings.Instance?.HealthRegenerationBoostMinSafeDistanceRanged ?? ModConfiguration.HealthRegenerationBoostMinSafeDistanceRangedDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmHealthRegenerationBoostMinSafeDistanceMountedArchers() => MCMSettings.Instance?.HealthRegenerationBoostMinSafeDistanceMountedArchers ?? ModConfiguration.HealthRegenerationBoostMinSafeDistanceMountedArchersDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableKillRewards() => MCMSettings.Instance?.EnableKillRewards ?? ModConfiguration.EnableKillRewardsDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmKillsRequiredForAIBoost() => MCMSettings.Instance?.KillsRequiredForAIBoost ?? ModConfiguration.KillsRequiredForAIBoostDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmKillsRequiredForPlayerBoost() => MCMSettings.Instance?.KillsRequiredForPlayerBoost ?? ModConfiguration.KillsRequiredForPlayerBoostDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmMaxUsesPerBoostType() => MCMSettings.Instance?.MaxUsesPerBoostType ?? ModConfiguration.MaxUsesPerBoostTypeDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmAnnounceAIHeroKillBonus() => MCMSettings.Instance?.AnnounceAIHeroKillBonus ?? ModConfiguration.AnnounceAIHeroKillBonusDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmAdoptIBFormationCaptains() => MCMSettings.Instance?.AdoptIBFormationCaptains ?? ModConfiguration.AdoptIBFormationCaptainsDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmAssignFallbackFormationCaptains() => MCMSettings.Instance?.AssignFallbackFormationCaptains ?? ModConfiguration.AssignFallbackFormationCaptainsDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmEnableBoostIcons() => MCMSettings.Instance?.EnableBoostIcons ?? ModConfiguration.EnableBoostIconsDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float McmBoostIconMaxOpacity() => MCMSettings.Instance?.BoostIconMaxOpacity ?? ModConfiguration.BoostIconMaxOpacityDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmLogForPlayerOnly() => MCMSettings.Instance?.LogForPlayerOnly ?? ModConfiguration.LogForPlayerOnlyDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmInfiniteBoosts() => MCMSettings.Instance?.InfiniteBoosts ?? ModConfiguration.InfiniteBoostsDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmLoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            BbLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                BbLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            BbLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            BbLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            BbLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
}
