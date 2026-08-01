using System.Collections.Generic;
using BattleBoosts.Enums;

namespace BattleBoosts.Models
{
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
            foreach (var boost in BoostTypes.All)
                UsesRemaining[boost] = 0;
        }

        public bool IsBoostReady(BoostType boostType) =>
            !Cooldowns.TryGetValue(boostType, out var cooldown) || cooldown <= 0;
    }
}