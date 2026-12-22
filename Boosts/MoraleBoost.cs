using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Boosts;

internal sealed class MoraleBoost : IBoost
{
    public bool IsConditionMet(Agent leader)
    {
        if (BoostHelper.GetAverageMorale(leader) > ModSettings.MoraleBoostMoraleThreshold)
            return false;

        Team? team = leader.Team;
        if (team != null && team.GeneralAgent == leader)
            return team.AreAllFormationsSafeExcept(TroopCategory.MountedArchers, ModSettings.MoraleBoostGeneralSafeDistance);

        Formation? formation = leader.GetCaptainedFormation();
        if (formation == null)
            return false;

        CategoryDistances captainMinSafeDistances = new(
            ModSettings.MoraleBoostCaptainMinSafeDistance,
            ModSettings.MoraleBoostCaptainMinSafeDistanceCavalry,
            ModSettings.MoraleBoostCaptainMinSafeDistanceArchers,
            ModSettings.MoraleBoostCaptainMinSafeDistanceMountedArchers);
        return formation.IsSafeFromClosestEnemyFormation(captainMinSafeDistances.Get(formation.GetTroopCategory()));
    }

    public ActiveBoost? Init(Agent agent, Agent leader, TraitProfile traits)
    {
        if (agent.GetMorale() < 0)
            return null;

        float duration = BoostHelper.GetDuration(traits);
        float effectiveMaxGain = TraitInfluence.ScaleDirect(ModSettings.MaxMoraleGain, traits.Mercy, ModSettings.TraitInfluenceStrength, ModConfiguration.MaxMoraleGainMin, ModConfiguration.MaxMoraleGainMax);

        float multiplier = BoostHelper.CalculateBoostMultiplier(leader, agent, BoostType.MoraleBoost, traits);
        float gain = MathF.Min(effectiveMaxGain * (multiplier - 1f), effectiveMaxGain);
        float before = agent.GetMorale();
        agent.SetMorale(agent.GetMorale() + MathF.Round(gain));

        if (BbLog.IsDebugEnabledFor(agent))
            BbLog.DebugFor(agent, $"[MoraleBoost] Morale: {before:0} → {agent.GetMorale():0} (+{agent.GetMorale() - before:0})");

        return new ActiveBoost(leader, BoostType.MoraleBoost, duration) { Traits = traits };
    }

    public void Remove(Agent agent, ActiveBoost boost) { }
}