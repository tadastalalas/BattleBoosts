using System.Collections.Generic;
using BattleBoosts.Boosts;
using BattleBoosts.Enums;
using BattleBoosts.Interfaces;
using BattleBoosts.Logging;
using BattleBoosts.Models;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Handlers
{
    internal class BoostHandler : ITickable
    {
        private readonly MCMSettings _settings;
        private readonly Dictionary<BoostType, IBoost> _boosts;
        private readonly Dictionary<Agent, Dictionary<BoostType, ActiveBoost>> _activeBoosts = new();
        private readonly List<(Agent Agent, BoostType Type)> _expiredScratch = new();

        public IReadOnlyDictionary<Agent, Dictionary<BoostType, ActiveBoost>> ActiveBoosts => _activeBoosts;

        public BoostHandler(MCMSettings settings, Dictionary<BoostType, IBoost> boosts)
        {
            _settings = settings;
            _boosts = boosts;
        }

        public void Update(float dt)
        {
            _expiredScratch.Clear();
            foreach (var agentEntry in _activeBoosts)
            {
                foreach (var boostEntry in agentEntry.Value)
                {
                    boostEntry.Value.Timer -= dt;
                    if (boostEntry.Value.Timer <= 0)
                    {
                        _expiredScratch.Add((agentEntry.Key, boostEntry.Key));
                        continue;
                    }

                    if (_boosts[boostEntry.Key] is ITickableBoost tickableBoost)
                        tickableBoost.Tick(agentEntry.Key, boostEntry.Value, _settings, dt);
                }
            }

            foreach (var (agent, boostType) in _expiredScratch)
            {
                if (!_activeBoosts.TryGetValue(agent, out var boosts) || !boosts.TryGetValue(boostType, out var boost))
                    continue;

                _boosts[boostType].Remove(agent, boost, _settings);
                boosts.Remove(boostType);
                if (boosts.Count == 0) _activeBoosts.Remove(agent);

                if (_settings.LoggingEnabled)
                    ModLogger.Write($"[ApplyBoost] EXPIRED — {agent.Name}(#{agent.Index})'s {boostType} (from {boost.Leader?.Name}(#{boost.Leader?.Index})) removed. Remaining types on this agent: {boosts.Count}.");
            }
        }

        public void OnAgentRemoved(Agent agent)
        {
            if (!_activeBoosts.TryGetValue(agent, out var boosts)) return;
            foreach (var kvp in boosts)
                _boosts[kvp.Key].Remove(agent, kvp.Value, _settings);
            _activeBoosts.Remove(agent);
        }

        public void ApplyBoost(Agent agent, Agent leader, BoostType boostType, TraitProfile traits)
        {
            if (agent == null) return;

            if (_activeBoosts.TryGetValue(agent, out var existing) && existing.ContainsKey(boostType))
            {
                if (_settings.LoggingEnabled)
                    ModLogger.Write($"[ApplyBoost] BLOCKED — {agent.Name}(#{agent.Index}) already has {boostType} active (from {existing[boostType].Leader?.Name}(#{existing[boostType].Leader?.Index})). Attempted by {leader.Name}(#{leader.Index}).");
                return;
            }

            var activeBoost = _boosts[boostType].Init(agent, leader, _settings, traits);
            if (activeBoost == null) return;

            if (!_activeBoosts.TryGetValue(agent, out var boosts))
            {
                boosts = new Dictionary<BoostType, ActiveBoost>();
                _activeBoosts[agent] = boosts;
            }
            boosts[boostType] = activeBoost;

            if (_settings.LoggingEnabled)
                ModLogger.Write($"[ApplyBoost] APPLIED — {agent.Name}(#{agent.Index}) now has {boostType} from {leader.Name}(#{leader.Index}) (active types on this agent: {boosts.Count} [{string.Join(",", boosts.Keys)}]).");
        }
        
        public void OnAgentPropertiesRecalculated(Agent agent)
        {
            if (_activeBoosts.Count == 0) return;

            Agent? owner = agent.IsMount ? agent.RiderAgent : agent;
            if (owner == null || !_activeBoosts.TryGetValue(owner, out var boosts)) return;

            bool applied = false;
            foreach (var kvp in boosts)
                if (_boosts[kvp.Key] is IDrivenPropertyBoost drivenPropertyBoost && drivenPropertyBoost.Reapply(agent, kvp.Value, _settings))
                    applied = true;

            if (!applied) return;
            agent.UpdateCustomDrivenProperties();

            if (_settings.LoggingEnabled)
                ModLogger.Write($"[ReapplyBoost] Engine recalculated properties of {agent.Name}(#{agent.Index}) — re-applied active boosts of {owner.Name}(#{owner.Index}).");
        }

        public bool AreConditionsMetFor(Agent leader, BoostType boostType)
            => _boosts.TryGetValue(boostType, out var boost) && boost.IsConditionMet(leader, _settings);
        
        public bool IsDefenceBoostActiveFor(Agent agent)
            => _activeBoosts.TryGetValue(agent, out var boosts) && boosts.ContainsKey(BoostType.DefenceBoost);
        
        public bool IsAttackDamageBoostActiveFor(Agent agent)
            => _activeBoosts.TryGetValue(agent, out var boosts) && boosts.ContainsKey(BoostType.AttackDamageBoost);

        public bool HasAnyActiveBoost(Agent agent)
            => _activeBoosts.TryGetValue(agent, out var boosts) && boosts.Count > 0;
        
        public bool HasActiveBoostOfType(Agent agent, BoostType boostType)
            => _activeBoosts.TryGetValue(agent, out var boosts) && boosts.ContainsKey(boostType);
        
        public ActiveBoost? GetActiveBoost(Agent agent, BoostType boostType)
            => _activeBoosts.TryGetValue(agent, out var boosts) && boosts.TryGetValue(boostType, out var b) ? b : null;

        public ActiveBoost? GetOwnActiveBoost(Agent leader)
        {
            if (!_activeBoosts.TryGetValue(leader, out var boosts)) return null;
            foreach (var kvp in boosts)
                if (kvp.Value.Leader == leader) return kvp.Value;
            return null;
        }
    }
}