using System.Collections.Generic;
using BattleBoosts.Audio;
using BattleBoosts.Boosts;
using BattleBoosts.Enums;
using BattleBoosts.Extensions;
using BattleBoosts.Interfaces;
using BattleBoosts.Logging;
using BattleBoosts.Models;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Handlers
{
    internal class LeaderHandler : ITickable
    {
        private readonly MCMSettings _settings;
        private readonly BoostHandler _boostHandler;
        private readonly AnimationHandler _animationHandler;
        private readonly Dictionary<Agent, LeaderState> _leaderStates = new();
        private readonly List<BoostType> _scratchCooldownKeys = new();
        private readonly List<BoostType> _eligibleScratch = new();
        private readonly List<BoostType> _startingBoostScratch = new();

        private const int HighSkillThreshold = 200;
        private const int MidSkillThreshold = 100;
        private const int UsesAtHighSkill = 3;
        private const int UsesAtMidSkill = 2;
        private const int UsesAtLowSkill = 1;
        private const float MinStartingBoostAge = 18f;
        private const float MaxStartingBoostAge = 38f;
        private const float MinAIDecisionInterval = 10f;
        private static readonly Color EnemyBoostColor = new Color(1f, 0.55f, 0f);
        
        public void OnAgentRemoved(Agent agent) => _leaderStates.Remove(agent);

        public LeaderHandler(MCMSettings settings, BoostHandler boostHandler, AnimationHandler animationHandler)
        {
            _settings = settings;
            _boostHandler = boostHandler;
            _animationHandler = animationHandler;
        }

        public void Update(float dt)
        {
            foreach (var agent in Mission.Current.Agents)
            {
                if (!agent.IsHuman || agent.Character == null || !agent.IsActive())
                    continue;
                
                bool isLeader = agent.IsFormationCaptain() || agent.IsArmyGeneral();
                
                if (!isLeader)
                    continue;

                if (!_leaderStates.TryGetValue(agent, out var state))
                {
                    TraitProfile traits = TraitProfile.Create(agent); // player now uses real traits too; Neutral outside Campaign
                    int genBonus = TraitInfluence.BonusCount(traits.Generosity, _settings.TraitInfluenceStrength);
                    int maxUses = MathF.Max(1, MathF.Min(ResolveMaxUses(agent), _settings.MaxUsesPerBoostType) + genBonus);
                    state = new LeaderState(maxUses, traits)
                    {
                        NextDecisionCheckIn = NextDecisionInterval(traits)
                    };
                    _leaderStates[agent] = state;

                    if (agent.IsPlayerControlled || _settings.EnableAIBoosting)
                        GrantStartingBoosts(agent, state);

                    if (_settings.LoggingEnabled)
                    {
                        string role = agent.Team?.GeneralAgent == agent ? "General" : "Captain";
                        int leadership = agent.Character?.GetSkillValue(DefaultSkills.Leadership) ?? 0;
                        ModLogger.Write($"[LeaderTracked] {agent.Name} | Role: {role} | IsHero: {agent.IsHero} | Leadership: {leadership} | MaxUsesPerBoost: {maxUses}");
                    }
                }

                if (state.Cooldowns.Count > 0)
                {
                    _scratchCooldownKeys.Clear();
                    foreach (var kvp in state.Cooldowns)
                        if (kvp.Value > 0) _scratchCooldownKeys.Add(kvp.Key);
                    foreach (var key in _scratchCooldownKeys)
                        state.Cooldowns[key] -= dt;
                }

                if (agent.IsPlayerControlled || !_settings.EnableAIBoosting) continue;

                state.NextDecisionCheckIn -= dt;
                if (state.NextDecisionCheckIn > 0) continue;

                state.NextDecisionCheckIn = NextDecisionInterval(state.Traits);
                TryActivateAIBoost(agent, state);
            }
        }

        public void OnPlayerCheer(Agent? player, BoostType selectedBoost)
        {
            if (player == null || !player.IsEligibleToCheer()) return;

            if (!_leaderStates.TryGetValue(player, out var state))
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    new TextObject("{=BB_003}Only an Army General or Formation Captain can use boosts.").ToString(), Colors.Red));
                return;
            }
            
            var active = _boostHandler.GetOwnActiveBoost(player);
            if (active != null)
            {
                TextObject activeMsg = new("{=BB_004}A boost is already active — wait for it to expire. ({BOOST}, {SECONDS}s left)");
                activeMsg.SetTextVariable("BOOST", active.Type.GetDisplayName());
                activeMsg.SetTextVariable("SECONDS", $"{active.Timer:0.0}");
                InformationManager.DisplayMessage(new InformationMessage(activeMsg.ToString(), Colors.Red));
                if (_settings.LoggingEnabled)
                    ModLogger.Write($"[CheerBlocked] Player tried to boost. Active: {active.Type} | {active.Timer:0.0}s remaining.");
                return;
            }
            
            if (_boostHandler.HasActiveBoostOfType(player, selectedBoost))
            {
                InformationManager.DisplayMessage(new InformationMessage(
                    new TextObject("{=BB_013}Your troops already carry this boost from another leader.").ToString(), Colors.Red));
                return;
            }

            bool hasUses = _settings.InfiniteBoosts || (state.UsesRemaining.TryGetValue(selectedBoost, out var uses) && uses > 0);
            bool ready = state.IsBoostReady(selectedBoost);

            if (hasUses && ready)
                Activate(player, state, selectedBoost);
            else
                InformationManager.DisplayMessage(new InformationMessage(
                    new TextObject("{=BB_005}Conditions not met or no uses remaining for this boost.").ToString(), Colors.Red));
        }
        
        public void OnAgentKilled(Agent? affectorAgent, Agent affectedAgent, AgentState agentState)
        {
            if (!_settings.EnableKillRewards || (agentState != AgentState.Killed && agentState != AgentState.Unconscious)) return;
            if (affectorAgent == null || affectorAgent == affectedAgent) return;
            if (!_leaderStates.TryGetValue(affectorAgent, out var state)) return;
            if (affectorAgent.Team == null || affectedAgent.Team == null || !affectorAgent.Team.IsEnemyOf(affectedAgent.Team)) return;

            if (affectedAgent.IsHero)
            {
                state.KillsSinceLastBonusBoost = 0; // bar wiped — hero bonus consumed the refill
                GrantHeroKillBonus(affectorAgent, state);
                return;
            }

            if (affectorAgent.IsPlayerControlled && agentState != AgentState.Killed) return; // player refills on true kills only

            state.KillsSinceLastBonusBoost++;
            int threshold = affectorAgent.IsPlayerControlled ? _settings.KillsRequiredForPlayerBoost : _settings.KillsRequiredForAIBoost;
            if (state.KillsSinceLastBonusBoost < threshold) return;

            state.KillsSinceLastBonusBoost -= threshold;
            BoostType bonus = BoostTypes.All[MBRandom.RandomInt(BoostTypes.All.Count)];
            GrantBoostUse(state, bonus);
            BoostReceiveSounds.Play(affectorAgent, bonus);

            if (_settings.LoggingEnabled)
                ModLogger.Write($"[KillReward] {affectorAgent.Name} earned a bonus {bonus} use (Uses left: {state.UsesRemaining[bonus]}).");
        }

        private void GrantHeroKillBonus(Agent leader, LeaderState state)
        {
            if (leader.IsPlayerControlled)
            {
                BoostType bonus = BoostTypes.All[MBRandom.RandomInt(BoostTypes.All.Count)];
                GrantBoostUse(state, bonus);
                BoostReceiveSounds.Play(leader, bonus);
                TextObject rewardMsg = new("{=BB_006}You slew an enemy hero and gained a bonus {BOOST} boost!");
                rewardMsg.SetTextVariable("BOOST", bonus.GetDisplayName());
                InformationManager.DisplayMessage(new InformationMessage(rewardMsg.ToString(), Colors.Green));
                return;
            }

            bool anyGranted = false;
            foreach (var boostType in BoostTypes.All)
                anyGranted |= GrantBoostUse(state, boostType);
            
            if (anyGranted)
                BoostReceiveSounds.Play(leader, BoostTypes.All[MBRandom.RandomInt(BoostTypes.All.Count)]);

            if (!_settings.AnnounceAIHeroKillBonus) return;

            TextObject rallyMsg = new("{=BB_007}{LEADER} slew a hero and rallied every boost — trouble is coming!");
            rallyMsg.SetTextVariable("LEADER", leader.Name);

            if (IsEnemyOfPlayer(leader))
                MBInformationManager.AddQuickInformation(rallyMsg, 2000, leader.Character, null, "event:/ui/notification/levelup");
            else
                InformationManager.DisplayMessage(new InformationMessage(rallyMsg.ToString(), Colors.Red));
        }

        private static bool GrantBoostUse(LeaderState state, BoostType boostType)
        {
            if (state.UsesRemaining[boostType] >= state.MaxUses) return false;
            state.UsesRemaining[boostType]++;
            return true;
        }
        
        public int GetUsesRemaining(Agent player, BoostType boostType)
        {
            if (_settings.InfiniteBoosts) return 99;
            return _leaderStates.TryGetValue(player, out var state) && state.UsesRemaining.TryGetValue(boostType, out var uses) ? uses : 0;
        }

        public bool IsBoostReadyForPlayer(Agent player, BoostType boostType)
            => _leaderStates.TryGetValue(player, out var state) && state.IsBoostReady(boostType);

        private void TryActivateAIBoost(Agent leader, LeaderState state)
        {
            if (_boostHandler.GetOwnActiveBoost(leader) != null)
            {
                if (_settings.LoggingEnabled)
                    ModLogger.Write($"[AIDecision] {leader.Name} skipped — already has an active boost of their own.");
                return;
            }

            _eligibleScratch.Clear();
            foreach (var boostType in BoostTypes.All)
            {
                state.UsesRemaining.TryGetValue(boostType, out int uses);
                bool hasUses = _settings.InfiniteBoosts || uses > 0;
                bool ready = state.IsBoostReady(boostType);
                bool conditionsMet = _boostHandler.AreConditionsMetFor(leader, boostType);
                bool eligible = hasUses && ready && conditionsMet;
                float effectiveChance = TraitInfluence.ScaleDirect(_settings.AIBoostDecisionChance, state.Traits.Calculating, _settings.TraitInfluenceStrength, 0f, 1f);
                bool rolledSuccess = eligible && MBRandom.RandomFloat <= effectiveChance;

                if (_settings.LoggingEnabled)
                    ModLogger.Write($"[AIDecision] {leader.Name} | {boostType} | Uses:{uses} Ready:{ready} ConditionsMet:{conditionsMet} RolledSuccess:{rolledSuccess}");

                if (rolledSuccess)
                    _eligibleScratch.Add(boostType);
            }

            if (_eligibleScratch.Count == 0) return;

            BoostType chosen = _eligibleScratch[MBRandom.RandomInt(_eligibleScratch.Count)];
            Activate(leader, state, chosen);
        }

        private void Activate(Agent leader, LeaderState state, BoostType boostType)
        {
            if (!HandleAgentCheering(leader, boostType, state.Traits)) return;

            float cooldown = TraitInfluence.ScaleInverse(_settings.BoostCooldown, state.Traits.Honor, _settings.TraitInfluenceStrength, 10f, 300f);

            if (_settings.LoggingEnabled)
            {
                int leadershipValue = leader.Character?.GetSkillValue(DefaultSkills.Leadership) ?? 0;
                int usesLeftAfter = _settings.InfiniteBoosts ? state.UsesRemaining[boostType] : state.UsesRemaining[boostType] - 1;
                ModLogger.Write($"[Activate] {leader.Name} | Boost: {boostType} | Leadership: {leadershipValue} | Uses left after: {usesLeftAfter} | Cooldown: {cooldown:0.0}s");
            }

            if (!_settings.InfiniteBoosts)
            {
                state.UsesRemaining[boostType]--;
                state.Cooldowns[boostType] = cooldown;
            }
        }

        private bool HandleAgentCheering(Agent leader, BoostType boostType, TraitProfile traits)
        {
            if (!leader.IsEligibleToCheer() || leader.Character == null)
                return false;

            _animationHandler.StartLeaderCheer(leader, boostType);
            _boostHandler.ApplyBoost(leader, leader, boostType, traits);

            bool shouldLog = _settings.LoggingEnabled && (!_settings.LogForPlayerOnly || leader == Agent.Main);
            if (shouldLog)
                InformationManager.DisplayMessage(new InformationMessage($"{leader.Name} boosted themselves with {boostType}.", Colors.Green));
            
            if (!leader.IsPlayerControlled)
            {
                bool isEnemy = IsEnemyOfPlayer(leader);
                if (isEnemy ? _settings.AnnounceEnemyAIBoosts : _settings.AnnounceFriendlyAIBoosts)
                    InformationManager.DisplayMessage(new InformationMessage(BuildBoostAnnouncement(leader, boostType), isEnemy ? EnemyBoostColor : Colors.Yellow));
            }

            int leadership = leader.GetEffectiveLeaderSkillValue(DefaultSkills.Leadership);
            float cheerPercentage = MathF.Min(leadership / (float)_settings.SkillLevelForMaximumBoost, 1f);

            var followers = BattleBoostsMissionBehavior.GetLeaderTroops(leader);
            int toCheer = (int)(followers.Count * cheerPercentage);

            _animationHandler.DispatchFollowerCheers(followers, toCheer, leader, boostType, traits);
            return true;
        }

        private static int ResolveMaxUses(Agent leader) => ResolveMaxUsesForSkill(leader.GetEffectiveLeaderSkillValue(DefaultSkills.Leadership));

        internal static int ResolveMaxUsesForSkill(int leadership)
        {
            if (leadership >= HighSkillThreshold) return UsesAtHighSkill;
            if (leadership >= MidSkillThreshold) return UsesAtMidSkill;
            return UsesAtLowSkill;
        }
        
        private float NextDecisionInterval(TraitProfile traits)
        {
            float interval = MBRandom.RandomFloatRanged(Globals.AIDecisionIntervalMin, Globals.AIDecisionIntervalMax);
            float factor = 1f - TraitInfluence.Rider(traits.Calculating, _settings.TraitInfluenceStrength);
            return MathF.Max(MinAIDecisionInterval, interval * factor);
        }
        
        private void GrantStartingBoosts(Agent leader, LeaderState state)
        {
            int ageBase = ResolveStartingBoostCount(leader.Age);
            int genBonus = TraitInfluence.BonusCount(state.Traits.Generosity, _settings.TraitInfluenceStrength);
            int count = MathF.Max(1, ageBase + genBonus);

            _startingBoostScratch.Clear();
            _startingBoostScratch.AddRange(BoostTypes.All);

            int granted = 0;
            while (granted < count && _startingBoostScratch.Count > 0)
            {
                int index = MBRandom.RandomInt(_startingBoostScratch.Count);
                BoostType chosen = _startingBoostScratch[index];
                state.UsesRemaining[chosen]++;
                granted++;
                if (state.UsesRemaining[chosen] >= state.MaxUses)
                    _startingBoostScratch.RemoveAt(index); // type hit cap — shrink reroll pool
            }

            if (_settings.LoggingEnabled)
                ModLogger.Write($"[StartingBoost] {leader.Name} | Age: {leader.Age:0.0} | AgeBase: {ageBase} | GenBonus: {genBonus} | Granted: {granted}/{count} (cap {state.MaxUses}/type).");
        }

        internal static int ResolveStartingBoostCount(float age)
        {
            int totalBoosts = BoostTypes.All.Count;
            if (age <= MinStartingBoostAge) return 1;
            if (age >= MaxStartingBoostAge) return totalBoosts;

            float t = (age - MinStartingBoostAge) / (MaxStartingBoostAge - MinStartingBoostAge);
            return MathF.Max(1, MathF.Min(totalBoosts, 1 + MathF.Round(t * (totalBoosts - 1))));
        }
        
        private static string BuildBoostAnnouncement(Agent leader, BoostType boostType)
        {
            TextObject msg = new("{=BB_008}{LEADER} boosted {PRONOUN} {GROUP} with the {BOOST} boost.");
            msg.SetTextVariable("LEADER", leader.Name);
            msg.SetTextVariable("PRONOUN", new TextObject(leader.IsFemale ? "{=BB_010}her" : "{=BB_009}his"));
            msg.SetTextVariable("GROUP", new TextObject(leader.IsArmyGeneral() ? "{=BB_011}army" : "{=BB_012}platoon"));
            msg.SetTextVariable("BOOST", boostType.GetDisplayName());
            return msg.ToString();
        }
        
        private static bool IsEnemyOfPlayer(Agent leader)
        {
            Team? playerTeam = Agent.Main?.Team;
            return playerTeam != null && leader.Team != null && leader.Team.IsEnemyOf(playerTeam);
        }
        
        public float GetKillRewardProgress(Agent player)
        {
            if (!_settings.EnableKillRewards || !_leaderStates.TryGetValue(player, out var state)) return 0f;

            int threshold = player.IsPlayerControlled ? _settings.KillsRequiredForPlayerBoost : _settings.KillsRequiredForAIBoost;
            return threshold > 0 ? MathF.Clamp(state.KillsSinceLastBonusBoost / (float)threshold, 0f, 1f) : 0f;
        }
    }
}