using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts;

internal sealed class MovementSpeedBoost : IBoost, IDrivenPropertyBoost
{
    public bool IsConditionMet(Agent leader)
    {
        CategoryRanges thresholds = new(
            new CategoryRange(ModSettings.MovementSpeedBoostMinimumEnemyDistance, ModSettings.MovementSpeedBoostEnemyRadius),
            new CategoryRange(ModSettings.MovementSpeedBoostMinimumEnemyDistanceCavalry, ModSettings.MovementSpeedBoostEnemyRadiusCavalry),
            new CategoryRange(ModSettings.MovementSpeedBoostMinimumEnemyDistanceRanged, ModSettings.MovementSpeedBoostEnemyRadiusRanged),
            new CategoryRange(ModSettings.MovementSpeedBoostMinimumEnemyDistanceMountedArchers, ModSettings.MovementSpeedBoostEnemyRadiusMountedArchers));

        return BoostConditionHelper.IsRangeBandConditionMet(leader, thresholds);
    }

    public ActiveBoost? Init(Agent agent, Agent leader, TraitProfile traits)
    {
        float duration = BoostHelper.GetDuration(traits);

        float m = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.MovementSpeedBoost, traits);

        if (agent.HasMount)
        {
            Agent target = agent.MountAgent;
            if (target == null) return null;

            float originalMountSpeed = target.AgentDrivenProperties.MountSpeed;
            if (originalMountSpeed <= 0f)
            {
                if (BbLog.IsDebugEnabledFor(agent))
                    BbLog.DebugFor(agent, "[MovementSpeedBoost] Skipped mount boost — MountAgent.MountSpeed was 0 (not yet computed by game).");
                return null;
            }

            ActiveBoost active = new(leader, BoostType.MovementSpeedBoost, duration)
            {
                OriginalMountSpeed = originalMountSpeed,
                BoostedMount = target,
                Multiplier = m,
                Traits = traits
            };

            target.AgentDrivenProperties.MountSpeed = originalMountSpeed * m;
            target.UpdateCustomDrivenProperties();

            if (BbLog.IsDebugEnabledFor(agent))
                BbLog.DebugFor(agent, $"[MovementSpeedBoost] MountSpeed: {originalMountSpeed:0.000} → {target.AgentDrivenProperties.MountSpeed:0.000}");
            return active;
        }

        float originalFootMaxSpeed = agent.AgentDrivenProperties.MaxSpeedMultiplier;

        ActiveBoost footActive = new(leader, BoostType.MovementSpeedBoost, duration)
        {
            OriginalFootMaxSpeed = originalFootMaxSpeed,
            Multiplier = m,
            Traits = traits
        };

        agent.AgentDrivenProperties.MaxSpeedMultiplier = originalFootMaxSpeed * m;
        agent.UpdateCustomDrivenProperties();

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent, $"[MovementSpeedBoost] MaxSpeedMultiplier: {originalFootMaxSpeed:0.000} → {agent.AgentDrivenProperties.MaxSpeedMultiplier:0.000}");
        return footActive;
    }

    public bool Reapply(Agent recalculatedAgent, ActiveBoost boost)
    {
        AgentDrivenProperties p = recalculatedAgent.AgentDrivenProperties;
        if (boost.BoostedMount != null)
        {
            if (recalculatedAgent != boost.BoostedMount || p.MountSpeed <= 0f) return false;
            boost.OriginalMountSpeed = p.MountSpeed;
            p.MountSpeed *= boost.Multiplier;
            return true;
        }

        if (recalculatedAgent.IsMount) return false;
        boost.OriginalFootMaxSpeed = p.MaxSpeedMultiplier;
        p.MaxSpeedMultiplier *= boost.Multiplier;
        return true;
    }

    public void Remove(Agent agent, ActiveBoost boost)
    {
        if (boost.BoostedMount != null)
        {
            if (boost.BoostedMount.IsActive())
            {
                boost.BoostedMount.AgentDrivenProperties.MountSpeed = boost.OriginalMountSpeed;
                boost.BoostedMount.UpdateCustomDrivenProperties();
                if (BbLog.IsDebugEnabledFor(agent))
                    BbLog.DebugFor(agent, $"[MovementSpeedBoost] Expired (mounted). MountSpeed restored → {boost.OriginalMountSpeed:0.000}");
            }
        }
        else if (agent.IsActive())
        {
            agent.AgentDrivenProperties.MaxSpeedMultiplier = boost.OriginalFootMaxSpeed;
            agent.UpdateCustomDrivenProperties();
            if (BbLog.IsDebugEnabledFor(agent))
                BbLog.DebugFor(agent, $"[MovementSpeedBoost] Expired (on foot). MaxSpeedMultiplier restored → {boost.OriginalFootMaxSpeed:0.000}");
        }
    }
}