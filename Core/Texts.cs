using TaleWorlds.Localization;

namespace BattleBoosts.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    #region Boost names
    public static readonly TextObject AttackDamage = new(Ids.AttackDamage);
    public static readonly TextObject AttackSpeed = new(Ids.AttackSpeed);
    public static readonly TextObject Defence = new(Ids.Defence);
    public static readonly TextObject MovementSpeed = new(Ids.MovementSpeed);
    public static readonly TextObject Morale = new(Ids.Morale);
    public static readonly TextObject HealthRegeneration = new(Ids.HealthRegeneration);
    #endregion

    #region Battle messages
    public static readonly TextObject OnlyLeadersCanBoost = new(Ids.OnlyLeadersCanBoost);
    public static readonly TextObject ConditionsNotMet = new(Ids.ConditionsNotMet);
    public static readonly TextObject TroopsAlreadyCarryBoost = new(Ids.TroopsAlreadyCarryBoost);
    public static readonly TextObject His = new(Ids.His);
    public static readonly TextObject Her = new(Ids.Her);
    public static readonly TextObject Army = new(Ids.Army);
    public static readonly TextObject Platoon = new(Ids.Platoon);

    internal static TextObject BoostAlreadyActive(string boost, string seconds) =>
        new TextObject(Ids.BoostAlreadyActive).SetTextVariable("BOOST", boost).SetTextVariable("SECONDS", seconds);

    internal static TextObject HeroKillReward(string boost) => new TextObject(Ids.HeroKillReward).SetTextVariable("BOOST", boost);

    internal static TextObject HeroKillRally(string leader) => new TextObject(Ids.HeroKillRally).SetTextVariable("LEADER", leader);

    internal static TextObject BoostAnnouncement(string leader, TextObject pronoun, TextObject group, string boost) =>
        new TextObject(Ids.BoostAnnouncement)
            .SetTextVariable("LEADER", leader)
            .SetTextVariable("PRONOUN", pronoun)
            .SetTextVariable("GROUP", group)
            .SetTextVariable("BOOST", boost);
    #endregion

    #region Boost wheel
    public static readonly TextObject WheelNoTroops = new(Ids.WheelNoTroops);
    public static readonly TextObject WheelNoUses = new(Ids.WheelNoUses);
    public static readonly TextObject WheelOwnBoostActive = new(Ids.WheelOwnBoostActive);
    public static readonly TextObject WheelHint = new(Ids.WheelHint);
    public static readonly TextObject WheelRefill = new(Ids.WheelRefill);

    internal static TextObject WheelGeneral(int count) => new TextObject(Ids.WheelGeneral).SetTextVariable("COUNT", count);

    internal static TextObject WheelCaptain(TextObject formation, int count) =>
        new TextObject(Ids.WheelCaptain).SetTextVariable("FORMATION", formation).SetTextVariable("COUNT", count);

    internal static TextObject WheelTroopsAffected(int pct, int count) =>
        new TextObject(Ids.WheelTroopsAffected).SetTextVariable("PCT", pct).SetTextVariable("COUNT", count);

    internal static TextObject WheelTiming(string duration, string cooldown) =>
        new TextObject(Ids.WheelTiming).SetTextVariable("DURATION", duration).SetTextVariable("COOLDOWN", cooldown);

    internal static TextObject WheelActiveBoost(string boost, int seconds) =>
        new TextObject(Ids.WheelActiveBoost).SetTextVariable("BOOST", boost).SetTextVariable("SECONDS", seconds);

    internal static TextObject WheelReadyIn(int seconds) => new TextObject(Ids.WheelReadyIn).SetTextVariable("SECONDS", seconds);
    #endregion

    #region Encyclopedia
    public static readonly TextObject StartingBoosts = new(Ids.StartingBoosts);
    public static readonly TextObject MaxUsesPerBoost = new(Ids.MaxUsesPerBoost);
    public static readonly TextObject TroopsAffected = new(Ids.TroopsAffected);
    public static readonly TextObject BoostDuration = new(Ids.BoostDuration);
    public static readonly TextObject BoostCooldown = new(Ids.BoostCooldown);
    public static readonly TextObject StartingBoostsHint = new(Ids.StartingBoostsHint);
    public static readonly TextObject MaxUsesHint = new(Ids.MaxUsesHint);
    public static readonly TextObject NoTraitInfluence = new(Ids.NoTraitInfluence);

    internal static TextObject BonusRange(string min, string max) => new TextObject(Ids.BonusRange).SetTextVariable("MIN", min).SetTextVariable("MAX", max);

    internal static TextObject MoraleGainValue(string gain) => new TextObject(Ids.MoraleGainValue).SetTextVariable("GAIN", gain);

    internal static TextObject HealValue(string amount, string interval) =>
        new TextObject(Ids.HealValue).SetTextVariable("AMOUNT", amount).SetTextVariable("INTERVAL", interval);

    internal static TextObject Percent(string pct) => new TextObject(Ids.Percent).SetTextVariable("PCT", pct);

    internal static TextObject Seconds(string seconds) => new TextObject(Ids.Seconds).SetTextVariable("SECONDS", seconds);

    internal static TextObject AgeLine(string age, string baseCount) => new TextObject(Ids.AgeLine).SetTextVariable("AGE", age).SetTextVariable("BASE", baseCount);

    internal static TextObject TraitLine(TextObject trait, string level, string effect) =>
        new TextObject(Ids.TraitLine).SetTextVariable("TRAIT", trait).SetTextVariable("LEVEL", level).SetTextVariable("EFFECT", effect);

    internal static TextObject LeadershipLine(string value, string baseCount) =>
        new TextObject(Ids.LeadershipLine).SetTextVariable("VALUE", value).SetTextVariable("BASE", baseCount);

    internal static TextObject TroopsAffectedHint(string value, string max) =>
        new TextObject(Ids.TroopsAffectedHint).SetTextVariable("VALUE", value).SetTextVariable("MAX", max);

    internal static TextObject DurationHint(string baseSeconds) => new TextObject(Ids.DurationHint).SetTextVariable("BASE", baseSeconds);

    internal static TextObject CooldownHint(string baseSeconds) => new TextObject(Ids.CooldownHint).SetTextVariable("BASE", baseSeconds);

    internal static TextObject SkillBoostHint(string maxSkill) => new TextObject(Ids.SkillBoostHint).SetTextVariable("MAXSKILL", maxSkill);

    internal static TextObject MoraleHint(string charm) => new TextObject(Ids.MoraleHint).SetTextVariable("CHARM", charm);

    internal static TextObject HealHint(string medicine, string interval) =>
        new TextObject(Ids.HealHint).SetTextVariable("MEDICINE", medicine).SetTextVariable("INTERVAL", interval);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=BB_001}Battle Boosts";
        public const string GroupMain = "{=BB_019}Main settings";
        public const string GroupAIBoosting = "{=BB_020}AI Boosting";
        public const string GroupPersonalityTraits = "{=BB_021}Personality (Traits)";
        public const string GroupBoostBenefits = "{=BB_022}Boost Benefits";
        public const string GroupConditionsGeneral = "{=BB_023}Boost Conditions: General";
        public const string GroupConditionsCombat = "{=BB_024}Boost Conditions: Attack Damage, Attack Speed & Defence";
        public const string GroupConditionsMovementSpeed = "{=BB_025}Boost Conditions: Movement Speed";
        public const string GroupConditionsMorale = "{=BB_026}Boost Conditions: Morale";
        public const string GroupConditionsHealthRegeneration = "{=BB_027}Boost Conditions: Health Regeneration";
        public const string GroupBoostRefills = "{=BB_028}Boost Refills";
        public const string GroupFormationCaptains = "{=BB_029}Formation Captain Assignment";
        public const string GroupTechnical = "{=BB_030}Technical settings";
        public const string GroupBoostIcons = "{=BB_133}Boost Icons";

        public const string EnableThisModification = "{=BB_031}Enable This Modification";
        public const string EnableThisModificationHint = "{=BB_032}Toggle this modification. [Default: enabled]";
        public const string CheerKey = "{=BB_WnbWKIQ}Boost Wheel Key";
        public const string CheerKeyHint = "{=BB_rj0IGkm}Hold to open the boost wheel in battle, point at a boost with the mouse and release the key to use it. If this value is not set correctly, it will default to V. [Default: V]";
        public const string CheerControllerKey = "{=BB_YShJFnn}Boost Wheel Controller Button";
        public const string CheerControllerKeyHint = "{=BB_NyC15p1}Controller button to hold to open the boost wheel in battle, point at a boost with the right stick and release the button to use it. If this value is not set correctly, it will default to ControllerLRight (D-pad right). [Default: ControllerLRight]";
        public const string BoostDurationSetting = "{=BB_037}Boost Duration";
        public const string BoostDurationHint = "{=BB_038}How long the selected boost should last, in seconds. Applies to both AI and player boosts. Lengthened or shortened by the leader's Calculating trait. [Default: 30.0]";
        public const string BoostCooldownSetting = "{=BB_041}Boost Cooldown";
        public const string BoostCooldownHint = "{=BB_042}How long a leader must wait before using a boost again, in seconds. Applies to both AI and player, shortened by the leader's Honor trait. [Default: 60.0]";

        public const string EnableAIBoosting = "{=BB_043}Enable AI Boosting";
        public const string EnableAIBoostingHint = "{=BB_044}Allows AI lords as generals and captains to boost their troops in battle. [Default: true]";
        public const string AnnounceFriendlyAIBoosts = "{=BB_045}Announce Friendly Boosts";
        public const string AnnounceFriendlyAIBoostsHint = "{=BB_046}Shows a battle message when a friendly Army General or Formation Captain boosts their troops. [Default: enabled]";
        public const string AnnounceEnemyAIBoosts = "{=BB_047}Announce Enemy Boosts";
        public const string AnnounceEnemyAIBoostsHint = "{=BB_048}Shows a battle message when an enemy Army General or Formation Captain boosts their troops. [Default: disabled]";
        public const string AIBoostDecisionChance = "{=BB_049}AI Boost Decision Chance";
        public const string AIBoostDecisionChanceHint = "{=BB_050}Chance an AI leader actually acts when a boost's conditions are met during a decision check. [Default: 0.40]";

        public const string TraitInfluenceStrength = "{=BB_051}Trait Influence Strength";
        public const string TraitInfluenceStrengthHint = "{=BB_052}How strongly a leader's personality traits shape their boost benefits — applies equally to AI and the player. Positive: Valor powers combat boosts, Calculating extends duration (and AI reliability), Honor shortens cooldown, Generosity adds uses, Mercy raises healing/morale ceilings. Negative traits pay those prices but gain an edge: Devious/Cruel lords deal extra boosted damage, Impulsive lords swing and move faster, Cautious lords keep Defence and heal more, Closefisted lords empower themselves. 0 = Off, 1 = Subtle (±15%), 2 = Moderate (±30%), 3 = Strong (±50%). Has no effect in Custom Battles, where no character traits exist. [Default: 2]";

        public const string MaxMoraleGain = "{=BB_053}Maximum Morale Gain";
        public const string MaxMoraleGainHint = "{=BB_054}The maximum morale gain for troops when boosting. Applies to both AI and player, before being scaled by the leader's Mercy trait. [Default: 25]";
        public const string HealthRegenerationAmount = "{=BB_055}Health Regeneration Amount";
        public const string HealthRegenerationAmountHint = "{=BB_056}How much health is restored per regeneration tick. Applies to both AI and player, before being scaled by the leader's Mercy trait. [Default: 2.0]";
        public const string HealthRegenerationInterval = "{=BB_057}Health Regeneration Interval";
        public const string HealthRegenerationIntervalHint = "{=BB_058}Seconds between each health regeneration tick. Capped to Boost Duration so at least one tick always occurs. Applies to both AI and player. [Default: 5.0]";
        public const string MaxBoostBonusMultiplier = "{=BB_059}Maximum Boost Bonus Multiplier";
        public const string MaxBoostBonusMultiplierHint = "{=BB_060}Scales how powerful all boosts become at full skill — the bonus added on top of the base strength. Applies to Attack Damage, Attack Speed, Defence, Movement Speed, Morale, and Health Regeneration boosts, for both AI and player. Raised or lowered further by the leader's personality traits. E.g. 1.00 = up to +100% at max skill, 0.50 = up to +50%. [Default: 1.00]";

        public const string SkillLevelForMaximumBoost = "{=BB_061}Skill Level for Maximum Boost";
        public const string SkillLevelForMaximumBoostHint = "{=BB_062}The Leadership/skill level at which maximum boost strength and follower coverage is achieved. Applies to both AI and player. [Default: 300]";

        public const string EnemyDistanceInfantry = "{=BB_063}Enemy Distance (Infantry)";
        public const string EnemyDistanceInfantryHint = "{=BB_064}The biggest infantry formation must be this close (or closer) to its nearest enemy formation for the Attack Damage, Attack Speed and Defence Boosts to become available. AI decision-making only. [Default: 20]";
        public const string EnemyDistanceCavalry = "{=BB_065}Enemy Distance (Cavalry)";
        public const string EnemyDistanceCavalryHint = "{=BB_066}Same as above, for the biggest cavalry formation. AI decision-making only. [Default: 50]";
        public const string EnemyDistanceArchers = "{=BB_067}Enemy Distance (Archers)";
        public const string EnemyDistanceArchersHint = "{=BB_068}Same as above, for any archer formation. Also requires archers to exceed the ratio below. AI decision-making only. [Default: 150]";
        public const string EnemyDistanceMountedArchers = "{=BB_069}Enemy Distance (Mounted Archers)";
        public const string EnemyDistanceMountedArchersHint = "{=BB_070}Same as above, for any mounted archer formation. Also requires mounted archers to exceed the ratio below. AI decision-making only. [Default: 150]";
        public const string RangedTroopRatio = "{=BB_071}Ranged Troop Ratio";
        public const string RangedTroopRatioHint = "{=BB_072}Archers must exceed this fraction of the army's total troops for the archer distance check above to apply. General only, AI decision-making only. [Default: 0.40]";
        public const string MountedArcherTroopRatio = "{=BB_073}Mounted Archer Troop Ratio";
        public const string MountedArcherTroopRatioHint = "{=BB_074}Mounted archers must exceed this fraction of the army's total troops for the mounted archer distance check above to apply. General only, AI decision-making only. [Default: 0.30]";

        public const string MinimumEnemyDistanceInfantry = "{=BB_075}Minimum Enemy Distance (Infantry)";
        public const string MinimumEnemyDistanceInfantryHint = "{=BB_076}Enemies closer than this to the biggest infantry formation are already in contact, so Movement Speed Boost won't trigger. AI decision-making only. [Default: 50]";
        public const string EnemyRadiusInfantry = "{=BB_077}Enemy Radius (Infantry)";
        public const string EnemyRadiusInfantryHint = "{=BB_078}Maximum distance the nearest enemy formation can be from the biggest infantry formation for Movement Speed Boost to become available. AI decision-making only. [Default: 200]";
        public const string MinimumEnemyDistanceCavalry = "{=BB_079}Minimum Enemy Distance (Cavalry)";
        public const string MinimumEnemyDistanceCavalryHint = "{=BB_080}Same as above, for the biggest cavalry formation. AI decision-making only. [Default: 50]";
        public const string EnemyRadiusCavalry = "{=BB_081}Enemy Radius (Cavalry)";
        public const string EnemyRadiusCavalryHint = "{=BB_082}Same as above, for the biggest cavalry formation. AI decision-making only. [Default: 200]";
        public const string MinimumEnemyDistanceArchers = "{=BB_083}Minimum Enemy Distance (Archers)";
        public const string MinimumEnemyDistanceArchersHint = "{=BB_084}Same as above, for any archer formation. AI decision-making only. [Default: 30]";
        public const string EnemyRadiusArchers = "{=BB_085}Enemy Radius (Archers)";
        public const string EnemyRadiusArchersHint = "{=BB_086}Same as above, for any archer formation. AI decision-making only. [Default: 200]";
        public const string MinimumEnemyDistanceMountedArchers = "{=BB_087}Minimum Enemy Distance (Mounted Archers)";
        public const string MinimumEnemyDistanceMountedArchersHint = "{=BB_088}Same as above, for any mounted archer formation. AI decision-making only. [Default: 50]";
        public const string EnemyRadiusMountedArchers = "{=BB_089}Enemy Radius (Mounted Archers)";
        public const string EnemyRadiusMountedArchersHint = "{=BB_090}Same as above, for any mounted archer formation. AI decision-making only. [Default: 300]";

        public const string MoraleThreshold = "{=BB_091}Morale Threshold";
        public const string MoraleThresholdHint = "{=BB_092}Morale at or below which Morale Boost becomes available — army average for the general, own-formation average for captains. AI decision-making only. [Default: 60]";
        public const string GeneralSafeDistance = "{=BB_093}General Safe Distance";
        public const string GeneralSafeDistanceHint = "{=BB_094}For the general: every formation except mounted archers must be at least this far from its nearest enemy formation for Morale Boost to be considered safe. AI decision-making only. [Default: 50]";
        public const string CaptainSafeDistanceInfantry = "{=BB_095}Captain Safe Distance (Infantry)";
        public const string CaptainSafeDistanceInfantryHint = "{=BB_096}For captains: an infantry formation must be at least this far from its nearest enemy formation for Morale Boost to be considered safe. AI decision-making only. [Default: 100]";
        public const string CaptainSafeDistanceCavalry = "{=BB_097}Captain Safe Distance (Cavalry)";
        public const string CaptainSafeDistanceCavalryHint = "{=BB_098}Same as above, for a cavalry formation. AI decision-making only. [Default: 100]";
        public const string CaptainSafeDistanceArchers = "{=BB_099}Captain Safe Distance (Archers)";
        public const string CaptainSafeDistanceArchersHint = "{=BB_100}Same as above, for an archer formation. AI decision-making only. [Default: 100]";
        public const string CaptainSafeDistanceMountedArchers = "{=BB_101}Captain Safe Distance (Mounted Archers)";
        public const string CaptainSafeDistanceMountedArchersHint = "{=BB_102}Same as above, for a mounted archer formation. AI decision-making only. [Default: 50]";

        public const string WoundedTroopRatio = "{=BB_103}Wounded Troop Ratio";
        public const string WoundedTroopRatioHint = "{=BB_104}Fraction of a formation's troops that must be below full health for Health Regeneration Boost to become available. AI decision-making only. [Default: 0.20]";
        public const string MinimumSafeDistanceInfantry = "{=BB_105}Minimum Safe Distance (Infantry)";
        public const string MinimumSafeDistanceInfantryHint = "{=BB_106}The biggest infantry formation's nearest enemy formation (excluding mounted archers) must be at least this far away for Health Regeneration Boost to become available. AI decision-making only. [Default: 150]";
        public const string MinimumSafeDistanceCavalry = "{=BB_107}Minimum Safe Distance (Cavalry)";
        public const string MinimumSafeDistanceCavalryHint = "{=BB_108}Same as above, for a cavalry formation. AI decision-making only. [Default: 100]";
        public const string MinimumSafeDistanceArchers = "{=BB_109}Minimum Safe Distance (Archers)";
        public const string MinimumSafeDistanceArchersHint = "{=BB_110}Same as above, for an archer formation. AI decision-making only. [Default: 150]";
        public const string MinimumSafeDistanceMountedArchers = "{=BB_111}Minimum Safe Distance (Mounted Archers)";
        public const string MinimumSafeDistanceMountedArchersHint = "{=BB_112}Same as above, for a mounted archer formation. AI decision-making only. [Default: 100]";

        public const string EnableKillRewards = "{=BB_113}Enable Boost Refills on Kill";
        public const string EnableKillRewardsHint = "{=BB_114}Killing enemies in battle refills bonus boost uses for leaders. Applies to both AI and player. [Default: enabled]";
        public const string KillsRequiredForAIBoost = "{=BB_115}Kills Required for AI Refill";
        public const string KillsRequiredForAIBoostHint = "{=BB_116}Regular kills an AI leader needs to refill 1 random boost use. AI only. [Default: 1]";
        public const string KillsRequiredForPlayerBoost = "{=BB_117}Kills Required for Player Refill";
        public const string KillsRequiredForPlayerBoostHint = "{=BB_118}Regular kills the player needs to refill 1 random boost use. Player only. [Default: 5]";
        public const string MaxUsesPerBoostType = "{=BB_119}Max Uses Per Boost";
        public const string MaxUsesPerBoostTypeHint = "{=BB_120}The maximum number of uses a leader can hold for any single boost type, before being scaled by Leadership skill and the leader's Generosity trait. Applies to both AI and player. [Default: 5]";
        public const string AnnounceAIHeroKillBonus = "{=BB_121}Announce AI Hero-Kill Refill";
        public const string AnnounceAIHeroKillBonusHint = "{=BB_122}Shows a warning message when an AI leader kills an enemy hero and refills every boost. AI only. [Default: enabled]";

        public const string AdoptIBFormationCaptains = "{=BB_123}Adopt Immersive Battlefields Captains";
        public const string AdoptIBFormationCaptainsHint = "{=BB_124}If Immersive Battlefields is detected, adopt the captain it privately tracks for each formation as the real Formation Captain, so our boost system can recognize them. [Default: enabled]";
        public const string AssignFallbackFormationCaptains = "{=BB_125}Assign Fallback Formation Captains";
        public const string AssignFallbackFormationCaptainsHint = "{=BB_126}Assign our own captains to formations that lack one whenever Immersive Battlefields gives none (not installed, not in that battle, or no pick for that formation). Prefers heroes, falls back to the highest-level troop. [Default: enabled]";

        public const string EnableBoostIcons = "{=BB_136}Enable Boost Icons";
        public const string EnableBoostIconsHint = "{=BB_137}Shows icons above troops' heads in battle when they have an active boost. Disable to hide all boost icons entirely. [Default: enabled]";
        public const string BoostIconMaxOpacity = "{=BB_134}Maximum Icon Opacity";
        public const string BoostIconMaxOpacityHint = "{=BB_135}The highest opacity the boost icons above troops' heads can reach at medium distance. Icons still fade out when very close or very far away regardless of this setting; lowering it makes them more transparent overall. [Default: 1.00]";

        public const string LogForPlayerOnly = "{=BB_129}Log for Player Only";
        public const string LogForPlayerOnlyHint = "{=BB_130}If logging is enabled, this will only show logs for boosts initiated by the player. [Default: disabled]";
        public const string InfiniteBoosts = "{=BB_131}Infinite Boosts (Debug)";
        public const string InfiniteBoostsHint = "{=BB_132}Captains, generals, and the player never run out of boost uses or cooldowns. For testing only, not intended for normal play. [Default: disabled]";
        public const string LoggingEnabled = "{=BB_127}Logging for debugging";
        public const string LoggingEnabledHint = "{=BB_128}Logging for debugging. [Default: disabled]";
        #endregion

        #region Boost names
        public const string AttackDamage = "{=BB_013}Attack Damage";
        public const string AttackSpeed = "{=BB_014}Attack Speed";
        public const string Defence = "{=BB_015}Defence";
        public const string MovementSpeed = "{=BB_016}Movement Speed";
        public const string Morale = "{=BB_017}Morale";
        public const string HealthRegeneration = "{=BB_018}Health Regeneration";
        #endregion

        #region Battle messages
        public const string OnlyLeadersCanBoost = "{=BB_003}Only an Army General or Formation Captain can use boosts.";
        public const string BoostAlreadyActive = "{=BB_004}A boost is already active — wait for it to expire. ({BOOST}, {SECONDS}s left)";
        public const string ConditionsNotMet = "{=BB_005}Conditions not met or no uses remaining for this boost.";
        public const string HeroKillReward = "{=BB_006}You slew an enemy hero and gained a bonus {BOOST} boost!";
        public const string HeroKillRally = "{=BB_007}{LEADER} slew a hero and rallied every boost — trouble is coming!";
        public const string BoostAnnouncement = "{=BB_008}{LEADER} boosted {PRONOUN} {GROUP} with the {BOOST} boost.";
        public const string His = "{=BB_009}his";
        public const string Her = "{=BB_010}her";
        public const string Army = "{=BB_011}army";
        public const string Platoon = "{=BB_012}platoon";
        public const string TroopsAlreadyCarryBoost = "{=BB_160}Your troops already carry this boost from another leader.";
        #endregion

        #region Boost wheel
        public const string WheelGeneral = "{=BB_SVZEpou}General – whole army ({COUNT})";
        public const string WheelCaptain = "{=BB_QLjO2sw}Captain – {FORMATION} ({COUNT})";
        public const string WheelNoTroops = "{=BB_XwsKBrB}You lead no troops";
        public const string WheelTroopsAffected = "{=BB_7duRa7V}{PCT}% of troops ({COUNT})";
        public const string WheelTiming = "{=BB_D1tHs32}Lasts {DURATION}s · Cooldown {COOLDOWN}s";
        public const string WheelActiveBoost = "{=BB_wTNX6Hu}{BOOST}: {SECONDS}s left";
        public const string WheelNoUses = "{=BB_xcis18d}No uses left";
        public const string WheelReadyIn = "{=BB_4g15Bfq}Ready in {SECONDS}s";
        public const string WheelOwnBoostActive = "{=BB_5BecP7I}Wait for your active boost to end";
        public const string WheelHint = "{=BB_k52OQdz}Point at a boost and release to use it";
        public const string WheelRefill = "{=BB_G0WnloB}Bonus boost from kills";
        #endregion

        #region Encyclopedia
        public const string StartingBoosts = "{=BB_138}Starting Boosts";
        public const string MaxUsesPerBoost = "{=BB_139}Max Uses per Boost";
        public const string TroopsAffected = "{=BB_140}Troops Affected";
        public const string BoostDuration = "{=BB_141}Boost Duration";
        public const string BoostCooldown = "{=BB_142}Boost Cooldown";
        public const string BonusRange = "{=BB_143}+{MIN}% – +{MAX}%";
        public const string MoraleGainValue = "{=BB_144}+{GAIN} morale";
        public const string HealValue = "{=BB_145}+{AMOUNT} HP / {INTERVAL}s";
        public const string Percent = "{=BB_146}{PCT}%";
        public const string Seconds = "{=BB_147}{SECONDS}s";
        public const string StartingBoostsHint = "{=BB_148}Boost uses granted when a battle starts, based on age and Generosity.";
        public const string AgeLine = "{=BB_149}Age {AGE}: {BASE}";
        public const string TraitLine = "{=BB_150}{TRAIT} {LEVEL}: {EFFECT}";
        public const string MaxUsesHint = "{=BB_151}Most uses of a single boost type this hero can hold in one battle.";
        public const string LeadershipLine = "{=BB_152}Leadership {VALUE}: {BASE}";
        public const string TroopsAffectedHint = "{=BB_153}Share of followers that receive this hero's boosts, based on Leadership ({VALUE}/{MAX}).";
        public const string DurationHint = "{=BB_154}How long this hero's boosts last. Base: {BASE}s.";
        public const string CooldownHint = "{=BB_155}Time before the same boost type is ready again. Base: {BASE}s.";
        public const string SkillBoostHint = "{=BB_156}Effect on troops, from untrained (troop skill 0) to elite (troop skill {MAXSKILL}). Leadership weighs 30%, the troop's own skill 70%.";
        public const string NoTraitInfluence = "{=BB_157}No trait influence.";
        public const string MoraleHint = "{=BB_158}Exact value — based on this hero's Leadership and Charm ({CHARM}).";
        public const string HealHint = "{=BB_159}Exact value — based on this hero's Leadership and Medicine ({MEDICINE}). Heals every {INTERVAL}s while the boost is active.";
        #endregion
    }
}
