using BattleBoosts.Logging;
using BattleBoosts.Models;
using BattleBoosts.Enums;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Boosts
{
    internal sealed class HealthRegenerationBoost : IBoost, ITickableBoost
    {
        public bool IsConditionMet(Agent leader, MCMSettings settings)
        {
            CategoryDistances minSafeDistances = new(
                settings.HealthRegenerationBoostMinSafeDistance,
                settings.HealthRegenerationBoostMinSafeDistanceCavalry,
                settings.HealthRegenerationBoostMinSafeDistanceRanged,
                settings.HealthRegenerationBoostMinSafeDistanceMountedArchers);

            return BoostConditionHelper.IsHealthRegenConditionMet(leader, minSafeDistances, settings.HealthRegenerationWoundedTroopRatioThreshold);
        }

        public ActiveBoost? Init(Agent agent, Agent leader, MCMSettings settings, TraitProfile traits)
        {
            float duration = TraitInfluence.ScaleDirect(settings.BoostDuration, traits.Calculating, settings.TraitInfluenceStrength, 5f, 120f);
            BoostLog.Write(agent, "[HealthRegenerationBoost] Activated.");
            return new ActiveBoost(leader, BoostType.HealthRegenerationBoost, duration) { Traits = traits };
        }

        public void Remove(Agent agent, ActiveBoost boost, MCMSettings settings) { }

        public void Tick(Agent agent, ActiveBoost boost, MCMSettings settings, float dt)
        {
            if (!agent.IsActive()) return;

            // Cap to BoostDuration so a longer interval can never outlast the boost itself and heal 0 times.
            float interval = MathF.Min(settings.HealthRegenerationInterval, settings.BoostDuration);
            boost.HealthRegenTimer += dt;
            if (boost.HealthRegenTimer < interval) return;
            boost.HealthRegenTimer -= interval;

            float multiplier = BoostHelper.CalculateBoostMultiplier(boost.Leader, agent, BoostType.HealthRegenerationBoost, settings, boost.Traits);
            // Mercy sets the heal ceiling; Cautious lords (negative Valor) add a compensating rider on the amount.
            float healFraction = TraitInfluence.SignedFraction(boost.Traits.Mercy, settings.TraitInfluenceStrength)
                                 + TraitInfluence.Rider(boost.Traits.Valor, settings.TraitInfluenceStrength);
            float normalCap = TraitInfluence.NormalCap(settings.TraitInfluenceStrength);
            healFraction = MathF.Clamp(healFraction, -normalCap, normalCap);
            float effectiveHealAmount = MathF.Clamp(settings.HealthRegenerationAmount * (1f + healFraction), 1f, 20f);
            float healAmount = effectiveHealAmount * multiplier;
            float before = agent.Health;
            agent.Health = MathF.Min(agent.HealthLimit, agent.Health + healAmount);

            BoostLog.Write(agent, $"[HealthRegenerationBoost] Health: {before:0} → {agent.Health:0} (+{agent.Health - before:0})");
        }
    }
}