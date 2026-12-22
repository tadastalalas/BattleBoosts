using BattleBoosts.Compat;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts;

internal sealed class AttackDamageBoost : IBoost, IDrivenPropertyBoost
{
    public bool IsConditionMet(Agent leader) => BoostConditionHelper.IsCombatConditionMet(leader);

    public ActiveBoost? Init(Agent agent, Agent leader, TraitProfile traits)
    {
        float duration = BoostHelper.GetDuration(traits);

        float m = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.AttackDamageBoost, traits);
        AgentDrivenProperties p = agent.AgentDrivenProperties;
        ActiveBoost active = new(leader, BoostType.AttackDamageBoost, duration)
        {
            OriginalDamageMultiplierBonus = p.DamageMultiplierBonus,
            Multiplier = m,
            Traits = traits
        };

        if (RBMCompat.IsRBMActive)
        {
            if (BbLog.IsDebugEnabledFor(agent))
                BbLog.DebugFor(agent, $"[AttackDamageBoost] RBM active — applied via postfix patch (Bonus:{active.OriginalDamageMultiplierBonus:0.00})");
            return active;
        }

        p.DamageMultiplierBonus = active.OriginalDamageMultiplierBonus + (m - 1f);
        agent.UpdateCustomDrivenProperties();

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent, $"[AttackDamageBoost] DamageMultiplierBonus: {active.OriginalDamageMultiplierBonus:0.00} → {p.DamageMultiplierBonus:0.00} (x{m:0.00})");

        return active;
    }

    public bool Reapply(Agent recalculatedAgent, ActiveBoost boost)
    {
        if (RBMCompat.IsRBMActive || recalculatedAgent.IsMount) return false;
        AgentDrivenProperties p = recalculatedAgent.AgentDrivenProperties;
        boost.OriginalDamageMultiplierBonus = p.DamageMultiplierBonus;
        p.DamageMultiplierBonus += boost.Multiplier - 1f;
        return true;
    }

    public void Remove(Agent agent, ActiveBoost boost)
    {
        if (RBMCompat.IsRBMActive || !agent.IsActive()) return;

        AgentDrivenProperties p = agent.AgentDrivenProperties;
        p.DamageMultiplierBonus = boost.OriginalDamageMultiplierBonus;
        agent.UpdateCustomDrivenProperties();

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent, $"[AttackDamageBoost] Expired. DamageMultiplierBonus restored → {boost.OriginalDamageMultiplierBonus:0.00}");
    }
}