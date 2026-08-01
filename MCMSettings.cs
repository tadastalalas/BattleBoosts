using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Base.Global;
using TaleWorlds.Localization;
using System;
using TaleWorlds.InputSystem;

namespace BattleBoosts
{
    internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
    {
        public override string Id => "BattleBoostsSettings";
        public override string DisplayName => new TextObject("{=BB_001}Battle Boosts").ToString();
        public override string FolderName => "BattleBoosts";
        public override string FormatType => "json2";

        public InputKey GetCheerKey()
        {
            try { return (InputKey)Enum.Parse(typeof(InputKey), CheerKey, ignoreCase: true); }
            catch (Exception) { return InputKey.V; }
        }

        public InputKey GetCycleBoostKey()
        {
            try { return (InputKey)Enum.Parse(typeof(InputKey), CycleBoostKey, ignoreCase: true); }
            catch (Exception) { return InputKey.B; }
        }

        // Main settings

        [SettingPropertyBool("{=BB_031}Enable This Modification", Order = 0, RequireRestart = false, HintText = "{=BB_032}Toggle this modification. [Default: enabled]")]
        [SettingPropertyGroup("{=BB_019}Main settings", GroupOrder = 0)]
        public bool EnableThisModification { get; set; } = true;

        [SettingPropertyText("{=BB_033}Boost Key", Order = 1, RequireRestart = false, HintText = "{=BB_034}Key to press to boost troops in battle. If this value is not set correctly, it will default to V. [Default: V]")]
        [SettingPropertyGroup("{=BB_019}Main settings", GroupOrder = 0)]
        public string CheerKey { get; set; } = "V";

        [SettingPropertyText("{=BB_035}Cycle Boost Key", Order = 2, RequireRestart = false, HintText = "{=BB_036}Key to press to cycle through available boosts. If this value is not set correctly, it will default to B. [Default: B]")]
        [SettingPropertyGroup("{=BB_019}Main settings", GroupOrder = 0)]
        public string CycleBoostKey { get; set; } = "B";

        [SettingPropertyFloatingInteger("{=BB_037}Boost Duration", 5, 120, "0.0", Order = 3, RequireRestart = false, HintText = "{=BB_038}How long the selected boost should last, in seconds. Applies to both AI and player boosts. Lengthened or shortened by the leader's Calculating trait. [Default: 30.0]")]
        [SettingPropertyGroup("{=BB_019}Main settings", GroupOrder = 0)]
        public float BoostDuration { get; set; } = 30f;

        [SettingPropertyBool("{=BB_039}Show Selected Boost Message", Order = 4, RequireRestart = false, HintText = "{=BB_040}Shows an on-screen message announcing the selected boost when you cycle through them with the Cycle Boost Key. [Default: enabled]")]
        [SettingPropertyGroup("{=BB_019}Main settings", GroupOrder = 0)]
        public bool ShowSelectedBoostMessage { get; set; } = true;

        [SettingPropertyFloatingInteger("{=BB_041}Boost Cooldown", 10f, 300f, "0.0", Order = 5, RequireRestart = false, HintText = "{=BB_042}How long a leader must wait before using a boost again, in seconds. Applies to both AI and player, shortened by the leader's Honor trait. [Default: 60.0]")]
        [SettingPropertyGroup("{=BB_019}Main settings", GroupOrder = 0)]
        public float BoostCooldown { get; set; } = 60f;

        // AI Boosting

        [SettingPropertyBool("{=BB_043}Enable AI Boosting", Order = 0, RequireRestart = false, HintText = "{=BB_044}Allows AI lords as generals and captains to boost their troops in battle. [Default: true]")]
        [SettingPropertyGroup("{=BB_020}AI Boosting", GroupOrder = 1)]
        public bool EnableAIBoosting { get; set; } = true;

        [SettingPropertyBool("{=BB_045}Announce Friendly Boosts", Order = 1, RequireRestart = false, HintText = "{=BB_046}Shows a battle message when a friendly Army General or Formation Captain boosts their troops. [Default: enabled]")]
        [SettingPropertyGroup("{=BB_020}AI Boosting", GroupOrder = 1)]
        public bool AnnounceFriendlyAIBoosts { get; set; } = true;

        [SettingPropertyBool("{=BB_047}Announce Enemy Boosts", Order = 2, RequireRestart = false, HintText = "{=BB_048}Shows a battle message when an enemy Army General or Formation Captain boosts their troops. [Default: disabled]")]
        [SettingPropertyGroup("{=BB_020}AI Boosting", GroupOrder = 1)]
        public bool AnnounceEnemyAIBoosts { get; set; } = false;

        [SettingPropertyFloatingInteger("{=BB_049}AI Boost Decision Chance", 0f, 1f, "0.00", Order = 3, RequireRestart = false, HintText = "{=BB_050}Chance an AI leader actually acts when a boost's conditions are met during a decision check. [Default: 0.40]")]
        [SettingPropertyGroup("{=BB_020}AI Boosting", GroupOrder = 1)]
        public float AIBoostDecisionChance { get; set; } = 0.40f;

        // AI Personality (Traits)

        [SettingPropertyInteger("{=BB_051}Trait Influence Strength", 0, 3, "0", Order = 0, RequireRestart = false, HintText = "{=BB_052}How strongly a leader's personality traits shape their boost benefits — applies equally to AI and the player. Positive: Valor powers combat boosts, Calculating extends duration (and AI reliability), Honor shortens cooldown, Generosity adds uses, Mercy raises healing/morale ceilings. Negative traits pay those prices but gain an edge: Devious/Cruel lords deal extra boosted damage, Impulsive lords swing and move faster, Cautious lords keep Defence and heal more, Closefisted lords empower themselves. 0 = Off, 1 = Subtle (±15%), 2 = Moderate (±30%), 3 = Strong (±50%). Has no effect in Custom Battles, where no character traits exist. [Default: 2]")]
        [SettingPropertyGroup("{=BB_021}Personality (Traits)", GroupOrder = 1)]
        public int TraitInfluenceStrength { get; set; } = 2;

        // Boost benefits

        [SettingPropertyInteger("{=BB_053}Maximum Morale Gain", 1, 100, "0", Order = 0, RequireRestart = false, HintText = "{=BB_054}The maximum morale gain for troops when boosting. Applies to both AI and player, before being scaled by the leader's Mercy trait. [Default: 25]")]
        [SettingPropertyGroup("{=BB_022}Boost Benefits", GroupOrder = 2)]
        public int MaxMoraleGain { get; set; } = 25;

        [SettingPropertyFloatingInteger("{=BB_055}Health Regeneration Amount", 1f, 20f, "0.0", Order = 1, RequireRestart = false, HintText = "{=BB_056}How much health is restored per regeneration tick. Applies to both AI and player, before being scaled by the leader's Mercy trait. [Default: 2.0]")]
        [SettingPropertyGroup("{=BB_022}Boost Benefits", GroupOrder = 2)]
        public float HealthRegenerationAmount { get; set; } = 2f;

        [SettingPropertyFloatingInteger("{=BB_057}Health Regeneration Interval", 1f, 30f, "0.0", Order = 2, RequireRestart = false, HintText = "{=BB_058}Seconds between each health regeneration tick. Capped to Boost Duration so at least one tick always occurs. Applies to both AI and player. [Default: 5.0]")]
        [SettingPropertyGroup("{=BB_022}Boost Benefits", GroupOrder = 2)]
        public float HealthRegenerationInterval { get; set; } = 5f;

        [SettingPropertyFloatingInteger("{=BB_059}Maximum Boost Bonus Multiplier", 0f, 3f, "0.00", Order = 3, RequireRestart = false, HintText = "{=BB_060}Scales how powerful all boosts become at full skill — the bonus added on top of the base strength. Applies to Attack Damage, Attack Speed, Defence, Movement Speed, Morale, and Health Regeneration boosts, for both AI and player. Raised or lowered further by the leader's personality traits. E.g. 1.00 = up to +100% at max skill, 0.50 = up to +50%. [Default: 1.00]")]
        [SettingPropertyGroup("{=BB_022}Boost Benefits", GroupOrder = 2)]
        public float MaxBoostBonusMultiplier { get; set; } = 1f;

        // Boost conditions: General

        [SettingPropertyInteger("{=BB_061}Skill Level for Maximum Boost", 50, 500, "0", Order = 0, RequireRestart = false, HintText = "{=BB_062}The Leadership/skill level at which maximum boost strength and follower coverage is achieved. Applies to both AI and player. [Default: 300]")]
        [SettingPropertyGroup("{=BB_023}Boost Conditions: General", GroupOrder = 3)]
        public int SkillLevelForMaximumBoost { get; set; } = 300;

        // Boost conditions: Attack Damage, Attack Speed & Defence

        [SettingPropertyFloatingInteger("{=BB_063}Enemy Distance (Infantry)", 5f, 500f, "0.0", Order = 0, RequireRestart = false, HintText = "{=BB_064}The biggest infantry formation must be this close (or closer) to its nearest enemy formation for the Attack Damage, Attack Speed and Defence Boosts to become available. AI decision-making only. [Default: 20]")]
        [SettingPropertyGroup("{=BB_024}Boost Conditions: Attack Damage, Attack Speed & Defence", GroupOrder = 4)]
        public float AttackDamageBoostMaxEnemyDistance { get; set; } = 20f;

        [SettingPropertyFloatingInteger("{=BB_065}Enemy Distance (Cavalry)", 5f, 500f, "0.0", Order = 1, RequireRestart = false, HintText = "{=BB_066}Same as above, for the biggest cavalry formation. AI decision-making only. [Default: 50]")]
        [SettingPropertyGroup("{=BB_024}Boost Conditions: Attack Damage, Attack Speed & Defence", GroupOrder = 4)]
        public float AttackDamageBoostMaxEnemyDistanceCavalry { get; set; } = 50f;

        [SettingPropertyFloatingInteger("{=BB_067}Enemy Distance (Archers)", 5f, 500f, "0.0", Order = 2, RequireRestart = false, HintText = "{=BB_068}Same as above, for any archer formation. Also requires archers to exceed the ratio below. AI decision-making only. [Default: 150]")]
        [SettingPropertyGroup("{=BB_024}Boost Conditions: Attack Damage, Attack Speed & Defence", GroupOrder = 4)]
        public float AttackDamageBoostMaxEnemyDistanceRanged { get; set; } = 150f;

        [SettingPropertyFloatingInteger("{=BB_069}Enemy Distance (Mounted Archers)", 5f, 500f, "0.0", Order = 3, RequireRestart = false, HintText = "{=BB_070}Same as above, for any mounted archer formation. Also requires mounted archers to exceed the ratio below. AI decision-making only. [Default: 150]")]
        [SettingPropertyGroup("{=BB_024}Boost Conditions: Attack Damage, Attack Speed & Defence", GroupOrder = 4)]
        public float AttackDamageBoostMaxEnemyDistanceMountedArchers { get; set; } = 150f;

        [SettingPropertyFloatingInteger("{=BB_071}Ranged Troop Ratio", 0f, 1f, "0.00", Order = 4, RequireRestart = false, HintText = "{=BB_072}Archers must exceed this fraction of the army's total troops for the archer distance check above to apply. General only, AI decision-making only. [Default: 0.40]")]
        [SettingPropertyGroup("{=BB_024}Boost Conditions: Attack Damage, Attack Speed & Defence", GroupOrder = 4)]
        public float AttackDamageBoostRangedTroopRatioThreshold { get; set; } = 0.40f;

        [SettingPropertyFloatingInteger("{=BB_073}Mounted Archer Troop Ratio", 0f, 1f, "0.00", Order = 5, RequireRestart = false, HintText = "{=BB_074}Mounted archers must exceed this fraction of the army's total troops for the mounted archer distance check above to apply. General only, AI decision-making only. [Default: 0.30]")]
        [SettingPropertyGroup("{=BB_024}Boost Conditions: Attack Damage, Attack Speed & Defence", GroupOrder = 4)]
        public float AttackDamageBoostMountedArcherTroopRatioThreshold { get; set; } = 0.30f;

        // Boost conditions: Movement Speed

        [SettingPropertyFloatingInteger("{=BB_075}Minimum Enemy Distance (Infantry)", 0f, 500f, "0.0", Order = 0, RequireRestart = false, HintText = "{=BB_076}Enemies closer than this to the biggest infantry formation are already in contact, so Movement Speed Boost won't trigger. AI decision-making only. [Default: 50]")]
        [SettingPropertyGroup("{=BB_025}Boost Conditions: Movement Speed", GroupOrder = 7)]
        public float MovementSpeedBoostMinimumEnemyDistance { get; set; } = 50f;

        [SettingPropertyFloatingInteger("{=BB_077}Enemy Radius (Infantry)", 50f, 2000f, "0.0", Order = 1, RequireRestart = false, HintText = "{=BB_078}Maximum distance the nearest enemy formation can be from the biggest infantry formation for Movement Speed Boost to become available. AI decision-making only. [Default: 200]")]
        [SettingPropertyGroup("{=BB_025}Boost Conditions: Movement Speed", GroupOrder = 7)]
        public float MovementSpeedBoostEnemyRadius { get; set; } = 200f;

        [SettingPropertyFloatingInteger("{=BB_079}Minimum Enemy Distance (Cavalry)", 0f, 500f, "0.0", Order = 2, RequireRestart = false, HintText = "{=BB_080}Same as above, for the biggest cavalry formation. AI decision-making only. [Default: 50]")]
        [SettingPropertyGroup("{=BB_025}Boost Conditions: Movement Speed", GroupOrder = 7)]
        public float MovementSpeedBoostMinimumEnemyDistanceCavalry { get; set; } = 50f;

        [SettingPropertyFloatingInteger("{=BB_081}Enemy Radius (Cavalry)", 50f, 2000f, "0.0", Order = 3, RequireRestart = false, HintText = "{=BB_082}Same as above, for the biggest cavalry formation. AI decision-making only. [Default: 200]")]
        [SettingPropertyGroup("{=BB_025}Boost Conditions: Movement Speed", GroupOrder = 7)]
        public float MovementSpeedBoostEnemyRadiusCavalry { get; set; } = 200f;

        [SettingPropertyFloatingInteger("{=BB_083}Minimum Enemy Distance (Archers)", 0f, 500f, "0.0", Order = 4, RequireRestart = false, HintText = "{=BB_084}Same as above, for any archer formation. AI decision-making only. [Default: 30]")]
        [SettingPropertyGroup("{=BB_025}Boost Conditions: Movement Speed", GroupOrder = 7)]
        public float MovementSpeedBoostMinimumEnemyDistanceRanged { get; set; } = 30f;

        [SettingPropertyFloatingInteger("{=BB_085}Enemy Radius (Archers)", 50f, 2000f, "0.0", Order = 5, RequireRestart = false, HintText = "{=BB_086}Same as above, for any archer formation. AI decision-making only. [Default: 200]")]
        [SettingPropertyGroup("{=BB_025}Boost Conditions: Movement Speed", GroupOrder = 7)]
        public float MovementSpeedBoostEnemyRadiusRanged { get; set; } = 200f;

        [SettingPropertyFloatingInteger("{=BB_087}Minimum Enemy Distance (Mounted Archers)", 0f, 500f, "0.0", Order = 6, RequireRestart = false, HintText = "{=BB_088}Same as above, for any mounted archer formation. AI decision-making only. [Default: 50]")]
        [SettingPropertyGroup("{=BB_025}Boost Conditions: Movement Speed", GroupOrder = 7)]
        public float MovementSpeedBoostMinimumEnemyDistanceMountedArchers { get; set; } = 50f;

        [SettingPropertyFloatingInteger("{=BB_089}Enemy Radius (Mounted Archers)", 50f, 2000f, "0.0", Order = 7, RequireRestart = false, HintText = "{=BB_090}Same as above, for any mounted archer formation. AI decision-making only. [Default: 300]")]
        [SettingPropertyGroup("{=BB_025}Boost Conditions: Movement Speed", GroupOrder = 7)]
        public float MovementSpeedBoostEnemyRadiusMountedArchers { get; set; } = 300f;

        // Boost conditions: Morale

        [SettingPropertyFloatingInteger("{=BB_091}Morale Threshold", 20f, 100f, "0.0", Order = 0, RequireRestart = false, HintText = "{=BB_092}Morale at or below which Morale Boost becomes available — army average for the general, own-formation average for captains. AI decision-making only. [Default: 60]")]
        [SettingPropertyGroup("{=BB_026}Boost Conditions: Morale", GroupOrder = 8)]
        public float MoraleBoostMoraleThreshold { get; set; } = 60f;

        [SettingPropertyFloatingInteger("{=BB_093}General Safe Distance", 0f, 300f, "0.0", Order = 1, RequireRestart = false, HintText = "{=BB_094}For the general: every formation except mounted archers must be at least this far from its nearest enemy formation for Morale Boost to be considered safe. AI decision-making only. [Default: 50]")]
        [SettingPropertyGroup("{=BB_026}Boost Conditions: Morale", GroupOrder = 8)]
        public float MoraleBoostGeneralSafeDistance { get; set; } = 50f;

        [SettingPropertyFloatingInteger("{=BB_095}Captain Safe Distance (Infantry)", 0f, 300f, "0.0", Order = 2, RequireRestart = false, HintText = "{=BB_096}For captains: an infantry formation must be at least this far from its nearest enemy formation for Morale Boost to be considered safe. AI decision-making only. [Default: 100]")]
        [SettingPropertyGroup("{=BB_026}Boost Conditions: Morale", GroupOrder = 8)]
        public float MoraleBoostCaptainMinSafeDistance { get; set; } = 100f;

        [SettingPropertyFloatingInteger("{=BB_097}Captain Safe Distance (Cavalry)", 0f, 300f, "0.0", Order = 3, RequireRestart = false, HintText = "{=BB_098}Same as above, for a cavalry formation. AI decision-making only. [Default: 100]")]
        [SettingPropertyGroup("{=BB_026}Boost Conditions: Morale", GroupOrder = 8)]
        public float MoraleBoostCaptainMinSafeDistanceCavalry { get; set; } = 100f;

        [SettingPropertyFloatingInteger("{=BB_099}Captain Safe Distance (Archers)", 0f, 300f, "0.0", Order = 4, RequireRestart = false, HintText = "{=BB_100}Same as above, for an archer formation. AI decision-making only. [Default: 100]")]
        [SettingPropertyGroup("{=BB_026}Boost Conditions: Morale", GroupOrder = 8)]
        public float MoraleBoostCaptainMinSafeDistanceArchers { get; set; } = 100f;

        [SettingPropertyFloatingInteger("{=BB_101}Captain Safe Distance (Mounted Archers)", 0f, 300f, "0.0", Order = 5, RequireRestart = false, HintText = "{=BB_102}Same as above, for a mounted archer formation. AI decision-making only. [Default: 50]")]
        [SettingPropertyGroup("{=BB_026}Boost Conditions: Morale", GroupOrder = 8)]
        public float MoraleBoostCaptainMinSafeDistanceMountedArchers { get; set; } = 50f;

        // Boost conditions: Health Regeneration

        [SettingPropertyFloatingInteger("{=BB_103}Wounded Troop Ratio", 0f, 0.6f, "0.00", Order = 0, RequireRestart = false, HintText = "{=BB_104}Fraction of a formation's troops that must be below full health for Health Regeneration Boost to become available. AI decision-making only. [Default: 0.20]")]
        [SettingPropertyGroup("{=BB_027}Boost Conditions: Health Regeneration", GroupOrder = 9)]
        public float HealthRegenerationWoundedTroopRatioThreshold { get; set; } = 0.20f;

        [SettingPropertyFloatingInteger("{=BB_105}Minimum Safe Distance (Infantry)", 0f, 300f, "0.0", Order = 1, RequireRestart = false, HintText = "{=BB_106}The biggest infantry formation's nearest enemy formation (excluding mounted archers) must be at least this far away for Health Regeneration Boost to become available. AI decision-making only. [Default: 150]")]
        [SettingPropertyGroup("{=BB_027}Boost Conditions: Health Regeneration", GroupOrder = 9)]
        public float HealthRegenerationBoostMinSafeDistance { get; set; } = 150f;

        [SettingPropertyFloatingInteger("{=BB_107}Minimum Safe Distance (Cavalry)", 0f, 300f, "0.0", Order = 2, RequireRestart = false, HintText = "{=BB_108}Same as above, for a cavalry formation. AI decision-making only. [Default: 100]")]
        [SettingPropertyGroup("{=BB_027}Boost Conditions: Health Regeneration", GroupOrder = 9)]
        public float HealthRegenerationBoostMinSafeDistanceCavalry { get; set; } = 100f;

        [SettingPropertyFloatingInteger("{=BB_109}Minimum Safe Distance (Archers)", 0f, 300f, "0.0", Order = 3, RequireRestart = false, HintText = "{=BB_110}Same as above, for an archer formation. AI decision-making only. [Default: 150]")]
        [SettingPropertyGroup("{=BB_027}Boost Conditions: Health Regeneration", GroupOrder = 9)]
        public float HealthRegenerationBoostMinSafeDistanceRanged { get; set; } = 150f;

        [SettingPropertyFloatingInteger("{=BB_111}Minimum Safe Distance (Mounted Archers)", 0f, 300f, "0.0", Order = 4, RequireRestart = false, HintText = "{=BB_112}Same as above, for a mounted archer formation. AI decision-making only. [Default: 100]")]
        [SettingPropertyGroup("{=BB_027}Boost Conditions: Health Regeneration", GroupOrder = 9)]
        public float HealthRegenerationBoostMinSafeDistanceMountedArchers { get; set; } = 100f;

        // Boost Refills

        [SettingPropertyBool("{=BB_113}Enable Boost Refills on Kill", Order = 0, RequireRestart = false, HintText = "{=BB_114}Killing enemies in battle refills bonus boost uses for leaders. Applies to both AI and player. [Default: enabled]")]
        [SettingPropertyGroup("{=BB_028}Boost Refills", GroupOrder = 10)]
        public bool EnableKillRewards { get; set; } = true;

        [SettingPropertyInteger("{=BB_115}Kills Required for AI Refill", 1, 20, "0", Order = 1, RequireRestart = false, HintText = "{=BB_116}Regular kills an AI leader needs to refill 1 random boost use. AI only. [Default: 1]")]
        [SettingPropertyGroup("{=BB_028}Boost Refills", GroupOrder = 10)]
        public int KillsRequiredForAIBoost { get; set; } = 1;

        [SettingPropertyInteger("{=BB_117}Kills Required for Player Refill", 1, 20, "0", Order = 2, RequireRestart = false, HintText = "{=BB_118}Regular kills the player needs to refill 1 random boost use. Player only. [Default: 5]")]
        [SettingPropertyGroup("{=BB_028}Boost Refills", GroupOrder = 10)]
        public int KillsRequiredForPlayerBoost { get; set; } = 5;

        [SettingPropertyInteger("{=BB_119}Max Uses Per Boost", 1, 10, "0", Order = 3, RequireRestart = false, HintText = "{=BB_120}The maximum number of uses a leader can hold for any single boost type, before being scaled by Leadership skill and the leader's Generosity trait. Applies to both AI and player. [Default: 5]")]
        [SettingPropertyGroup("{=BB_028}Boost Refills", GroupOrder = 10)]
        public int MaxUsesPerBoostType { get; set; } = 5;

        [SettingPropertyBool("{=BB_121}Announce AI Hero-Kill Refill", Order = 4, RequireRestart = false, HintText = "{=BB_122}Shows a warning message when an AI leader kills an enemy hero and refills every boost. AI only. [Default: enabled]")]
        [SettingPropertyGroup("{=BB_028}Boost Refills", GroupOrder = 10)]
        public bool AnnounceAIHeroKillBonus { get; set; } = true;

        // Formation Captain Assignment

        [SettingPropertyBool("{=BB_123}Adopt Immersive Battlefields Captains", Order = 0, RequireRestart = false, HintText = "{=BB_124}If Immersive Battlefields is detected, adopt the captain it privately tracks for each formation as the real Formation Captain, so our boost system can recognize them. [Default: enabled]")]
        [SettingPropertyGroup("{=BB_029}Formation Captain Assignment", GroupOrder = 11)]
        public bool AdoptIBFormationCaptains { get; set; } = true;

        [SettingPropertyBool("{=BB_125}Assign Fallback Formation Captains", Order = 1, RequireRestart = false, HintText = "{=BB_126}If Immersive Battlefields is not present, assign our own formation captains to formations that lack one (prefers heroes, falls back to the highest-level troop). [Default: enabled]")]
        [SettingPropertyGroup("{=BB_029}Formation Captain Assignment", GroupOrder = 11)]
        public bool AssignFallbackFormationCaptains { get; set; } = true;
        
        // Boost Icons

        [SettingPropertyBool("{=BB_136}Enable Boost Icons", Order = 0, RequireRestart = false, HintText = "{=BB_137}Shows icons above troops' heads in battle when they have an active boost. Disable to hide all boost icons entirely. [Default: enabled]")]
        [SettingPropertyGroup("{=BB_133}Boost Icons", GroupOrder = 12)]
        public bool EnableBoostIcons { get; set; } = true;

        [SettingPropertyFloatingInteger("{=BB_134}Maximum Icon Opacity", 0.1f, 1f, "0.00", Order = 1, RequireRestart = false, HintText = "{=BB_135}The highest opacity the boost icons above troops' heads can reach at medium distance. Icons still fade out when very close or very far away regardless of this setting; lowering it makes them more transparent overall. [Default: 1.00]")]
        [SettingPropertyGroup("{=BB_133}Boost Icons", GroupOrder = 12)]
        public float BoostIconMaxOpacity { get; set; } = 1f;

        // Technical settings

        [SettingPropertyBool("{=BB_127}Logging for debugging", Order = 0, RequireRestart = false, HintText = "{=BB_128}Logging for debugging. [Default: disabled]")]
        [SettingPropertyGroup("{=BB_030}Technical settings", GroupOrder = 13)]
        public bool LoggingEnabled { get; set; } = false;

        [SettingPropertyBool("{=BB_129}Log for Player Only", Order = 1, RequireRestart = false, HintText = "{=BB_130}If logging is enabled, this will only show logs for boosts initiated by the player. [Default: disabled]")]
        [SettingPropertyGroup("{=BB_030}Technical settings", GroupOrder = 13)]
        public bool LogForPlayerOnly { get; set; } = false;

        [SettingPropertyBool("{=BB_131}Infinite Boosts (Debug)", Order = 2, RequireRestart = false, HintText = "{=BB_132}Captains, generals, and the player never run out of boost uses or cooldowns. For testing only, not intended for normal play. [Default: disabled]")]
        [SettingPropertyGroup("{=BB_030}Technical settings", GroupOrder = 13)]
        public bool InfiniteBoosts { get; set; } = false;
    }
}