using System.Collections.Generic;
using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Missions;

// Cheer animations and voices; followers receive the boost after a short random delay.
internal class AnimationHandler : ITickable
{
    private static readonly ActionIndexCache[] CheerActions =
    [
        ActionIndexCache.Create("act_cheer_1"), ActionIndexCache.Create("act_cheer_2"),
        ActionIndexCache.Create("act_cheer_3"), ActionIndexCache.Create("act_cheer_4")
    ];

    private readonly BoostHandler _boostHandler;
    private readonly Dictionary<Agent, float> _cheeringAgents = new();
    private readonly List<(Agent Agent, float Timer, Agent Leader, BoostType Boost, TraitProfile Traits)> _cheeringGroups = new();
    private readonly HashSet<(Agent Agent, BoostType Type)> _agentsThatStartedCheering = new();
    private readonly List<Agent> _scratchRemove = new();
    private readonly List<Agent> _scratchCheeringKeys = new();
    private readonly List<(Agent Agent, BoostType Type)> _cheerTrackingScratchRemove = new();

    public AnimationHandler(BoostHandler boostHandler) => _boostHandler = boostHandler;

    internal static bool IsCheerAction(ActionIndexCache action)
    {
        for (int i = 0; i < CheerActions.Length; i++)
        {
            if (CheerActions[i] == action) return true;
        }

        return false;
    }

