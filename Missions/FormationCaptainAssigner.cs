using System.Collections.Generic;
using BattleBoosts.Compat;
using BattleBoosts.Core;
using BattleBoosts.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Missions;

// BB-FEATURE: Formations without a captain get one (Immersive Battlefields' captain, else a hero or the highest-level troop; also wherever Immersive Battlefields gives none) | gate: setting:AdoptIBFormationCaptains / setting:AssignFallbackFormationCaptains
internal class FormationCaptainAssigner : ITickable
{
    private readonly List<Agent> _candidateScratch = new();
    private float _checkTimer = Balance.CaptainCheckInterval;

    public void Update(float dt)
    {
        _checkTimer -= dt;
        if (_checkTimer > 0) return;
        _checkTimer = Balance.CaptainCheckInterval;

        if (!ModSettings.AdoptIBFormationCaptains && !ModSettings.AssignFallbackFormationCaptains) return;
        if (Mission.Current == null) return;

        Mission.TeamCollection teams = Mission.Current.Teams;
        for (int t = 0; t < teams.Count; t++)
        {
            Team team = teams[t];
            if (team == null) continue;

            MBList<Formation> formations = team.FormationsIncludingEmpty;
            for (int i = 0; i < formations.Count; i++)
            {
                Formation formation = formations[i];
                if (formation != null)
                    EnsureCaptain(formation);
            }
        }
    }

    private void EnsureCaptain(Formation formation)
    {
        if (formation.CountOfUnits < Balance.MinimumCaptainFormationSize)
            return;

        if (BbLog.IsDebugEnabled && formation.Team == Agent.Main?.Team)
            BbLog.Debug($"[CaptainState] F{formation.Index} units:{formation.CountOfUnits} captain:{formation.Captain?.Name ?? "none"} playerOwner:{formation.PlayerOwner?.Name ?? "none"} playerFormation:{Agent.Main?.Formation?.Index} remote:{Agent.Main?.CanLeadFormationsRemotely}");

        if (formation.Captain != null && formation.Captain.IsActive() && !formation.Captain.IsRetreating())
            return;

        if (ModSettings.AdoptIBFormationCaptains)
        {
            Agent? ibCandidate = ImmersiveBattlefieldsCompat.TryGetIBCaptainCandidate(formation);
            if (ibCandidate != null)
            {
                formation.Captain = ibCandidate;
                if (BbLog.IsDebugEnabled)
                    BbLog.Debug($"[CaptainAssign] Adopted {ibCandidate.Name} as captain of formation {formation.Index} (source: Immersive Battlefields).");
                return;
            }
        }

        // Immersive Battlefields gave none: not installed, not running in this battle (it joins only land field battles),
        // it skips this team (enemies in bandit battles), its pick was the player, or it has not replaced a fallen captain
        // (on the player's team it picks again only while the player commands).
        if (ModSettings.AssignFallbackFormationCaptains)
        {
            Agent? fallback = SelectFallbackCaptain(formation);
            if (fallback != null)
            {
                formation.Captain = fallback;
                if (BbLog.IsDebugEnabled)
                    BbLog.Debug($"[CaptainAssign] Assigned {fallback.Name} as captain of formation {formation.Index} (fallback).");
            }
        }
    }

    private Agent? SelectFallbackCaptain(Formation formation)
    {
        _candidateScratch.Clear();
        foreach (Agent agent in formation.GetUnitsWithoutDetachedOnes())
        {
            if (agent != null && !agent.IsPlayerControlled && agent.Equipment[EquipmentIndex.ExtraWeaponSlot].IsEmpty)
                _candidateScratch.Add(agent);
        }

        for (int i = 0; i < _candidateScratch.Count; i++)
        {
            Agent agent = _candidateScratch[i];
            if (agent.IsHero && agent.IsActive() && !agent.IsRetreating())
                return agent;
        }

        Agent? best = null;
        int bestLevel = -1;
        for (int i = 0; i < _candidateScratch.Count; i++)
        {
            Agent agent = _candidateScratch[i];
            if (!agent.IsActive() || agent.IsRetreating()) continue;
            int level = agent.Character?.Level ?? 0;
            if (level > bestLevel)
            {
                bestLevel = level;
                best = agent;
            }
        }

        return best;
    }
}