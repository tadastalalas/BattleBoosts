using System.Collections.Generic;
using BattleBoosts.Boosts;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Missions;

// Active boosts per agent: timers, ticking boosts, expiry and re-applying after the engine recalculates stats.
internal class BoostHandler : ITickable
{
    private readonly Dictionary<BoostType, IBoost> _boosts;
    private readonly Dictionary<Agent, Dictionary<BoostType, ActiveBoost>> _activeBoosts = new();
    private readonly List<(Agent Agent, BoostType Type)> _expiredScratch = new();

    public IReadOnlyDictionary<Agent, Dictionary<BoostType, ActiveBoost>> ActiveBoosts => _activeBoosts;

    public BoostHandler(Dictionary<BoostType, IBoost> boosts) => _boosts = boosts;

    public void Update(float dt)
    {
        _expiredScratch.Clear();
        foreach (KeyValuePair<Agent, Dictionary<BoostType, ActiveBoost>> agentEntry in _activeBoosts)
        {
            foreach (KeyValuePair<BoostType, ActiveBoost> boostEntry in agentEntry.Value)
            {
                boostEntry.Value.Timer -= dt;
                if (_boosts[boostEntry.Key] is ITickableBoost tickableBoost)
                    tickableBoost.Tick(agentEntry.Key, boostEntry.Value, dt);
                if (boostEntry.Value.Timer <= 0)
                    _expiredScratch.Add((agentEntry.Key, boostEntry.Key));
            }
        }

        for (int i = 0; i < _expiredScratch.Count; i++)
        {
            (Agent agent, BoostType boostType) = _expiredScratch[i];
            if (!_activeBoosts.TryGetValue(agent, out Dictionary<BoostType, ActiveBoost> boosts) || !boosts.TryGetValue(boostType, out ActiveBoost boost))
                continue;

            _boosts[boostType].Remove(agent, boost);
            boosts.Remove(boostType);
            if (boosts.Count == 0) _activeBoosts.Remove(agent);

            if (BbLog.IsDebugEnabled)
                BbLog.Debug($"[ApplyBoost] EXPIRED — {agent.Name}(#{agent.Index})'s {boostType} (from {boost.Leader?.Name}(#{boost.Leader?.Index})) removed. Remaining types on this agent: {boosts.Count}.");
        }
    }

    public void OnAgentRemoved(Agent agent)
    {
        if (!_activeBoosts.TryGetValue(agent, out Dictionary<BoostType, ActiveBoost> boosts)) return;
        foreach (KeyValuePair<BoostType, ActiveBoost> kvp in boosts)
            _boosts[kvp.Key].Remove(agent, kvp.Value);
        _activeBoosts.Remove(agent);
    }

    public void ApplyBoost(Agent agent, Agent leader, BoostType boostType, TraitProfile traits)
    {
        if (agent == null) return;

        if (_activeBoosts.TryGetValue(agent, out Dictionary<BoostType, ActiveBoost> existing) && existing.ContainsKey(boostType))
        {
            if (BbLog.IsDebugEnabled)
                BbLog.Debug($"[ApplyBoost] BLOCKED — {agent.Name}(#{agent.Index}) already has {boostType} active (from {existing[boostType].Leader?.Name}(#{existing[boostType].Leader?.Index})). Attempted by {leader.Name}(#{leader.Index}).");
            return;
        }

        ActiveBoost? activeBoost = _boosts[boostType].Init(agent, leader, traits);
        if (activeBoost == null) return;

        if (!_activeBoosts.TryGetValue(agent, out Dictionary<BoostType, ActiveBoost> boosts))
        {
            boosts = new Dictionary<BoostType, ActiveBoost>();
            _activeBoosts[agent] = boosts;
        }

        boosts[boostType] = activeBoost;

        if (BbLog.IsDebugEnabled)
            BbLog.Debug($"[ApplyBoost] APPLIED — {agent.Name}(#{agent.Index}) now has {boostType} from {leader.Name}(#{leader.Index}) (active types on this agent: {boosts.Count} [{string.Join(",", boosts.Keys)}]).");
    }

    public void OnAgentPropertiesRecalculated(Agent agent)
    {
        if (_activeBoosts.Count == 0) return;

        Agent? owner = agent.IsMount ? agent.RiderAgent : agent;
        if (owner == null || !_activeBoosts.TryGetValue(owner, out Dictionary<BoostType, ActiveBoost> boosts)) return;

        bool applied = false;
        foreach (KeyValuePair<BoostType, ActiveBoost> kvp in boosts)
        {
            if (_boosts[kvp.Key] is IDrivenPropertyBoost drivenPropertyBoost && drivenPropertyBoost.Reapply(agent, kvp.Value))
                applied = true;
        }

        if (!applied) return;
        agent.UpdateCustomDrivenProperties();

        if (BbLog.IsDebugEnabled)
            BbLog.Debug($"[ReapplyBoost] Engine recalculated properties of {agent.Name}(#{agent.Index}) — re-applied active boosts of {owner.Name}(#{owner.Index}).");
    }

    public bool AreConditionsMetFor(Agent leader, BoostType boostType) => _boosts.TryGetValue(boostType, out IBoost boost) && boost.IsConditionMet(leader);

    public bool IsDefenceBoostActiveFor(Agent agent) => HasActiveBoostOfType(agent, BoostType.DefenceBoost);

    public bool IsAttackDamageBoostActiveFor(Agent agent) => HasActiveBoostOfType(agent, BoostType.AttackDamageBoost);

    public bool HasAnyActiveBoost(Agent agent) => _activeBoosts.TryGetValue(agent, out Dictionary<BoostType, ActiveBoost> boosts) && boosts.Count > 0;

    public bool HasActiveBoostOfType(Agent agent, BoostType boostType) =>
        _activeBoosts.TryGetValue(agent, out Dictionary<BoostType, ActiveBoost> boosts) && boosts.ContainsKey(boostType);

    public ActiveBoost? GetActiveBoost(Agent agent, BoostType boostType) =>
        _activeBoosts.TryGetValue(agent, out Dictionary<BoostType, ActiveBoost> boosts) && boosts.TryGetValue(boostType, out ActiveBoost boost) ? boost : null;

    public ActiveBoost? GetOwnActiveBoost(Agent leader)
    {
        if (!_activeBoosts.TryGetValue(leader, out Dictionary<BoostType, ActiveBoost> boosts)) return null;
        foreach (KeyValuePair<BoostType, ActiveBoost> kvp in boosts)
        {
            if (kvp.Value.Leader == leader) return kvp.Value;
        }

        return null;
    }
}