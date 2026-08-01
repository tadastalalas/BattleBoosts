using BattleBoosts.Enums;
using BattleBoosts.Logging;
using BattleBoosts.Models;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts
{
    internal sealed class MovementSpeedBoost : IBoost, IDrivenPropertyBoost
    {
        public bool IsConditionMet(Agent leader, MCMSettings settings)
        {
            CategoryRanges thresholds = new(
                new CategoryRange(settings.MovementSpeedBoostMinimumEnemyDistance, settings.MovementSpeedBoostEnemyRadius),
                new CategoryRange(settings.MovementSpeedBoostMinimumEnemyDistanceCavalry, settings.MovementSpeedBoostEnemyRadiusCavalry),
                new CategoryRange(settings.MovementSpeedBoostMinimumEnemyDistanceRanged, settings.MovementSpeedBoostEnemyRadiusRanged),
                new CategoryRange(settings.MovementSpeedBoostMinimumEnemyDistanceMountedArchers, settings.MovementSpeedBoostEnemyRadiusMountedArchers));

            return BoostConditionHelper.IsRangeBandConditionMet(leader, thresholds);
        }

        public ActiveBoost? Init(Agent agent, Agent leader, MCMSettings settings, TraitProfile traits)
        {
            float duration = TraitInfluence.ScaleDirect(settings.BoostDuration, traits.Calculating, settings.TraitInfluenceStrength, 5f, 120f);
            
            float m = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.MovementSpeedBoost, settings, traits);

            if (agent.HasMount)
            {
                Agent target = agent.MountAgent;
                if (target == null) return null;

                float originalMountSpeed = target.AgentDrivenProperties.MountSpeed;
                if (originalMountSpeed <= 0f)
                {
                    BoostLog.Write(agent, "[MovementSpeedBoost] Skipped mount boost — MountAgent.MountSpeed was 0 (not yet computed by game).");
                    return null;
                }

                var active = new ActiveBoost(leader, BoostType.MovementSpeedBoost, duration)
                {
                    OriginalMountSpeed = originalMountSpeed,
                    BoostedMount = target,
                    Multiplier = m,
                    Traits = traits
                };

                target.AgentDrivenProperties.MountSpeed = originalMountSpeed * m;
                target.UpdateCustomDrivenProperties();

                BoostLog.Write(agent, $"[MovementSpeedBoost] MountSpeed: {originalMountSpeed:0.000} → {target.AgentDrivenProperties.MountSpeed:0.000}");
                return active;
            }

            float originalFootMaxSpeed = agent.AgentDrivenProperties.MaxSpeedMultiplier;

            var footActive = new ActiveBoost(leader, BoostType.MovementSpeedBoost, duration)
            {
                OriginalFootMaxSpeed = originalFootMaxSpeed,
                Multiplier = m,
                Traits = traits
            };

            agent.AgentDrivenProperties.MaxSpeedMultiplier = originalFootMaxSpeed * m;
            agent.UpdateCustomDrivenProperties();

            BoostLog.Write(agent, $"[MovementSpeedBoost] MaxSpeedMultiplier: {originalFootMaxSpeed:0.000} → {agent.AgentDrivenProperties.MaxSpeedMultiplier:0.000}");
            return footActive;
        }
        
        public bool Reapply(Agent recalculatedAgent, ActiveBoost boost, MCMSettings settings)
        {
            var p = recalculatedAgent.AgentDrivenProperties;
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

        public void Remove(Agent agent, ActiveBoost boost, MCMSettings settings)
        {
            if (boost.BoostedMount != null)
            {
                if (boost.BoostedMount.IsActive())
                {
                    boost.BoostedMount.AgentDrivenProperties.MountSpeed = boost.OriginalMountSpeed;
                    boost.BoostedMount.UpdateCustomDrivenProperties();
                    BoostLog.Write(agent, $"[MovementSpeedBoost] Expired (mounted). MountSpeed restored → {boost.OriginalMountSpeed:0.000}");
                }
            }
            else if (agent.IsActive())
            {
                agent.AgentDrivenProperties.MaxSpeedMultiplier = boost.OriginalFootMaxSpeed;
                agent.UpdateCustomDrivenProperties();
                BoostLog.Write(agent, $"[MovementSpeedBoost] Expired (on foot). MaxSpeedMultiplier restored → {boost.OriginalFootMaxSpeed:0.000}");
            }
        }
    }
}