using System.Collections.Generic;
using BattleBoosts.Core;
using BattleBoosts.Diagnostics;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Patches;

// BB-FEATURE: In campaign battles the general of every team the AI leads is that team's leading hero by the game's own leader rule (kingdom leader, then army leader, then clan rank and troops), not the lord whose party started the battle or, on an allied team, the strongest hero | gate: setting:EnableThisModification | Postfix: vanilla names the side's initiating party leader (allied teams get no name, so the strongest hero); runs right after that pick and before the general's formation, bodyguard and captains are built from it
// Private, named by string: same SetGeneralAgentOfTeam(Team team) in 1.4.8 (called from OnTeamDeployed) and 1.5.7 (from OnBattleSideSpawned).
// Not used in naval battles (War Sails has its own logic). Custom battles: no campaign, nothing changes.
[HarmonyPatch(typeof(GeneralsAndCaptainsAssignmentLogic), "SetGeneralAgentOfTeam")]
internal class GeneralsAndCaptainsAssignmentLogicPatch
{
    private static readonly List<PartyBase> PartyScratch = new();
    private static readonly List<Agent> HeroAgentScratch = new();

    private static void Postfix(Team team)
    {
        if (team == null || (team.IsPlayerTeam && team.IsPlayerGeneral) || !ModSettings.EnableThisModification)
            return;

        Mission? mission = Mission.Current;
        MapEvent? mapEvent = Campaign.Current != null ? MapEvent.PlayerMapEvent : null;
        if (mission == null || mapEvent == null)
            return;

        Agent? general = FindLeadingHeroAgent(team, mapEvent);
        Agent? previous = team.GeneralAgent;
        if (general == null || general == previous)
            return;

        // The flags vanilla gives its own pick (none in naval battles).
        if (!mission.IsNavalBattle)
        {
            previous?.SetCanLeadFormationsRemotely(false);
            general.SetCanLeadFormationsRemotely(true);
        }
        team.GeneralAgent = general;

        if (BbLog.IsDebugEnabled)
            BbLog.Debug($"[General] {team.Side} team{(team.IsPlayerTeam ? " (player's)" : "")}: {general.Name} is the general instead of {previous?.Name ?? "nobody"}.");
    }

    // Leaders of this team's parties who fight in it, ranked as DefaultEncounterModel.GetLeaderOfEventInternal ranks a battle side
    // (private there, same in 1.4.8 and 1.5.7). Never the player. None: null, vanilla's pick stays.
    private static Agent? FindLeadingHeroAgent(Team team, MapEvent mapEvent)
    {
        PartyScratch.Clear();
        HeroAgentScratch.Clear();
        MBReadOnlyList<Agent> agents = team.ActiveAgents;
        for (int i = 0; i < agents.Count; i++)
        {
            Agent agent = agents[i];
            if (agent.Origin?.BattleCombatant is PartyBase party && !PartyScratch.Contains(party))
                PartyScratch.Add(party);
            if (agent.IsHero && !agent.IsMainAgent)
                HeroAgentScratch.Add(agent);
        }

        IFaction? eventFaction = mapEvent.GetMapEventSide(team.Side)?.LeaderParty?.MapFaction;
        Hero? leader = null;
        Agent? leaderAgent = null;
        int leaderScore = 0;
        for (int i = 0; i < PartyScratch.Count; i++)
        {
            Hero? hero = PartyScratch[i].LeaderHero;
            if (hero == null || hero == Hero.MainHero)
                continue;
            Agent? heroAgent = FindHeroAgent(hero);
            if (heroAgent == null)
                continue;

            int score = LeadingScore(hero);
            if (leader == null || IsBetterLeader(hero, score, leader, leaderScore, eventFaction))
            {
                leader = hero;
                leaderAgent = heroAgent;
                leaderScore = score;
            }
        }

        PartyScratch.Clear();
        HeroAgentScratch.Clear();
        return leaderAgent;
    }

    // Vanilla's comparison: the event faction first, then kingdom leader, then army leader, then the score.
    private static bool IsBetterLeader(Hero hero, int score, Hero leader, int leaderScore, IFaction? eventFaction)
    {
        bool inFaction = hero.MapFaction == eventFaction;
        bool leaderInFaction = leader.MapFaction == eventFaction;
        if (!leaderInFaction && inFaction)
            return true;
        if (inFaction != leaderInFaction)
            return false;

        bool leaderIsKingdomLeader = leader.IsKingdomLeader;
        bool leaderIsArmyLeader = IsArmyLeader(leader);
        if (hero.IsKingdomLeader)
            return !leaderIsKingdomLeader || score > leaderScore;
        if (IsArmyLeader(hero))
            return (!leaderIsKingdomLeader && !leaderIsArmyLeader) || (leaderIsArmyLeader && !leaderIsKingdomLeader && score > leaderScore);
        return !leaderIsKingdomLeader && !leaderIsArmyLeader && score > leaderScore;
    }

    // DefaultEncounterModel.GetLeadingScore: army strength for kingdom and army leaders, else the (possibly modded) sergeant score.
    private static int LeadingScore(Hero hero)
    {
        MobileParty? party = hero.PartyBelongedTo;
        if (party != null && (hero.IsKingdomLeader || IsArmyLeader(hero)))
            return (int)party.GetTotalLandStrengthWithFollowers();
        return Campaign.Current.Models.EncounterModel.GetCharacterSergeantScore(hero);
    }

    private static bool IsArmyLeader(Hero hero)
    {
        MobileParty? party = hero.PartyBelongedTo;
        return party?.Army != null && party.Army.LeaderParty == party;
    }

    private static Agent? FindHeroAgent(Hero hero)
    {
        for (int i = 0; i < HeroAgentScratch.Count; i++)
        {
            if (ReferenceEquals(HeroAgentScratch[i].Character, hero.CharacterObject))
                return HeroAgentScratch[i];
        }
        return null;
    }
}