    public void Update(float dt)
    {
        if (_cheeringAgents.Count > 0)
        {
            _scratchRemove.Clear();
            foreach (KeyValuePair<Agent, float> kvp in _cheeringAgents)
            {
                Agent agent = kvp.Key;
                if (agent == null || !agent.IsActive()) { _scratchRemove.Add(agent!); continue; }
                float t = kvp.Value - dt;
                if (t <= 0) _scratchRemove.Add(agent);
            }

            for (int i = 0; i < _scratchRemove.Count; i++)
            {
                Agent agent = _scratchRemove[i];
                if (agent != null && agent.IsActive()) StopAgentCheer(agent);
                _cheeringAgents.Remove(agent!);
            }

            _scratchCheeringKeys.Clear();
            _scratchCheeringKeys.AddRange(_cheeringAgents.Keys);
            for (int i = 0; i < _scratchCheeringKeys.Count; i++)
                _cheeringAgents[_scratchCheeringKeys[i]] -= dt;
        }

        for (int i = _cheeringGroups.Count - 1; i >= 0; i--)
        {
            (Agent Agent, float Timer, Agent Leader, BoostType Boost, TraitProfile Traits) group = _cheeringGroups[i];
            group.Timer -= dt;

            if (group.Timer <= 0)
            {
                ReleaseQueuedCheer(group.Agent, group.Leader, group.Boost, group.Traits);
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
            foreach ((Agent Agent, BoostType Type) entry in _agentsThatStartedCheering)
            {
                if (entry.Agent == null || !entry.Agent.IsActive() || !_boostHandler.HasActiveBoostOfType(entry.Agent, entry.Type))
                    _cheerTrackingScratchRemove.Add(entry);
            }

            for (int i = 0; i < _cheerTrackingScratchRemove.Count; i++)
                _agentsThatStartedCheering.Remove(_cheerTrackingScratchRemove[i]);
        }
    }

    private void ReleaseQueuedCheer(Agent agent, Agent leader, BoostType boost, TraitProfile traits)
    {
        if (!agent.IsActive()) return;

        if (_agentsThatStartedCheering.Contains((agent, boost)))
        {
            if (BbLog.IsDebugEnabled)
                BbLog.Debug($"[Cheer] SKIPPED — {agent.Name}(#{agent.Index}) still cheer-tracked for {boost}; dispatch from {leader.Name}(#{leader.Index}) dropped.");
            return;
        }

        if (!IsEnemyTooClose(agent))
        {
            MakeAgentCheer(agent);
            _cheeringAgents[agent] = Balance.CheerAnimationDuration;
        }
        else if (BbLog.IsDebugEnabled)
        {
            BbLog.Debug($"[Cheer] ANIM SUPPRESSED — enemy within {Balance.CheerEnemyProximityRadius}m of {agent.Name}(#{agent.Index}).");
        }

        _boostHandler.ApplyBoost(agent, leader, boost, traits);
        _agentsThatStartedCheering.Add((agent, boost));
    }

    public void AddAgentToCheeringGroup(Agent agent, float delay, Agent leader, BoostType boostType, TraitProfile traits)
    {
        _cheeringGroups.Add((agent, delay, leader, boostType, traits));
        if (BbLog.IsDebugEnabled)
            BbLog.Debug($"[Cheer] QUEUED — {agent.Name}(#{agent.Index}) to receive {boostType} from {leader.Name}(#{leader.Index}) in {delay:0.00}s.");
    }

    public void StartLeaderCheer(Agent leader, BoostType boostType)
    {
        if (leader == null || !leader.IsActive()) return;
        if (IsEnemyTooClose(leader))
        {
            BoostShoutSounds.Play(leader, boostType); // keep audio feedback, skip animation-lock
            if (BbLog.IsDebugEnabled)
                BbLog.Debug($"[Cheer] ANIM SUPPRESSED — enemy within {Balance.CheerEnemyProximityRadius}m of leader {leader.Name}(#{leader.Index}).");
            return;
        }

        MakeLeaderCheer(leader, boostType);
        _cheeringAgents[leader] = Balance.CheerAnimationDuration;
    }

    private static void MakeLeaderCheer(Agent leader, BoostType boostType)
    {
        PlayCheerAction(leader);
        BoostShoutSounds.Play(leader, boostType);
    }

    // Queues a random pick of count followers (partial Fisher-Yates shuffle of the given list).
    public void DispatchFollowerCheers(List<Agent> followers, int count, Agent leader, BoostType boostType, TraitProfile traits)
    {
        int picks = MathF.Min(count, followers.Count);
        for (int i = 0; i < picks; i++)
        {
            int swap = i + MBRandom.RandomInt(followers.Count - i);
            (followers[i], followers[swap]) = (followers[swap], followers[i]);

            float delay = Balance.FollowerCheerBaseDelay + MBRandom.RandomFloatRanged(Balance.FollowerCheerExtraDelayMin, Balance.FollowerCheerExtraDelayMax);
            AddAgentToCheeringGroup(followers[i], delay, leader, boostType, traits);
        }
    }

    public static void MakeAgentCheer(Agent agent)
    {
        PlayCheerAction(agent);
        agent.MakeVoice(SkinVoiceManager.VoiceType.Victory, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
    }

    private static void PlayCheerAction(Agent agent) =>
        agent.SetActionChannel(Balance.CheerActionChannel, CheerActions[MBRandom.RandomInt(CheerActions.Length)], false, 0UL,
            Balance.CheerBlendWithNextActionFactor, Balance.CheerActionSpeed, Balance.CheerBlendInPeriod, Balance.CheerBlendOutPeriodToNoAnim,
            Balance.CheerStartProgress, false, Balance.CheerBlendOutPeriod, Balance.CheerActionShift, true);

    internal static void StopAgentCheer(Agent agent)
    {
        if (agent != null && agent.IsActive())
            agent.SetActionChannel(Balance.CheerActionChannel, ActionIndexCache.act_none, true, 0UL,
                Balance.CheerBlendWithNextActionFactor, Balance.CheerActionSpeed, Balance.CheerBlendInPeriod, Balance.CheerBlendOutPeriodToNoAnim,
                Balance.CheerStartProgress, false, Balance.CheerBlendOutPeriod, Balance.CheerActionShift, true);
    }

    private static bool IsEnemyTooClose(Agent agent) =>
        agent.Team != null && Mission.Current != null &&
        Mission.Current.GetNearbyEnemyAgentCount(agent.Team, agent.Position.AsVec2, Balance.CheerEnemyProximityRadius) > 0;
}