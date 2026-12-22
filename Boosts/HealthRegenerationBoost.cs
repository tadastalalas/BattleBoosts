using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Boosts;

internal sealed class HealthRegenerationBoost : IBoost, ITickableBoost
{
    private const float RegenTickTolerance = 0.01f; // absorbs float drift vs. Timer

    public bool IsConditionMet(Agent leader)
    {
        CategoryDistances minSafeDistances = new(
            ModSettings.HealthRegenerationBoostMinSafeDistance,
            ModSettings.HealthRegenerationBoostMinSafeDistanceCavalry,
            ModSettings.HealthRegenerationBoostMinSafeDistanceRanged,
            ModSettings.HealthRegenerationBoostMinSafeDistanceMountedArchers);

        return BoostConditionHelper.IsHealthRegenConditionMet(leader, minSafeDistances, ModSettings.HealthRegenerationWoundedTroopRatioThreshold);
    }

    public ActiveBoost? Init(Agent agent, Agent leader, TraitProfile traits)
    {
        float duration = BoostHelper.GetDuration(traits);
        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent, "[HealthRegenerationBoost] Activated.");
        return new ActiveBoost(leader, BoostType.HealthRegenerationBoost, duration) { Traits = traits, HealthRegenInterval = MathF.Min(ModSettings.HealthRegenerationInterval, duration) };
    }

    public void Remove(Agent agent, ActiveBoost boost) { }

    public void Tick(Agent agent, ActiveBoost boost, float dt)
    {
        if (!agent.IsActive()) return;
        boost.HealthRegenTimer += dt;

        if (boost.HealthRegenTimer + RegenTickTolerance < boost.HealthRegenInterval) return;
        boost.HealthRegenTimer -= boost.HealthRegenInterval;

        int strength = ModSettings.TraitInfluenceStrength;
        float multiplier = BoostHelper.CalculateBoostMultiplier(boost.Leader, agent, BoostType.HealthRegenerationBoost, boost.Traits);
        // Mercy sets the heal ceiling; Cautious lords (negative Valor) add a compensating rider on the amount.
        float healFraction = TraitInfluence.SignedFraction(boost.Traits.Mercy, strength) + TraitInfluence.Rider(boost.Traits.Valor, strength);
        float normalCap = TraitInfluence.NormalCap(strength);
        healFraction = MathF.Clamp(healFraction, -normalCap, normalCap);
        float effectiveHealAmount = MathF.Clamp(ModSettings.HealthRegenerationAmount * (1f + healFraction), ModConfiguration.HealthRegenerationAmountMin, ModConfiguration.HealthRegenerationAmountMax);
        float healAmount = effectiveHealAmount * multiplier;
        float before = agent.Health;
        agent.Health = MathF.Min(agent.HealthLimit, agent.Health + healAmount);

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent, $"[HealthRegenerationBoost] Health: {before:0} → {agent.Health:0} (+{agent.Health - before:0})");
    }
}