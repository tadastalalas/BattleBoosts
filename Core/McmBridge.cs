using System;
using System.IO;
using System.Reflection;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.InputSystem;
using TaleWorlds.ModuleManager;

namespace BattleBoosts.Core;

// The way to the settings in Mod Configuration Menu (MCM), which is optional.
// No type of this DLL may be built on an MCM type (base class, field, property, signature): the game reads all types of it at launch and stops
// when MCM is not installed. MCMSettings is therefore in BattleBoosts.MCM.dll (folder Mcm), which is loaded only when MCM is active.
internal abstract class McmBridge
{
    private const string McmModuleId = "Bannerlord.MBOptionScreen";
    private const string SettingsDllName = ModInfo.ModuleId + ".MCM.dll";
    private const string ReaderTypeName = "BattleBoosts.Mcm.McmSettingsReader";

    // null = MCM is not there, ModConfiguration.xml is used.
    internal static McmBridge? Current { get; private set; }

    // False when MCM knows no settings of this mod.
    internal abstract bool HasSettings();

    internal abstract bool EnableThisModification();

    internal abstract string CheerKey();

    internal abstract string CheerControllerKey();

    internal abstract float BoostDuration();

    internal abstract float BoostCooldown();

    internal abstract bool EnableAIBoosting();

    internal abstract bool AnnounceFriendlyAIBoosts();

    internal abstract bool AnnounceEnemyAIBoosts();

    internal abstract float AIBoostDecisionChance();

    internal abstract int TraitInfluenceStrength();

    internal abstract int MaxMoraleGain();

    internal abstract float HealthRegenerationAmount();

    internal abstract float HealthRegenerationInterval();

    internal abstract float MaxBoostBonusMultiplier();

    internal abstract int SkillLevelForMaximumBoost();

    internal abstract float AttackDamageBoostMaxEnemyDistance();

    internal abstract float AttackDamageBoostMaxEnemyDistanceCavalry();

    internal abstract float AttackDamageBoostMaxEnemyDistanceRanged();

    internal abstract float AttackDamageBoostMaxEnemyDistanceMountedArchers();

    internal abstract float AttackDamageBoostRangedTroopRatioThreshold();

    internal abstract float AttackDamageBoostMountedArcherTroopRatioThreshold();

    internal abstract float MovementSpeedBoostMinimumEnemyDistance();

    internal abstract float MovementSpeedBoostEnemyRadius();

    internal abstract float MovementSpeedBoostMinimumEnemyDistanceCavalry();

    internal abstract float MovementSpeedBoostEnemyRadiusCavalry();

    internal abstract float MovementSpeedBoostMinimumEnemyDistanceRanged();

    internal abstract float MovementSpeedBoostEnemyRadiusRanged();

    internal abstract float MovementSpeedBoostMinimumEnemyDistanceMountedArchers();

    internal abstract float MovementSpeedBoostEnemyRadiusMountedArchers();

    internal abstract float MoraleBoostMoraleThreshold();

    internal abstract float MoraleBoostGeneralSafeDistance();

    internal abstract float MoraleBoostCaptainMinSafeDistance();

    internal abstract float MoraleBoostCaptainMinSafeDistanceCavalry();

    internal abstract float MoraleBoostCaptainMinSafeDistanceArchers();

    internal abstract float MoraleBoostCaptainMinSafeDistanceMountedArchers();

    internal abstract float HealthRegenerationWoundedTroopRatioThreshold();

    internal abstract float HealthRegenerationBoostMinSafeDistance();

    internal abstract float HealthRegenerationBoostMinSafeDistanceCavalry();

    internal abstract float HealthRegenerationBoostMinSafeDistanceRanged();

    internal abstract float HealthRegenerationBoostMinSafeDistanceMountedArchers();

    internal abstract bool EnableKillRewards();

    internal abstract int KillsRequiredForAIBoost();

    internal abstract int KillsRequiredForPlayerBoost();

    internal abstract int MaxUsesPerBoostType();

    internal abstract bool AnnounceAIHeroKillBonus();

    internal abstract bool AdoptIBFormationCaptains();

    internal abstract bool AssignFallbackFormationCaptains();

    internal abstract bool EnableBoostIcons();

    internal abstract float BoostIconMaxOpacity();

    internal abstract bool LogForPlayerOnly();

    internal abstract bool InfiniteBoosts();

    internal abstract bool LoggingEnabled();

    // Called in SubModule.OnSubModuleLoad: MCM looks for settings classes only once, right before the main menu.
    internal static void Load()
    {
        if (Current != null || !ModuleHelper.IsModuleActive(McmModuleId)) return;

        try
        {
            string folder = Path.GetDirectoryName(typeof(McmBridge).Assembly.Location) ?? string.Empty;
            Type reader = Assembly.LoadFrom(Path.Combine(folder, SettingsDllName)).GetType(ReaderTypeName, throwOnError: true)!;
            Current = (McmBridge)Activator.CreateInstance(reader, nonPublic: true)!;
        }
        catch (Exception ex)
        {
            BbLog.Warn(SettingsDllName + " could not be loaded. Using " + ModInfo.ConfigurationFileName + " instead. Reason: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
