using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Extensions
{
    internal static class AgentExtensions
    {
        private const int MaxSubstituteTier = 6;
        private const int TierSkillCeiling = 200;
        
        // Non-hero captains have no leader skills (Leadership/Charm/Medicine = 0), so their
        // battle tier substitutes: T3 = 100, T6 = 200. Heroes always use their real skill.
        public static int GetEffectiveLeaderSkillValue(this Agent leader, SkillObject skill)
        {
            if (leader.Character == null) return 0;

            int real = leader.Character.GetSkillValue(skill);
            if (leader.IsHero) return real;

            int tier = MathF.Min(leader.Character.GetBattleTier(), MaxSubstituteTier);
            return MathF.Max(real, tier * TierSkillCeiling / MaxSubstituteTier);
        }
        
        public static bool IsEligibleToCheer(this Agent? agent)
            => agent != null && agent.IsActive() && agent.IsHuman;

        public static bool IsArmyGeneral(this Agent agent)
            => agent.Team != null && agent.Team.GeneralAgent == agent;

        public static bool IsFormationCaptain(this Agent agent)
            => agent.GetCaptainedFormation() != null;

        public static Formation? GetCaptainedFormation(this Agent agent)
        {
            Formation? own = agent.Formation;
            if (own != null && own.Captain == agent) return own;

            Team? team = agent.Team;
            if (team == null) return null;

            bool isPlayerNonGeneral = agent == Agent.Main && team.GeneralAgent != agent;
            MBList<Formation> formations = team.FormationsIncludingEmpty;
            for (int i = 0; i < formations.Count; i++)
            {
                Formation formation = formations[i];
                if (formation.Captain == agent) return formation;
                if (isPlayerNonGeneral && formation.PlayerOwner == agent && formation.CountOfUnits > 0) return formation;
            }
            return null;
        }
    }
}