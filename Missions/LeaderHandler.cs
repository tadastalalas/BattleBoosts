using System.Collections.Generic;
using BattleBoosts.Boosts;
using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Missions;

// Generals and captains: boost uses, cooldowns, AI decisions, player boosting and kill refills.
internal class LeaderHandler : ITickable
{
    private static readonly Color EnemyBoostColor = new(1f, 0.55f, 0f);

    private readonly BoostHandler _boostHandler;
    private readonly AnimationHandler _animationHandler;
    private readonly Dictionary<Agent, LeaderState> _leaderStates = new();
    private readonly List<BoostType> _scratchCooldownKeys = new();
    private readonly List<BoostType> _eligibleScratch = new();
    private readonly List<BoostType> _startingBoostScratch = new();
    private readonly List<Agent> _followerScratch = new();

    public LeaderHandler(BoostHandler boostHandler, AnimationHandler animationHandler)
    {
        _boostHandler = boostHandler;
        _animationHandler = animationHandler;
    }

    public void OnAgentRemoved(Agent agent) => _leaderStates.Remove(agent);

    public void Update(float dt)
    {
        MBReadOnlyList<Agent> agents = Mission.Current.Agents;
        for (int i = 0; i < agents.Count; i++)
        {
            Agent agent = agents[i];
            if (!agent.IsHuman || agent.Character == null || !agent.IsActive())
                continue;

            bool isLeader = agent.IsFormationCaptain() || agent.IsArmyGeneral();

            if (!isLeader)
            {
                if (_leaderStates.TryGetValue(agent, out LeaderState formerState))
                    TickCooldowns(formerState, dt);
                continue;
            }

            if (!_leaderStates.TryGetValue(agent, out LeaderState state))
            {
                TraitProfile traits = TraitProfile.Create(agent); // player now uses real traits too; Neutral outside Campaign
                int genBonus = TraitInfluence.BonusCount(traits.Generosity, ModSettings.TraitInfluenceStrength);
                int maxUses = MathF.Max(1, MathF.Min(ResolveMaxUses(agent), ModSettings.MaxUsesPerBoostType) + genBonus);
                state = new LeaderState(maxUses, traits)
                {
                    NextDecisionCheckIn = NextDecisionInterval(traits)
                };
                _leaderStates[agent] = state;

                if (agent.IsPlayerControlled || ModSettings.EnableAIBoosting)
                    GrantStartingBoosts(agent, state);

                if (BbLog.IsDebugEnabled)
                {
                    string role = agent.Team?.GeneralAgent == agent ? "General" : "Captain";
                    int leadership = agent.Character?.GetSkillValue(DefaultSkills.Leadership) ?? 0;
                    BbLog.Debug($"[LeaderTracked] {agent.Name} | Role: {role} | IsHero: {agent.IsHero} | Leadership: {leadership} | MaxUsesPerBoost: {maxUses}");
                }
            }

            TickCooldowns(state, dt);

            if (agent.IsPlayerControlled || !ModSettings.EnableAIBoosting) continue;

            state.NextDecisionCheckIn -= dt;
            if (state.NextDecisionCheckIn > 0) continue;

            state.NextDecisionCheckIn = NextDecisionInterval(state.Traits);
            TryActivateAIBoost(agent, state);
        }
    }

