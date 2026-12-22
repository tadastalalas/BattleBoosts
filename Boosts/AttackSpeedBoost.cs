using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts;

internal sealed class AttackSpeedBoost : IBoost, IDrivenPropertyBoost
{
    public bool IsConditionMet(Agent leader) => BoostConditionHelper.IsCombatConditionMet(leader);

    public ActiveBoost? Init(Agent agent, Agent leader, TraitProfile traits)
    {
        float duration = BoostHelper.GetDuration(traits);

        float m = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.AttackSpeedBoost, traits);
        AgentDrivenProperties p = agent.AgentDrivenProperties;
        ActiveBoost active = new(leader, BoostType.AttackSpeedBoost, duration)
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

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent,
                $"[AttackSpeedBoost] Swing: {active.OriginalSwingSpeed:0.000} → {p.SwingSpeedMultiplier:0.000} | " +
                $"Thrust: {active.OriginalThrustOrRangedReadySpeed:0.000} → {p.ThrustOrRangedReadySpeedMultiplier:0.000} | " +
                $"Reload: {active.OriginalReloadSpeed:0.000} → {p.ReloadSpeed:0.000}");

        return active;
    }

    public bool Reapply(Agent recalculatedAgent, ActiveBoost boost)
    {
        if (recalculatedAgent.IsMount) return false;
        AgentDrivenProperties p = recalculatedAgent.AgentDrivenProperties;
        boost.OriginalSwingSpeed = p.SwingSpeedMultiplier;
        boost.OriginalThrustOrRangedReadySpeed = p.ThrustOrRangedReadySpeedMultiplier;
        boost.OriginalReloadSpeed = p.ReloadSpeed;
        p.SwingSpeedMultiplier *= boost.Multiplier;
        p.ThrustOrRangedReadySpeedMultiplier *= boost.Multiplier;
        p.ReloadSpeed *= boost.Multiplier;
        return true;
    }

    public void Remove(Agent agent, ActiveBoost boost)
    {
        if (!agent.IsActive()) return;

        AgentDrivenProperties p = agent.AgentDrivenProperties;
        p.SwingSpeedMultiplier = boost.OriginalSwingSpeed;
        p.ThrustOrRangedReadySpeedMultiplier = boost.OriginalThrustOrRangedReadySpeed;
        p.ReloadSpeed = boost.OriginalReloadSpeed;
        agent.UpdateCustomDrivenProperties();

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent,
                $"[AttackSpeedBoost] Expired. Swing → {boost.OriginalSwingSpeed:0.000} | " +
                $"Thrust → {boost.OriginalThrustOrRangedReadySpeed:0.000} | " +
                $"Reload → {boost.OriginalReloadSpeed:0.000}");
    }
}