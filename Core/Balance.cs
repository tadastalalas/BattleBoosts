namespace BattleBoosts.Core;

// Gameplay numbers that are not player settings.
internal static class Balance
{
    #region Boost strength
    // Share of the boost bonus that comes from the leader's Leadership; the rest comes from the troop's own skill.
    internal const float LeadershipWeight = 0.3f;
    internal const float TroopSkillWeight = 0.7f;

    // Morale reported for a leader without followers, so Morale Boost never triggers for them.
    internal const float NoFollowersMorale = 100f;

    // Non-hero captains have no leader skills: their battle tier substitutes (tier 3 = 100, tier 6 = 200).
    internal const int MaxSubstituteTier = 6;
    internal const int TierSkillCeiling = 200;
    #endregion

    #region Trait influence
    // Index = Trait Influence Strength setting (0 Off, 1 Subtle, 2 Moderate, 3 Strong).
    internal static readonly float[] TraitStrengthSteps = [0f, 0.15f, 0.30f, 0.50f];
    internal static readonly float[] TraitOverdriveSteps = [0f, 0.25f, 0.50f, 0.75f];
    internal static readonly float[] TraitAdditiveSteps = [0f, 0.5f, 1f, 1.5f];

    // Highest trait level (+2 / -2); a trait at this level gets the full step.
    internal const float MaxTraitLevel = 2f;

    // A negative trait's compensating edge is this share of what the trait costs.
    internal const float NegativeTraitRiderFactor = 0.5f;
    #endregion

    #region Boost uses
    internal const int HighLeadershipThreshold = 200;
    internal const int MidLeadershipThreshold = 100;
    internal const int UsesAtHighLeadership = 3;
    internal const int UsesAtMidLeadership = 2;
    internal const int UsesAtLowLeadership = 1;

    // Starting boosts grow from 1 at this age or younger to one per boost type at the max age or older.
    internal const float MinStartingBoostAge = 18f;
    internal const float MaxStartingBoostAge = 38f;
    #endregion

    #region AI decisions
    internal const float AIDecisionIntervalMin = 20f;
    internal const float AIDecisionIntervalMax = 60f;
    internal const float MinAIDecisionInterval = 10f;

    // A formation counts as moving at this speed or faster (Movement Speed Boost condition).
    internal const float MinimumMovingFormationSpeed = 0.75f;
    #endregion

    #region Cheering
    // Leaders and troops skip the cheer animation when an enemy is this close (metres).
    internal const float CheerEnemyProximityRadius = 5f;
    internal const float CheerAnimationDuration = 1f;

    // Followers receive the boost after the base delay plus a random extra delay.
    internal const float FollowerCheerBaseDelay = 1f;
    internal const float FollowerCheerExtraDelayMin = 0.1f;
    internal const float FollowerCheerExtraDelayMax = 1f;

    // Agent.SetActionChannel arguments for the cheer animation (the upper-body channel and vanilla's default blends).
    internal const int CheerActionChannel = 1;
    internal const float CheerBlendWithNextActionFactor = 0f;
    internal const float CheerActionSpeed = 1f;
    internal const float CheerBlendInPeriod = -0.2f;
    internal const float CheerBlendOutPeriodToNoAnim = 0.4f;
    internal const float CheerStartProgress = 0f;
    internal const float CheerBlendOutPeriod = -0.2f;
    internal const int CheerActionShift = 0;
    #endregion

    #region Formation captains
    internal const float CaptainCheckInterval = 5f;
    internal const int MinimumCaptainFormationSize = 10;
    #endregion

    #region Messages
    // Uses shown on the boost wheel while "Infinite Boosts (Debug)" is on.
    internal const int InfiniteBoostsDisplayedUses = 99;

    // Extra time the "rallied every boost" banner stays on screen for an enemy leader.
    internal const int HeroKillRallyExtraTimeMs = 2000;
    internal const string HeroKillRallySound = "event:/ui/notification/levelup";
    #endregion
}