    public void OnPlayerCheer(Agent? player, BoostType selectedBoost)
    {
        if (player == null || !player.IsEligibleToCheer()) return;

        if (!_leaderStates.TryGetValue(player, out LeaderState state))
        {
            InformationManager.DisplayMessage(new InformationMessage(Texts.OnlyLeadersCanBoost.ToString(), Colors.Red));
            return;
        }

        ActiveBoost? active = _boostHandler.GetOwnActiveBoost(player);
        if (active != null)
        {
            InformationManager.DisplayMessage(new InformationMessage(Texts.BoostAlreadyActive(active.Type.GetDisplayName(), $"{active.Timer:0.0}").ToString(), Colors.Red));
            if (BbLog.IsDebugEnabled)
                BbLog.Debug($"[CheerBlocked] Player tried to boost. Active: {active.Type} | {active.Timer:0.0}s remaining.");
            return;
        }

        if (_boostHandler.HasActiveBoostOfType(player, selectedBoost))
        {
            InformationManager.DisplayMessage(new InformationMessage(Texts.TroopsAlreadyCarryBoost.ToString(), Colors.Red));
            return;
        }

        bool hasUses = ModSettings.InfiniteBoosts || (state.UsesRemaining.TryGetValue(selectedBoost, out int uses) && uses > 0);
        bool ready = state.IsBoostReady(selectedBoost);

        if (hasUses && ready)
            Activate(player, state, selectedBoost);
        else
            InformationManager.DisplayMessage(new InformationMessage(Texts.ConditionsNotMet.ToString(), Colors.Red));
    }

    public void OnAgentKilled(Agent? affectorAgent, Agent affectedAgent, AgentState agentState)
    {
        if (!ModSettings.EnableKillRewards || (agentState != AgentState.Killed && agentState != AgentState.Unconscious)) return;
        if (affectorAgent == null || affectorAgent == affectedAgent || !affectedAgent.IsHuman) return;
        if (!_leaderStates.TryGetValue(affectorAgent, out LeaderState state)) return;
        if (affectorAgent.Team == null || affectedAgent.Team == null || !affectorAgent.Team.IsEnemyOf(affectedAgent.Team)) return;

        if (affectedAgent.IsHero)
        {
            state.KillsSinceLastBonusBoost = 0; // bar wiped — hero bonus consumed the refill
            GrantHeroKillBonus(affectorAgent, state);
            return;
        }

        if (affectorAgent.IsPlayerControlled && agentState != AgentState.Killed) return; // player refills on true kills only

        state.KillsSinceLastBonusBoost++;
        int threshold = affectorAgent.IsPlayerControlled ? ModSettings.KillsRequiredForPlayerBoost : ModSettings.KillsRequiredForAIBoost;
        if (state.KillsSinceLastBonusBoost < threshold) return;

        state.KillsSinceLastBonusBoost -= threshold;
        BoostType bonus = BoostTypes.All[MBRandom.RandomInt(BoostTypes.All.Count)];
        GrantBoostUse(state, bonus);
        BoostReceiveSounds.Play(affectorAgent, bonus);

        if (BbLog.IsDebugEnabled)
            BbLog.Debug($"[KillReward] {affectorAgent.Name} earned a bonus {bonus} use (Uses left: {state.UsesRemaining[bonus]}).");
    }

    private void GrantHeroKillBonus(Agent leader, LeaderState state)
    {
        if (leader.IsPlayerControlled)
        {
            BoostType bonus = BoostTypes.All[MBRandom.RandomInt(BoostTypes.All.Count)];
            GrantBoostUse(state, bonus);
            BoostReceiveSounds.Play(leader, bonus);
            InformationManager.DisplayMessage(new InformationMessage(Texts.HeroKillReward(bonus.GetDisplayName()).ToString(), Colors.Green));
            return;
        }

        bool anyGranted = false;
        for (int i = 0; i < BoostTypes.All.Count; i++)
            anyGranted |= GrantBoostUse(state, BoostTypes.All[i]);

        if (anyGranted)
            BoostReceiveSounds.Play(leader, BoostTypes.All[MBRandom.RandomInt(BoostTypes.All.Count)]);

        if (!ModSettings.AnnounceAIHeroKillBonus) return;

        TextObject rallyMsg = Texts.HeroKillRally(leader.Name);

        if (IsEnemyOfPlayer(leader))
            MBInformationManager.AddQuickInformation(rallyMsg, Balance.HeroKillRallyExtraTimeMs, leader.Character, null, Balance.HeroKillRallySound);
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
        if (ModSettings.InfiniteBoosts) return Balance.InfiniteBoostsDisplayedUses;
        return _leaderStates.TryGetValue(player, out LeaderState state) && state.UsesRemaining.TryGetValue(boostType, out int uses) ? uses : 0;
    }

