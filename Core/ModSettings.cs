using System;
using System.IO;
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
    // Used when a key setting holds text that is not a key name.
    private const InputKey CheerKeyFallback = InputKey.V;
    private const InputKey CheerControllerKeyFallback = InputKey.ControllerLRight;

    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    // Last parsed key text and its key: the key settings are read every frame.
    private static string? _cheerKeyText;
    private static InputKey _cheerKey = CheerKeyFallback;
    private static string? _cheerControllerKeyText;
    private static InputKey _cheerControllerKey = CheerControllerKeyFallback;

    #region Main settings
    internal static bool EnableThisModification => _mcm != null ? _mcm.EnableThisModification() : _xml.MainSettings.EnableThisModification;

    internal static InputKey CheerKey => ToKey(_mcm != null ? _mcm.CheerKey() : _xml.MainSettings.CheerKey, CheerKeyFallback, ref _cheerKeyText, ref _cheerKey);

    internal static InputKey CheerControllerKey => ToKey(_mcm != null ? _mcm.CheerControllerKey() : _xml.MainSettings.CheerControllerKey, CheerControllerKeyFallback, ref _cheerControllerKeyText, ref _cheerControllerKey);

    internal static float BoostDuration => _mcm != null ? _mcm.BoostDuration() : _xml.MainSettings.BoostDuration;

    internal static float BoostCooldown => _mcm != null ? _mcm.BoostCooldown() : _xml.MainSettings.BoostCooldown;
    #endregion

    #region AI Boosting
    internal static bool EnableAIBoosting => _mcm != null ? _mcm.EnableAIBoosting() : _xml.AIBoosting.EnableAIBoosting;

    internal static bool AnnounceFriendlyAIBoosts => _mcm != null ? _mcm.AnnounceFriendlyAIBoosts() : _xml.AIBoosting.AnnounceFriendlyAIBoosts;

    internal static bool AnnounceEnemyAIBoosts => _mcm != null ? _mcm.AnnounceEnemyAIBoosts() : _xml.AIBoosting.AnnounceEnemyAIBoosts;

    internal static float AIBoostDecisionChance => _mcm != null ? _mcm.AIBoostDecisionChance() : _xml.AIBoosting.AIBoostDecisionChance;
    #endregion

    #region Personality (Traits)
    internal static int TraitInfluenceStrength => _mcm != null ? _mcm.TraitInfluenceStrength() : _xml.PersonalityTraits.TraitInfluenceStrength;
    #endregion

    #region Boost Benefits
    internal static int MaxMoraleGain => _mcm != null ? _mcm.MaxMoraleGain() : _xml.BoostBenefits.MaxMoraleGain;

    internal static float HealthRegenerationAmount => _mcm != null ? _mcm.HealthRegenerationAmount() : _xml.BoostBenefits.HealthRegenerationAmount;

    internal static float HealthRegenerationInterval => _mcm != null ? _mcm.HealthRegenerationInterval() : _xml.BoostBenefits.HealthRegenerationInterval;

    internal static float MaxBoostBonusMultiplier => _mcm != null ? _mcm.MaxBoostBonusMultiplier() : _xml.BoostBenefits.MaxBoostBonusMultiplier;
    #endregion

    #region Boost Conditions: General
    internal static int SkillLevelForMaximumBoost => _mcm != null ? _mcm.SkillLevelForMaximumBoost() : _xml.BoostConditionsGeneral.SkillLevelForMaximumBoost;
    #endregion

    #region Boost Conditions: Attack Damage, Attack Speed & Defence
    internal static float AttackDamageBoostMaxEnemyDistance => _mcm != null ? _mcm.AttackDamageBoostMaxEnemyDistance() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMaxEnemyDistance;

    internal static float AttackDamageBoostMaxEnemyDistanceCavalry => _mcm != null ? _mcm.AttackDamageBoostMaxEnemyDistanceCavalry() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMaxEnemyDistanceCavalry;

    internal static float AttackDamageBoostMaxEnemyDistanceRanged => _mcm != null ? _mcm.AttackDamageBoostMaxEnemyDistanceRanged() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMaxEnemyDistanceRanged;

    internal static float AttackDamageBoostMaxEnemyDistanceMountedArchers => _mcm != null ? _mcm.AttackDamageBoostMaxEnemyDistanceMountedArchers() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMaxEnemyDistanceMountedArchers;

    internal static float AttackDamageBoostRangedTroopRatioThreshold => _mcm != null ? _mcm.AttackDamageBoostRangedTroopRatioThreshold() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostRangedTroopRatioThreshold;

    internal static float AttackDamageBoostMountedArcherTroopRatioThreshold => _mcm != null ? _mcm.AttackDamageBoostMountedArcherTroopRatioThreshold() : _xml.BoostConditionsAttackDamageAttackSpeedDefence.AttackDamageBoostMountedArcherTroopRatioThreshold;
    #endregion

    #region Boost Conditions: Movement Speed
    internal static float MovementSpeedBoostMinimumEnemyDistance => _mcm != null ? _mcm.MovementSpeedBoostMinimumEnemyDistance() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostMinimumEnemyDistance;

    internal static float MovementSpeedBoostEnemyRadius => _mcm != null ? _mcm.MovementSpeedBoostEnemyRadius() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostEnemyRadius;

    internal static float MovementSpeedBoostMinimumEnemyDistanceCavalry => _mcm != null ? _mcm.MovementSpeedBoostMinimumEnemyDistanceCavalry() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostMinimumEnemyDistanceCavalry;

    internal static float MovementSpeedBoostEnemyRadiusCavalry => _mcm != null ? _mcm.MovementSpeedBoostEnemyRadiusCavalry() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostEnemyRadiusCavalry;

    internal static float MovementSpeedBoostMinimumEnemyDistanceRanged => _mcm != null ? _mcm.MovementSpeedBoostMinimumEnemyDistanceRanged() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostMinimumEnemyDistanceRanged;

    internal static float MovementSpeedBoostEnemyRadiusRanged => _mcm != null ? _mcm.MovementSpeedBoostEnemyRadiusRanged() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostEnemyRadiusRanged;

    internal static float MovementSpeedBoostMinimumEnemyDistanceMountedArchers => _mcm != null ? _mcm.MovementSpeedBoostMinimumEnemyDistanceMountedArchers() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostMinimumEnemyDistanceMountedArchers;

    internal static float MovementSpeedBoostEnemyRadiusMountedArchers => _mcm != null ? _mcm.MovementSpeedBoostEnemyRadiusMountedArchers() : _xml.BoostConditionsMovementSpeed.MovementSpeedBoostEnemyRadiusMountedArchers;
    #endregion

    #region Boost Conditions: Morale
    internal static float MoraleBoostMoraleThreshold => _mcm != null ? _mcm.MoraleBoostMoraleThreshold() : _xml.BoostConditionsMorale.MoraleBoostMoraleThreshold;

    internal static float MoraleBoostGeneralSafeDistance => _mcm != null ? _mcm.MoraleBoostGeneralSafeDistance() : _xml.BoostConditionsMorale.MoraleBoostGeneralSafeDistance;

    internal static float MoraleBoostCaptainMinSafeDistance => _mcm != null ? _mcm.MoraleBoostCaptainMinSafeDistance() : _xml.BoostConditionsMorale.MoraleBoostCaptainMinSafeDistance;

    internal static float MoraleBoostCaptainMinSafeDistanceCavalry => _mcm != null ? _mcm.MoraleBoostCaptainMinSafeDistanceCavalry() : _xml.BoostConditionsMorale.MoraleBoostCaptainMinSafeDistanceCavalry;

    internal static float MoraleBoostCaptainMinSafeDistanceArchers => _mcm != null ? _mcm.MoraleBoostCaptainMinSafeDistanceArchers() : _xml.BoostConditionsMorale.MoraleBoostCaptainMinSafeDistanceArchers;

    internal static float MoraleBoostCaptainMinSafeDistanceMountedArchers => _mcm != null ? _mcm.MoraleBoostCaptainMinSafeDistanceMountedArchers() : _xml.BoostConditionsMorale.MoraleBoostCaptainMinSafeDistanceMountedArchers;
    #endregion

    #region Boost Conditions: Health Regeneration
    internal static float HealthRegenerationWoundedTroopRatioThreshold => _mcm != null ? _mcm.HealthRegenerationWoundedTroopRatioThreshold() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationWoundedTroopRatioThreshold;

    internal static float HealthRegenerationBoostMinSafeDistance => _mcm != null ? _mcm.HealthRegenerationBoostMinSafeDistance() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationBoostMinSafeDistance;

    internal static float HealthRegenerationBoostMinSafeDistanceCavalry => _mcm != null ? _mcm.HealthRegenerationBoostMinSafeDistanceCavalry() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationBoostMinSafeDistanceCavalry;

    internal static float HealthRegenerationBoostMinSafeDistanceRanged => _mcm != null ? _mcm.HealthRegenerationBoostMinSafeDistanceRanged() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationBoostMinSafeDistanceRanged;

    internal static float HealthRegenerationBoostMinSafeDistanceMountedArchers => _mcm != null ? _mcm.HealthRegenerationBoostMinSafeDistanceMountedArchers() : _xml.BoostConditionsHealthRegeneration.HealthRegenerationBoostMinSafeDistanceMountedArchers;
    #endregion

    #region Boost Refills
    internal static bool EnableKillRewards => _mcm != null ? _mcm.EnableKillRewards() : _xml.BoostRefills.EnableKillRewards;

    internal static int KillsRequiredForAIBoost => _mcm != null ? _mcm.KillsRequiredForAIBoost() : _xml.BoostRefills.KillsRequiredForAIBoost;

    internal static int KillsRequiredForPlayerBoost => _mcm != null ? _mcm.KillsRequiredForPlayerBoost() : _xml.BoostRefills.KillsRequiredForPlayerBoost;

    internal static int MaxUsesPerBoostType => _mcm != null ? _mcm.MaxUsesPerBoostType() : _xml.BoostRefills.MaxUsesPerBoostType;

    internal static bool AnnounceAIHeroKillBonus => _mcm != null ? _mcm.AnnounceAIHeroKillBonus() : _xml.BoostRefills.AnnounceAIHeroKillBonus;
    #endregion

    #region Formation Captain Assignment
    internal static bool AdoptIBFormationCaptains => _mcm != null ? _mcm.AdoptIBFormationCaptains() : _xml.FormationCaptainAssignment.AdoptIBFormationCaptains;

    internal static bool AssignFallbackFormationCaptains => _mcm != null ? _mcm.AssignFallbackFormationCaptains() : _xml.FormationCaptainAssignment.AssignFallbackFormationCaptains;
    #endregion

    #region Boost Icons
    internal static bool EnableBoostIcons => _mcm != null ? _mcm.EnableBoostIcons() : _xml.BoostIcons.EnableBoostIcons;

    internal static float BoostIconMaxOpacity => _mcm != null ? _mcm.BoostIconMaxOpacity() : _xml.BoostIcons.BoostIconMaxOpacity;
    #endregion

    #region Technical settings
    internal static bool LogForPlayerOnly => _mcm != null ? _mcm.LogForPlayerOnly() : _xml.TechnicalSettings.LogForPlayerOnly;

    internal static bool InfiniteBoosts => _mcm != null ? _mcm.InfiniteBoosts() : _xml.TechnicalSettings.InfiniteBoosts;

    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;
    #endregion

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start (campaign and custom battle).
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
            {
                _mcm = mcm;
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
