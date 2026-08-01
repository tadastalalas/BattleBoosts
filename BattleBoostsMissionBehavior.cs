using System.Collections.Generic;
using System.Linq;
using BattleBoosts.Boosts;
using BattleBoosts.Enums;
using BattleBoosts.Extensions;
using BattleBoosts.Handlers;
using BattleBoosts.Logging;
using MCM.Abstractions.Base.Global;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts
{
    internal class BattleBoostsMissionBehavior : MissionBehavior
    {
        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

        private readonly MCMSettings _settings = AttributeGlobalSettings<MCMSettings>.Instance ?? new MCMSettings();

        private LeaderHandler? _leaderHandler;
        private BoostHandler? _boostHandler;
        private AnimationHandler? _animationHandler;
        private FormationCaptainAssigner? _captainAssigner;
        private int _selectedBoostIndex;
        
        public BoostType SelectedBoost => BoostTypes.All[_selectedBoostIndex];
        
        public BoostHandler? BoostHandler => _boostHandler;
        public LeaderHandler? LeaderHandler => _leaderHandler;

        public override void AfterStart()
        {
            base.AfterStart();

            var boosts = new Dictionary<BoostType, IBoost>
            {
                { BoostType.AttackDamageBoost,       new AttackDamageBoost()       },
                { BoostType.AttackSpeedBoost,        new AttackSpeedBoost()        },
                { BoostType.DefenceBoost,            new DefenceBoost()            },
                { BoostType.MovementSpeedBoost,      new MovementSpeedBoost()      },
                { BoostType.MoraleBoost,             new MoraleBoost()             },
                { BoostType.HealthRegenerationBoost, new HealthRegenerationBoost() },
            };

            _boostHandler = new BoostHandler(_settings, boosts);
            Globals.ActiveBoostHandler = _boostHandler;
            _animationHandler = new AnimationHandler(_boostHandler);
            _leaderHandler = new LeaderHandler(_settings, _boostHandler, _animationHandler);
            _captainAssigner = new FormationCaptainAssigner(_settings);
        }

        public override void OnMissionTick(float dt)
        {
            if (!IsMissionEligibleForBoosting()) return;

            _captainAssigner!.Update(dt);
            _leaderHandler!.Update(dt);
            HandlePlayerInput();
            _animationHandler!.Update(dt);
            _boostHandler!.Update(dt);
        }

        private void HandlePlayerInput()
        {
            if (Input.IsKeyPressed(_settings.GetCycleBoostKey()))
            {
                _selectedBoostIndex = (_selectedBoostIndex + 1) % BoostTypes.All.Count;
                if (_settings.ShowSelectedBoostMessage)
                {
                    TextObject selectedMsg = new("{=BB_002}Selected Cheer Boost: {BOOST}");
                    selectedMsg.SetTextVariable("BOOST", SelectedBoost.GetDisplayName());
                    InformationManager.DisplayMessage(new InformationMessage(selectedMsg.ToString(), Colors.Green));
                }
                if (_settings.LoggingEnabled)
                    ModLogger.Write($"[BoostSelect] Player cycled to: {SelectedBoost} (index {_selectedBoostIndex})");
            }

            var player = GetControlledAgent();
            if (player == null) return;

            if (Input.IsKeyPressed(_settings.GetCheerKey()))
            {
                if (_settings.LoggingEnabled)
                    ModLogger.Write($"[CheerKey] Player pressed cheer key. Selected boost: {SelectedBoost}");
                _leaderHandler!.OnPlayerCheer(player, SelectedBoost);
            }

            if (!player.IsActive()) return;
            var current = player.GetCurrentAction(1);
            if (current != ActionIndexCache.act_none && current.ToString()!.Contains("cheer")
                && (Input.IsKeyDown(InputKey.W) || Input.IsKeyDown(InputKey.A) || Input.IsKeyDown(InputKey.S) || Input.IsKeyDown(InputKey.D)))
            {
                player.SetActionChannel(1, ActionIndexCache.act_none, true, 0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
            }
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
            return Mission.Current?.Agents.FirstOrDefault(a => a.IsPlayerControlled);
        }

        internal static List<Agent> GetLeaderTroops(Agent agent)
        {
            List<Agent> troops = new();
            if (agent.Team != null && agent.Team.GeneralAgent == agent)
            {
                MBReadOnlyList<Agent> teamAgents = agent.Team.ActiveAgents;
                for (int i = 0; i < teamAgents.Count; i++)
                {
                    Agent a = teamAgents[i];
                    if (a != agent && a.IsEligibleToCheer()) troops.Add(a);
                }
            }
            else if (agent.Formation != null && agent == agent.Formation.Captain)
            {
                MBReadOnlyList<Agent> teamAgents = agent.Formation.Team.ActiveAgents;
                for (int i = 0; i < teamAgents.Count; i++)
                {
                    Agent a = teamAgents[i];
                    if (a != agent && a.Formation?.Captain == agent.Formation.Captain && a.IsEligibleToCheer()) troops.Add(a);
                }
            }
            return troops;
        }
        
        public override void OnRemoveBehavior()
        {
            Globals.ActiveBoostHandler = null;
            base.OnRemoveBehavior();
        }

        internal bool IsMissionEligibleForBoosting() =>
            _settings.EnableThisModification && Mission.Current != null &&
            Mission.Current.Mode == MissionMode.Battle &&
            (Mission.Current.IsFieldBattle || Mission.Current.IsSallyOutBattle || Mission.Current.IsSiegeBattle);
    }
}