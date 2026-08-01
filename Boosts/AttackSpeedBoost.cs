using BattleBoosts.Enums;
using BattleBoosts.Logging;
using BattleBoosts.Models;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts
{
    internal sealed class AttackSpeedBoost : IBoost, IDrivenPropertyBoost
    {
        public bool IsConditionMet(Agent leader, MCMSettings settings)
        {
            CategoryDistances thresholds = new(
                settings.AttackDamageBoostMaxEnemyDistance,
                settings.AttackDamageBoostMaxEnemyDistanceCavalry,
                settings.AttackDamageBoostMaxEnemyDistanceRanged,
                settings.AttackDamageBoostMaxEnemyDistanceMountedArchers);

            RatioGate ratioGate = new(settings.AttackDamageBoostRangedTroopRatioThreshold, settings.AttackDamageBoostMountedArcherTroopRatioThreshold);
            return BoostConditionHelper.IsMaxDistanceConditionMet(leader, thresholds, ratioGate);
        }

        public ActiveBoost? Init(Agent agent, Agent leader, MCMSettings settings, TraitProfile traits)
        {
            float duration = TraitInfluence.ScaleDirect(settings.BoostDuration, traits.Calculating, settings.TraitInfluenceStrength, 5f, 120f);
            
            float m = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.AttackSpeedBoost, settings, traits);
            var p = agent.AgentDrivenProperties;
            var active = new ActiveBoost(leader, BoostType.AttackSpeedBoost, duration)
            {
                OriginalSwingSpeed = p.SwingSpeedMultiplier,
                OriginalThrustOrRangedReadySpeed = p.ThrustOrRangedReadySpeedMultiplier,
                OriginalReloadSpeed = p.ReloadSpeed,
                Multiplier = m,
                Traits = traits
            };

            p.SwingSpeedMultiplier = active.OriginalSwingSpeed * m;
            p.ThrustOrRangedReadySpeedMultiplier = active.OriginalThrustOrRangedReadySpeed * m;
            p.ReloadSpeed = active.OriginalReloadSpeed * m;
            agent.UpdateCustomDrivenProperties();

            BoostLog.Write(agent,
                $"[AttackSpeedBoost] Swing: {active.OriginalSwingSpeed:0.000} → {p.SwingSpeedMultiplier:0.000} | " +
                $"Thrust: {active.OriginalThrustOrRangedReadySpeed:0.000} → {p.ThrustOrRangedReadySpeedMultiplier:0.000} | " +
                $"Reload: {active.OriginalReloadSpeed:0.000} → {p.ReloadSpeed:0.000}");

            return active;
        }
        
        public bool Reapply(Agent recalculatedAgent, ActiveBoost boost, MCMSettings settings)
        {
            if (recalculatedAgent.IsMount) return false;
            var p = recalculatedAgent.AgentDrivenProperties;
            boost.OriginalSwingSpeed = p.SwingSpeedMultiplier;
            boost.OriginalThrustOrRangedReadySpeed = p.ThrustOrRangedReadySpeedMultiplier;
            boost.OriginalReloadSpeed = p.ReloadSpeed;
            p.SwingSpeedMultiplier *= boost.Multiplier;
            p.ThrustOrRangedReadySpeedMultiplier *= boost.Multiplier;
            p.ReloadSpeed *= boost.Multiplier;
            return true;
        }

        public void Remove(Agent agent, ActiveBoost boost, MCMSettings settings)
        {
            if (!agent.IsActive()) return;
            
            var p = agent.AgentDrivenProperties;
            p.SwingSpeedMultiplier = boost.OriginalSwingSpeed;
            p.ThrustOrRangedReadySpeedMultiplier = boost.OriginalThrustOrRangedReadySpeed;
            p.ReloadSpeed = boost.OriginalReloadSpeed;
            agent.UpdateCustomDrivenProperties();

            BoostLog.Write(agent,
                $"[AttackSpeedBoost] Expired. Swing → {boost.OriginalSwingSpeed:0.000} | " +
                $"Thrust → {boost.OriginalThrustOrRangedReadySpeed:0.000} | " +
                $"Reload → {boost.OriginalReloadSpeed:0.000}");
        }
    }
}