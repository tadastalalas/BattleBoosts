using BattleBoosts.Compat;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts;

internal sealed class DefenceBoost : IBoost, IDrivenPropertyBoost
{
    public bool IsConditionMet(Agent leader) => BoostConditionHelper.IsCombatConditionMet(leader);

    public ActiveBoost? Init(Agent agent, Agent leader, TraitProfile traits)
    {
        float duration = BoostHelper.GetDuration(traits);

        float m = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.DefenceBoost, traits);
        AgentDrivenProperties p = agent.AgentDrivenProperties;
        ActiveBoost active = new(leader, BoostType.DefenceBoost, duration)
        {
            OriginalArmorHead = p.ArmorHead,
            OriginalArmorTorso = p.ArmorTorso,
            OriginalArmorArms = p.ArmorArms,
            OriginalArmorLegs = p.ArmorLegs,
            Multiplier = m,
            Traits = traits
        };

        // Horse armor uses its own driven property regardless of hit location — boost it directly.
        if (agent.HasMount && agent.MountAgent != null)
        {
            Agent mount = agent.MountAgent;
            float originalMountArmor = mount.AgentDrivenProperties.ArmorTorso;
            active.BoostedMount = mount;
            active.OriginalMountArmorTorso = originalMountArmor;

            mount.AgentDrivenProperties.ArmorTorso = originalMountArmor * m;
            mount.UpdateCustomDrivenProperties();

            if (BbLog.IsDebugEnabledFor(agent))
                BbLog.DebugFor(agent, $"[DefenceBoost] Mount ArmorTorso: {originalMountArmor:0.0} → {mount.AgentDrivenProperties.ArmorTorso:0.0}");
        }

        if (RCMCompat.IsRCMActive)
            RCMCompat.InvalidateAgentArmorCache(agent);

        if (RCMCompat.IsRCMActive || RBMCompat.IsRBMActive)
        {
            if (BbLog.IsDebugEnabledFor(agent))
                BbLog.DebugFor(agent, "[DefenceBoost] External combat mod active — rider body armor applied via postfix patch " +
                    $"(Head:{active.OriginalArmorHead:0.0} Torso:{active.OriginalArmorTorso:0.0} Arms:{active.OriginalArmorArms:0.0} Legs:{active.OriginalArmorLegs:0.0})");
            return active;
        }

        p.ArmorHead = active.OriginalArmorHead * m;
        p.ArmorTorso = active.OriginalArmorTorso * m;
        p.ArmorArms = active.OriginalArmorArms * m;
        p.ArmorLegs = active.OriginalArmorLegs * m;
        agent.UpdateCustomDrivenProperties();

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent,
                $"[DefenceBoost] Head: {active.OriginalArmorHead:0.0} → {p.ArmorHead:0.0} | " +
                $"Torso: {active.OriginalArmorTorso:0.0} → {p.ArmorTorso:0.0} | " +
                $"Arms: {active.OriginalArmorArms:0.0} → {p.ArmorArms:0.0} | " +
                $"Legs: {active.OriginalArmorLegs:0.0} → {p.ArmorLegs:0.0}  (x{m:0.00})");

        return active;
    }

    public bool Reapply(Agent recalculatedAgent, ActiveBoost boost)
    {
        AgentDrivenProperties p = recalculatedAgent.AgentDrivenProperties;
        if (recalculatedAgent.IsMount)
        {
            if (recalculatedAgent != boost.BoostedMount) return false;
            boost.OriginalMountArmorTorso = p.ArmorTorso;
            p.ArmorTorso *= boost.Multiplier;
            return true;
        }

        if (RCMCompat.IsRCMActive || RBMCompat.IsRBMActive) return false;
        boost.OriginalArmorHead = p.ArmorHead;
        boost.OriginalArmorTorso = p.ArmorTorso;
        boost.OriginalArmorArms = p.ArmorArms;
        boost.OriginalArmorLegs = p.ArmorLegs;
        p.ArmorHead *= boost.Multiplier;
        p.ArmorTorso *= boost.Multiplier;
        p.ArmorArms *= boost.Multiplier;
        p.ArmorLegs *= boost.Multiplier;
        return true;
    }

    public void Remove(Agent agent, ActiveBoost boost)
    {
        if (boost.BoostedMount != null && boost.BoostedMount.IsActive())
        {
            boost.BoostedMount.AgentDrivenProperties.ArmorTorso = boost.OriginalMountArmorTorso;
            boost.BoostedMount.UpdateCustomDrivenProperties();
            if (BbLog.IsDebugEnabledFor(agent))
                BbLog.DebugFor(agent, $"[DefenceBoost] Mount ArmorTorso restored → {boost.OriginalMountArmorTorso:0.0}");
        }

        if (RCMCompat.IsRCMActive)
            RCMCompat.InvalidateAgentArmorCache(agent);

        if (RCMCompat.IsRCMActive || RBMCompat.IsRBMActive || !agent.IsActive())
            return;

        AgentDrivenProperties p = agent.AgentDrivenProperties;
        p.ArmorHead = boost.OriginalArmorHead;
        p.ArmorTorso = boost.OriginalArmorTorso;
        p.ArmorArms = boost.OriginalArmorArms;
        p.ArmorLegs = boost.OriginalArmorLegs;
        agent.UpdateCustomDrivenProperties();

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent,
                "[DefenceBoost] Expired. Armor restored — " +
                $"Head → {boost.OriginalArmorHead:0.0} | Torso → {boost.OriginalArmorTorso:0.0} | " +
                $"Arms → {boost.OriginalArmorArms:0.0} | Legs → {boost.OriginalArmorLegs:0.0}");
    }
}