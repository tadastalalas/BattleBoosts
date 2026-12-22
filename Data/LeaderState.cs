using System.Collections.Generic;

namespace BattleBoosts.Data;

// Boost uses, cooldowns and kill progress of one general or captain for the current battle.
internal class LeaderState
{
    public Dictionary<BoostType, int> UsesRemaining { get; } = new();
    public Dictionary<BoostType, float> Cooldowns { get; } = new();
    public float NextDecisionCheckIn { get; set; }
    public int KillsSinceLastBonusBoost { get; set; }
    public TraitProfile Traits { get; }
    public int MaxUses { get; }

    public LeaderState(int maxUses, TraitProfile traits)
    {
        MaxUses = maxUses;
        Traits = traits;
        for (int i = 0; i < BoostTypes.All.Count; i++)
            UsesRemaining[BoostTypes.All[i]] = 0;
    }

    public bool IsBoostReady(BoostType boostType) => !Cooldowns.TryGetValue(boostType, out float cooldown) || cooldown <= 0;
}