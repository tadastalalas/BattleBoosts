using System.Collections.Generic;
using BattleBoosts.Interfaces;
using BattleBoosts.Logging;
using BattleBoosts.Patches;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Handlers
{
    internal class FormationCaptainAssigner : ITickable
    {
        private const float CheckInterval = 5f;
        private const int MinimumFormationSize = 10;

        private readonly MCMSettings _settings;
        private readonly List<Agent> _candidateScratch = new();
        private float _checkTimer = CheckInterval;

        public FormationCaptainAssigner(MCMSettings settings) => _settings = settings;

        public void Update(float dt)
        {
            _checkTimer -= dt;
            if (_checkTimer > 0) return;
            _checkTimer = CheckInterval;

            if (!_settings.AdoptIBFormationCaptains && !_settings.AssignFallbackFormationCaptains) return;
            if (Mission.Current == null) return;

            foreach (var team in Mission.Current.Teams)
            {
                if (team == null) continue;
                foreach (var formation in team.FormationsIncludingEmpty)
                {
                    if (formation != null)
                        EnsureCaptain(formation);
                }
            }
        }

                private void EnsureCaptain(Formation formation)
        {
            if (formation.CountOfUnits < MinimumFormationSize) return;
            if (formation.Captain != null && formation.Captain.IsActive() && !formation.Captain.IsRetreating()) return;

            bool ibActive = ImmersiveBattlefieldsCompatibility.IsIBActive;

            if (_settings.AdoptIBFormationCaptains && ibActive)
            {
                Agent? ibCandidate = ImmersiveBattlefieldsCompatibility.TryGetIBCaptainCandidate(formation);
                if (ibCandidate != null && !ibCandidate.IsPlayerControlled)
                {
                    formation.Captain = ibCandidate;
                    if (_settings.LoggingEnabled)
                        ModLogger.Write($"[CaptainAssign] Adopted {ibCandidate.Name} as captain of formation {formation.Index} (source: Immersive Battlefields).");
                    return;
                }
            }

            if (_settings.AssignFallbackFormationCaptains && !ibActive)
            {
                Agent? fallback = SelectFallbackCaptain(formation);
                if (fallback != null)
                {
                    formation.Captain = fallback;
                    if (_settings.LoggingEnabled)
                        ModLogger.Write($"[CaptainAssign] Assigned {fallback.Name} as captain of formation {formation.Index} (fallback).");
                }
            }
        }

        private Agent? SelectFallbackCaptain(Formation formation)
        {
            _candidateScratch.Clear();
            foreach (var agent in formation.GetUnitsWithoutDetachedOnes())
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
}