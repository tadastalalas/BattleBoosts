using System.Collections.Generic;
using System.Linq;
using BattleBoosts.Audio;
using BattleBoosts.Interfaces;
using BattleBoosts.Enums;
using BattleBoosts.Logging;
using BattleBoosts.Models;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Handlers
{
    internal class AnimationHandler : ITickable
    {
        private const float CheerAnimationDuration = 1f;

        private static readonly ActionIndexCache[] _cheerActions =
        {
            ActionIndexCache.Create("act_cheer_1"), ActionIndexCache.Create("act_cheer_2"),
            ActionIndexCache.Create("act_cheer_3"), ActionIndexCache.Create("act_cheer_4")
        };

        private readonly BoostHandler _boostHandler;
        private readonly Dictionary<Agent, float> _cheeringAgents = new();
        private readonly List<(List<Agent> Agents, float Timer, Agent Leader, BoostType Boost, TraitProfile Traits)> _cheeringGroups = new();
        private readonly HashSet<(Agent Agent, BoostType Type)> _agentsThatStartedCheering = new();
        private readonly List<Agent> _scratchRemove = new();
        private readonly List<(Agent Agent, BoostType Type)> _cheerTrackingScratchRemove = new();

        public AnimationHandler(BoostHandler boostHandler) => _boostHandler = boostHandler;

        public void Update(float dt)
        {
            if (_cheeringAgents.Count > 0)
            {
                _scratchRemove.Clear();
                foreach (var kvp in _cheeringAgents)
                {
                    var agent = kvp.Key;
                    if (agent == null || !agent.IsActive()) { _scratchRemove.Add(agent!); continue; }
                    float t = kvp.Value - dt;
                    if (t <= 0) _scratchRemove.Add(agent);
                }
                foreach (var a in _scratchRemove)
                {
                    if (a != null && a.IsActive()) StopAgentCheer(a);
                    _cheeringAgents.Remove(a);
                }
                foreach (var key in new List<Agent>(_cheeringAgents.Keys))
                    _cheeringAgents[key] -= dt;
            }

            for (int i = _cheeringGroups.Count - 1; i >= 0; i--)
            {
                var group = _cheeringGroups[i];
                group.Timer -= dt;

                if (group.Timer <= 0)
                {
                    foreach (var agent in group.Agents)
                    {
                        if (!agent.IsActive()) continue;

                        if (_agentsThatStartedCheering.Contains((agent, group.Boost)))
                        {
                            if (MCMSettings.Instance?.LoggingEnabled ?? false)
                                ModLogger.Write($"[Cheer] SKIPPED — {agent.Name}(#{agent.Index}) still cheer-tracked for {group.Boost}; dispatch from {group.Leader.Name}(#{group.Leader.Index}) dropped.");
                            continue;
                        }

                        if (!IsEnemyTooClose(agent))
                        {
                            MakeAgentCheer(agent);
                            _cheeringAgents[agent] = CheerAnimationDuration;
                        }
                        else if (MCMSettings.Instance?.LoggingEnabled ?? false)
                            ModLogger.Write($"[Cheer] ANIM SUPPRESSED — enemy within {Globals.CheerEnemyProximityRadius}m of {agent.Name}(#{agent.Index}).");
                        _boostHandler.ApplyBoost(agent, group.Leader, group.Boost, group.Traits);
                        _agentsThatStartedCheering.Add((agent, group.Boost));
                    }
                    _cheeringGroups.RemoveAt(i);
                }
                else
                {
                    _cheeringGroups[i] = group;
                }
            }

            if (_agentsThatStartedCheering.Count > 0)
            {
                _cheerTrackingScratchRemove.Clear();
                foreach (var entry in _agentsThatStartedCheering)
                    if (entry.Agent == null || !entry.Agent.IsActive() || !_boostHandler.HasActiveBoostOfType(entry.Agent, entry.Type))
                        _cheerTrackingScratchRemove.Add(entry);
                foreach (var entry in _cheerTrackingScratchRemove) _agentsThatStartedCheering.Remove(entry);
            }
        }

        public void AddAgentToCheeringGroup(Agent agent, float delay, Agent leader, BoostType boostType, TraitProfile traits)
        {
            _cheeringGroups.Add((new List<Agent> { agent }, delay, leader, boostType, traits));
            if (MCMSettings.Instance?.LoggingEnabled ?? false)
                ModLogger.Write($"[Cheer] QUEUED — {agent.Name}(#{agent.Index}) to receive {boostType} from {leader.Name}(#{leader.Index}) in {delay:0.00}s.");
        }

        public void StartLeaderCheer(Agent leader, BoostType boostType)
        {
            if (leader == null || !leader.IsActive()) return;
            if (IsEnemyTooClose(leader))
            {
                BoostShoutSounds.Play(leader, boostType); // keep audio feedback, skip animation-lock
                if (MCMSettings.Instance?.LoggingEnabled ?? false)
                    ModLogger.Write($"[Cheer] ANIM SUPPRESSED — enemy within {Globals.CheerEnemyProximityRadius}m of leader {leader.Name}(#{leader.Index}).");
                return;
            }
            MakeLeaderCheer(leader, boostType);
            _cheeringAgents[leader] = CheerAnimationDuration;
        }

        private void MakeLeaderCheer(Agent leader, BoostType boostType)
        {
            leader.SetActionChannel(1, _cheerActions[MBRandom.RandomInt(_cheerActions.Length)], false, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
            BoostShoutSounds.Play(leader, boostType);
        }

        public void DispatchFollowerCheers(List<Agent> followers, int count, Agent leader, BoostType boostType, TraitProfile traits)
        {
            foreach (var follower in followers.OrderBy(_ => MBRandom.RandomFloat).Take(count))
            {
                float delay = 1f + MBRandom.RandomFloatRanged(0.1f, 1.0f);
                AddAgentToCheeringGroup(follower, delay, leader, boostType, traits);
            }
        }

        public void MakeAgentCheer(Agent agent)
        {
            agent.SetActionChannel(1, _cheerActions[MBRandom.RandomInt(_cheerActions.Length)], false, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
            agent.MakeVoice(SkinVoiceManager.VoiceType.Victory, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
        }

        public void StopAgentCheer(Agent agent)
        {
            if (agent != null && agent.IsActive())
                agent.SetActionChannel(1, ActionIndexCache.act_none, true, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
        }
        
        private static bool IsEnemyTooClose(Agent agent) =>
            agent.Team != null && Mission.Current != null &&
            Mission.Current.GetNearbyEnemyAgentCount(agent.Team, agent.Position.AsVec2, Globals.CheerEnemyProximityRadius) > 0;
    }
}