    public bool IsBoostReadyForPlayer(Agent player, BoostType boostType) =>
        _leaderStates.TryGetValue(player, out LeaderState state) && state.IsBoostReady(boostType);

    public bool TryGetTraits(Agent leader, out TraitProfile traits)
    {
        bool tracked = _leaderStates.TryGetValue(leader, out LeaderState state);
        traits = tracked ? state.Traits : TraitProfile.Neutral;
        return tracked;
    }

    public float GetCooldownRemaining(Agent leader, BoostType boostType) =>
        _leaderStates.TryGetValue(leader, out LeaderState state) && state.Cooldowns.TryGetValue(boostType, out float cooldown) ? MathF.Max(cooldown, 0f) : 0f;

    private void TryActivateAIBoost(Agent leader, LeaderState state)
    {
        if (_boostHandler.GetOwnActiveBoost(leader) != null)
        {
            if (BbLog.IsDebugEnabled)
                BbLog.Debug($"[AIDecision] {leader.Name} skipped — already has an active boost of their own.");
            return;
        }

        _eligibleScratch.Clear();
        for (int i = 0; i < BoostTypes.All.Count; i++)
        {
            BoostType boostType = BoostTypes.All[i];
            state.UsesRemaining.TryGetValue(boostType, out int uses);
            bool hasUses = ModSettings.InfiniteBoosts || uses > 0;
            bool ready = state.IsBoostReady(boostType);
            bool conditionsMet = _boostHandler.AreConditionsMetFor(leader, boostType);
            bool eligible = hasUses && ready && conditionsMet && !_boostHandler.HasActiveBoostOfType(leader, boostType);
            float effectiveChance = TraitInfluence.ScaleDirect(ModSettings.AIBoostDecisionChance, state.Traits.Calculating, ModSettings.TraitInfluenceStrength,
                ModConfiguration.AIBoostDecisionChanceMin, ModConfiguration.AIBoostDecisionChanceMax);
            bool rolledSuccess = eligible && MBRandom.RandomFloat <= effectiveChance;

            if (BbLog.IsDebugEnabled)
                BbLog.Debug($"[AIDecision] {leader.Name} | {boostType} | Uses:{uses} Ready:{ready} ConditionsMet:{conditionsMet} RolledSuccess:{rolledSuccess}");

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

        float cooldown = BoostHelper.GetCooldown(state.Traits);

        if (BbLog.IsDebugEnabled)
        {
            int leadershipValue = leader.Character?.GetSkillValue(DefaultSkills.Leadership) ?? 0;
            int usesLeftAfter = ModSettings.InfiniteBoosts ? state.UsesRemaining[boostType] : state.UsesRemaining[boostType] - 1;
            BbLog.Debug($"[Activate] {leader.Name} | Boost: {boostType} | Leadership: {leadershipValue} | Uses left after: {usesLeftAfter} | Cooldown: {cooldown:0.0}s");
        }

        if (!ModSettings.InfiniteBoosts)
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

        if (BbLog.IsDebugEnabledFor(leader))
            BbLog.Debug($"{leader.Name} boosted themselves with {boostType}.");

        if (!leader.IsPlayerControlled)
        {
            bool isEnemy = IsEnemyOfPlayer(leader);
            if (isEnemy ? ModSettings.AnnounceEnemyAIBoosts : ModSettings.AnnounceFriendlyAIBoosts)
                InformationManager.DisplayMessage(new InformationMessage(BuildBoostAnnouncement(leader, boostType), isEnemy ? EnemyBoostColor : Colors.Yellow));
        }

        int leadership = leader.GetEffectiveLeaderSkillValue(DefaultSkills.Leadership);
        float cheerPercentage = MathF.Min(leadership / (float)ModSettings.SkillLevelForMaximumBoost, 1f);

        BattleBoostsMissionBehavior.FillLeaderTroops(leader, _followerScratch);
        int toCheer = (int)(_followerScratch.Count * cheerPercentage);

        _animationHandler.DispatchFollowerCheers(_followerScratch, toCheer, leader, boostType, traits);
        _followerScratch.Clear();
        return true;
    }

    private void TickCooldowns(LeaderState state, float dt)
    {
        if (state.Cooldowns.Count == 0) return;
        _scratchCooldownKeys.Clear();
        foreach (KeyValuePair<BoostType, float> kvp in state.Cooldowns)
        {
            if (kvp.Value > 0) _scratchCooldownKeys.Add(kvp.Key);
        }

        for (int i = 0; i < _scratchCooldownKeys.Count; i++)
            state.Cooldowns[_scratchCooldownKeys[i]] -= dt;
    }

    private static int ResolveMaxUses(Agent leader) => ResolveMaxUsesForSkill(leader.GetEffectiveLeaderSkillValue(DefaultSkills.Leadership));

    internal static int ResolveMaxUsesForSkill(int leadership)
    {
        if (leadership >= Balance.HighLeadershipThreshold) return Balance.UsesAtHighLeadership;
        if (leadership >= Balance.MidLeadershipThreshold) return Balance.UsesAtMidLeadership;
        return Balance.UsesAtLowLeadership;
    }

    private static float NextDecisionInterval(TraitProfile traits)
    {
        float interval = MBRandom.RandomFloatRanged(Balance.AIDecisionIntervalMin, Balance.AIDecisionIntervalMax);
        float factor = 1f - TraitInfluence.Rider(traits.Calculating, ModSettings.TraitInfluenceStrength);
        return MathF.Max(Balance.MinAIDecisionInterval, interval * factor);
    }

    private void GrantStartingBoosts(Agent leader, LeaderState state)
    {
        int ageBase = ResolveStartingBoostCount(leader.Age);
        int genBonus = TraitInfluence.BonusCount(state.Traits.Generosity, ModSettings.TraitInfluenceStrength);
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

        if (BbLog.IsDebugEnabled)
            BbLog.Debug($"[StartingBoost] {leader.Name} | Age: {leader.Age:0.0} | AgeBase: {ageBase} | GenBonus: {genBonus} | Granted: {granted}/{count} (cap {state.MaxUses}/type).");
    }

    internal static int ResolveStartingBoostCount(float age)
    {
        int totalBoosts = BoostTypes.All.Count;
        if (age <= Balance.MinStartingBoostAge) return 1;
        if (age >= Balance.MaxStartingBoostAge) return totalBoosts;

        float t = (age - Balance.MinStartingBoostAge) / (Balance.MaxStartingBoostAge - Balance.MinStartingBoostAge);
        return MathF.Max(1, MathF.Min(totalBoosts, 1 + MathF.Round(t * (totalBoosts - 1))));
    }

    private static string BuildBoostAnnouncement(Agent leader, BoostType boostType) =>
        Texts.BoostAnnouncement(leader.Name, leader.IsFemale ? Texts.Her : Texts.His, leader.IsArmyGeneral() ? Texts.Army : Texts.Platoon, boostType.GetDisplayName()).ToString();

    private static bool IsEnemyOfPlayer(Agent leader)
    {
        Team? playerTeam = Mission.Current?.PlayerTeam;
        return playerTeam != null && leader.Team != null && leader.Team.IsEnemyOf(playerTeam);
    }

    public float GetKillRewardProgress(Agent player)
    {
        if (!ModSettings.EnableKillRewards || !_leaderStates.TryGetValue(player, out LeaderState state)) return 0f;

        int threshold = player.IsPlayerControlled ? ModSettings.KillsRequiredForPlayerBoost : ModSettings.KillsRequiredForAIBoost;
        return threshold > 0 ? MathF.Clamp(state.KillsSinceLastBonusBoost / (float)threshold, 0f, 1f) : 0f;
    }
}