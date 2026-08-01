using System.Collections.Generic;
using BattleBoosts.Boosts;
using BattleBoosts.Enums;
using BattleBoosts.Handlers;
using BattleBoosts.Models;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Encyclopedia
{
    internal static class HeroBoostStats
    {
        public static float LeadershipFactor(int skillValue, MCMSettings settings)
            => MathF.Min(skillValue / (float)MathF.Max(1, settings.SkillLevelForMaximumBoost), 1f);

        public static int StartingBoosts(Hero hero, TraitProfile traits, MCMSettings settings, int maxUses)
        {
            int ageBase = LeaderHandler.ResolveStartingBoostCount(hero.Age);
            int genBonus = TraitInfluence.BonusCount(traits.Generosity, settings.TraitInfluenceStrength);
            return MathF.Min(MathF.Max(1, ageBase + genBonus), BoostTypes.All.Count * maxUses);
        }

        public static int MaxUsesPerType(int leadership, TraitProfile traits, MCMSettings settings)
        {
            int genBonus = TraitInfluence.BonusCount(traits.Generosity, settings.TraitInfluenceStrength);
            return MathF.Max(1, MathF.Min(LeaderHandler.ResolveMaxUsesForSkill(leadership), settings.MaxUsesPerBoostType) + genBonus);
        }

        public static float Duration(TraitProfile traits, MCMSettings settings)
            => TraitInfluence.ScaleDirect(settings.BoostDuration, traits.Calculating, settings.TraitInfluenceStrength, 5f, 120f);

        public static float Cooldown(TraitProfile traits, MCMSettings settings)
            => TraitInfluence.ScaleInverse(settings.BoostCooldown, traits.Honor, settings.TraitInfluenceStrength, 10f, 300f);

        public static float EffectiveMaxBonus(BoostType boostType, TraitProfile traits, MCMSettings settings, List<TraitContribution>? breakdown = null)
        {
            float traitFraction = BoostHelper.GetPowerTraitFraction(boostType, traits, settings.TraitInfluenceStrength, false, breakdown);
            return MathF.Clamp(settings.MaxBoostBonusMultiplier * (1f + traitFraction), 0f, 3f);
        }

        // Bonus fraction for a given troop-skill factor (0 = untrained troop, 1 = troop at max boost skill).
        public static float BonusFraction(float effectiveMaxBonus, float leadershipFactor, float troopSkillFactor)
            => effectiveMaxBonus * (BoostHelper.LeadershipWeight * leadershipFactor + BoostHelper.TroopSkillWeight * troopSkillFactor);

        public static int MoraleGain(int leadership, int charm, TraitProfile traits, MCMSettings settings)
        {
            float effectiveMaxGain = TraitInfluence.ScaleDirect(settings.MaxMoraleGain, traits.Mercy, settings.TraitInfluenceStrength, 1f, 100f);
            float bonus = BonusFraction(EffectiveMaxBonus(BoostType.MoraleBoost, traits, settings),
                LeadershipFactor(leadership, settings), LeadershipFactor(charm, settings));
            return (int)MathF.Round(MathF.Min(effectiveMaxGain * bonus, effectiveMaxGain));
        }

        public static float HealPerTick(int leadership, int medicine, TraitProfile traits, MCMSettings settings, List<TraitContribution>? breakdown = null)
        {
            float multiplier = 1f + BonusFraction(EffectiveMaxBonus(BoostType.HealthRegenerationBoost, traits, settings),
                LeadershipFactor(leadership, settings), LeadershipFactor(medicine, settings));

            int strength = settings.TraitInfluenceStrength;
            float mercy = TraitInfluence.SignedFraction(traits.Mercy, strength);
            float valorRider = TraitInfluence.Rider(traits.Valor, strength);
            if (mercy != 0f) breakdown?.Add(new TraitContribution(TraitKind.Mercy, traits.Mercy, mercy));
            if (valorRider != 0f) breakdown?.Add(new TraitContribution(TraitKind.Valor, traits.Valor, valorRider));

            float normalCap = TraitInfluence.NormalCap(strength);
            float healFraction = MathF.Clamp(mercy + valorRider, -normalCap, normalCap);
            float effectiveHealAmount = MathF.Clamp(settings.HealthRegenerationAmount * (1f + healFraction), 1f, 20f);
            return effectiveHealAmount * multiplier;
        }

        public static float HealInterval(MCMSettings settings)
            => MathF.Min(settings.HealthRegenerationInterval, settings.BoostDuration);
    }
}