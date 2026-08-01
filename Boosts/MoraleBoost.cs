using BattleBoosts.Enums;
using BattleBoosts.Extensions;
using BattleBoosts.Logging;
using BattleBoosts.Models;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Boosts
{
    internal sealed class MoraleBoost : IBoost
    {
        public bool IsConditionMet(Agent leader, MCMSettings settings)
        {
            if (BoostHelper.GetAverageMorale(leader) > settings.MoraleBoostMoraleThreshold) return false;

            Team? team = leader.Team;
            if (team != null && team.GeneralAgent == leader)
                return team.AreAllFormationsSafeExcept(TroopCategory.MountedArchers, settings.MoraleBoostGeneralSafeDistance);

            Formation? formation = leader.Formation;
            if (formation != null && formation.Captain == leader)
            {
                CategoryDistances captainMinSafeDistances = new(
                    settings.MoraleBoostCaptainMinSafeDistance,
                    settings.MoraleBoostCaptainMinSafeDistanceCavalry,
                    settings.MoraleBoostCaptainMinSafeDistanceArchers,
                    settings.MoraleBoostCaptainMinSafeDistanceMountedArchers);
                return formation.IsSafeFromClosestEnemyFormation(captainMinSafeDistances.Get(formation.GetTroopCategory()));
            }
            return false;
        }

        public ActiveBoost? Init(Agent agent, Agent leader, MCMSettings settings, TraitProfile traits)
        {
            if (agent.GetMorale() < 0) return null;

            float duration = TraitInfluence.ScaleDirect(settings.BoostDuration, traits.Calculating, settings.TraitInfluenceStrength, 5f, 120f);
            float effectiveMaxGain = TraitInfluence.ScaleDirect(settings.MaxMoraleGain, traits.Mercy, settings.TraitInfluenceStrength, 1f, 100f);

            float multiplier = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.MoraleBoost, settings, traits);
            float gain = MathF.Min(effectiveMaxGain * (multiplier - 1f), effectiveMaxGain);
            float before = agent.GetMorale();
            agent.SetMorale(agent.GetMorale() + MathF.Round(gain));

            BoostLog.Write(agent, $"[MoraleBoost] Morale: {before:0} → {agent.GetMorale():0} (+{agent.GetMorale() - before:0})");

            return new ActiveBoost(leader, BoostType.MoraleBoost, duration) { Traits = traits };
        }

        public void Remove(Agent agent, ActiveBoost boost, MCMSettings settings) { }
    }
}