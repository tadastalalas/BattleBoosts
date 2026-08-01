using BattleBoosts.Enums;
using BattleBoosts.Logging;
using BattleBoosts.Models;
using BattleBoosts.Patches;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts
{
    internal sealed class AttackDamageBoost : IBoost, IDrivenPropertyBoost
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
            
            float m = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.AttackDamageBoost, settings, traits);
            var p = agent.AgentDrivenProperties;
            var active = new ActiveBoost(leader, BoostType.AttackDamageBoost, duration)
            {
                OriginalDamageMultiplierBonus = p.DamageMultiplierBonus,
                Multiplier = m,
                Traits = traits
            };

            if (RBMCompatibility.IsRBMActive)
            {
                BoostLog.Write(agent, $"[AttackDamageBoost] RBM active — applied via postfix patch " +
                                      $"(Bonus:{active.OriginalDamageMultiplierBonus:0.00})");
                return active;
            }

            p.DamageMultiplierBonus = active.OriginalDamageMultiplierBonus + (m - 1f);
            agent.UpdateCustomDrivenProperties();

            BoostLog.Write(agent,
                $"[AttackDamageBoost] DamageMultiplierBonus: {active.OriginalDamageMultiplierBonus:0.00} → {p.DamageMultiplierBonus:0.00} (x{m:0.00})");

            return active;
        }
        
        public bool Reapply(Agent recalculatedAgent, ActiveBoost boost, MCMSettings settings)
        {
            if (RBMCompatibility.IsRBMActive || recalculatedAgent.IsMount) return false;
            var p = recalculatedAgent.AgentDrivenProperties;
            boost.OriginalDamageMultiplierBonus = p.DamageMultiplierBonus;
            p.DamageMultiplierBonus += boost.Multiplier - 1f;
            return true;
        }

        public void Remove(Agent agent, ActiveBoost boost, MCMSettings settings)
        {
            if (RBMCompatibility.IsRBMActive || !agent.IsActive()) return;

            var p = agent.AgentDrivenProperties;
            p.DamageMultiplierBonus = boost.OriginalDamageMultiplierBonus;
            agent.UpdateCustomDrivenProperties();

            BoostLog.Write(agent, $"[AttackDamageBoost] Expired. DamageMultiplierBonus restored → {boost.OriginalDamageMultiplierBonus:0.00}");
        }
    }
}