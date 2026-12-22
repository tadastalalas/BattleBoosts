using System.Collections.Generic;
using BattleBoosts.Boosts;
using BattleBoosts.Core;
using BattleBoosts.Data;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Missions;

// BB-FEATURE: Army generals and formation captains (player and AI) boost their troops in field, sally-out and siege battles | gate: setting:EnableThisModification
internal class BattleBoostsMissionBehavior : MissionBehavior
{
    public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

    private LeaderHandler? _leaderHandler;
    private BoostHandler? _boostHandler;
    private AnimationHandler? _animationHandler;
    private FormationCaptainAssigner? _captainAssigner;

    public BoostHandler? BoostHandler => _boostHandler;

    public LeaderHandler? LeaderHandler => _leaderHandler;

    public override void AfterStart()
    {
        base.AfterStart();

        Dictionary<BoostType, IBoost> boosts = new()
        {
            { BoostType.AttackDamageBoost,       new AttackDamageBoost()       },
            { BoostType.AttackSpeedBoost,        new AttackSpeedBoost()        },
            { BoostType.DefenceBoost,            new DefenceBoost()            },
            { BoostType.MovementSpeedBoost,      new MovementSpeedBoost()      },
            { BoostType.MoraleBoost,             new MoraleBoost()             },
            { BoostType.HealthRegenerationBoost, new HealthRegenerationBoost() },
        };

        _boostHandler = new BoostHandler(boosts);
        Globals.ActiveBoostHandler = _boostHandler;
        _animationHandler = new AnimationHandler(_boostHandler);
        _leaderHandler = new LeaderHandler(_boostHandler, _animationHandler);
        _captainAssigner = new FormationCaptainAssigner();
    }

    public override void OnMissionTick(float dt)
    {
        if (!IsMissionEligibleForBoosting())
        {
            _boostHandler?.Update(dt); // let already-applied boosts expire and restore stats
            return;
        }

        _captainAssigner!.Update(dt);
        _leaderHandler!.Update(dt);
        HandlePlayerInput();
        _animationHandler!.Update(dt);
        _boostHandler!.Update(dt);
    }

    private void HandlePlayerInput()
    {
        Agent? player = GetControlledAgent();
        if (player == null || !player.IsActive()) return;

        ActionIndexCache current = player.GetCurrentAction(Balance.CheerActionChannel);
        if (AnimationHandler.IsCheerAction(current)
            && (Input.IsKeyDown(InputKey.W) || Input.IsKeyDown(InputKey.A) || Input.IsKeyDown(InputKey.S) || Input.IsKeyDown(InputKey.D)))
            AnimationHandler.StopAgentCheer(player);
    }

    public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
    {
        base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
        _boostHandler?.OnAgentRemoved(affectedAgent);
        _leaderHandler?.OnAgentRemoved(affectedAgent);

        if (IsMissionEligibleForBoosting())
            _leaderHandler?.OnAgentKilled(affectorAgent, affectedAgent, agentState);
    }

    internal static Agent? GetControlledAgent()
    {
        if (Agent.Main != null && Agent.Main.IsPlayerControlled)
            return Agent.Main;

        Mission? mission = Mission.Current;
        if (mission == null) return null;

        MBReadOnlyList<Agent> agents = mission.Agents;
        for (int i = 0; i < agents.Count; i++)
        {
            if (agents[i].IsPlayerControlled) return agents[i];
        }

        return null;
    }

    // Clears troops, then adds the agents that follow this general (whole team) or captain (own formation).
    internal static void FillLeaderTroops(Agent agent, List<Agent> troops)
    {
        troops.Clear();
        if (agent.Team != null && agent.Team.GeneralAgent == agent)
        {
            MBReadOnlyList<Agent> teamAgents = agent.Team.ActiveAgents;
            for (int i = 0; i < teamAgents.Count; i++)
            {
                Agent troop = teamAgents[i];
                if (troop != agent && troop.IsEligibleToCheer()) troops.Add(troop);
            }

            return;
        }

        Formation? captained = agent.GetCaptainedFormation();
        if (captained == null) return;

        MBReadOnlyList<Agent> captainTeamAgents = captained.Team.ActiveAgents;
        for (int i = 0; i < captainTeamAgents.Count; i++)
        {
            Agent troop = captainTeamAgents[i];
            if (troop != agent && troop.Formation == captained && troop.IsEligibleToCheer()) troops.Add(troop);
        }
    }

    public override void OnRemoveBehavior()
    {
        Globals.ActiveBoostHandler = null;
        base.OnRemoveBehavior();
    }

    internal bool IsMissionEligibleForBoosting() =>
        ModSettings.EnableThisModification && Mission.Current != null &&
        Mission.Current.Mode == MissionMode.Battle &&
        (Mission.Current.IsFieldBattle || Mission.Current.IsSallyOutBattle || Mission.Current.IsSiegeBattle);
}