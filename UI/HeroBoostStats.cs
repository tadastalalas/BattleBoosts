using System.Collections.Generic;
using BattleBoosts.Boosts;
using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Missions;
using TaleWorlds.CampaignSystem;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.UI;

// The same numbers the battle uses, computed for a hero outside battle (encyclopedia page).
internal static class HeroBoostStats
{
    public static float LeadershipFactor(int skillValue) => MathF.Min(skillValue / (float)MathF.Max(1, ModSettings.SkillLevelForMaximumBoost), 1f);

    public static int StartingBoosts(Hero hero, TraitProfile traits, int maxUses)
    {
        int ageBase = LeaderHandler.ResolveStartingBoostCount(hero.Age);
        int genBonus = TraitInfluence.BonusCount(traits.Generosity, ModSettings.TraitInfluenceStrength);
        return MathF.Min(MathF.Max(1, ageBase + genBonus), BoostTypes.All.Count * maxUses);
    }

    public static int MaxUsesPerType(int leadership, TraitProfile traits)
    {
        int genBonus = TraitInfluence.BonusCount(traits.Generosity, ModSettings.TraitInfluenceStrength);
        return MathF.Max(1, MathF.Min(LeaderHandler.ResolveMaxUsesForSkill(leadership), ModSettings.MaxUsesPerBoostType) + genBonus);
    }

    public static float Duration(TraitProfile traits) => BoostHelper.GetDuration(traits);

    public static float Cooldown(TraitProfile traits) => BoostHelper.GetCooldown(traits);

    public static float EffectiveMaxBonus(BoostType boostType, TraitProfile traits, List<TraitContribution>? breakdown = null)
    {
        float traitFraction = BoostHelper.GetPowerTraitFraction(boostType, traits, ModSettings.TraitInfluenceStrength, false, breakdown);
        return MathF.Clamp(ModSettings.MaxBoostBonusMultiplier * (1f + traitFraction), ModConfiguration.MaxBoostBonusMultiplierMin, ModConfiguration.MaxBoostBonusMultiplierMax);
    }

    // Bonus fraction for a given troop-skill factor (0 = untrained troop, 1 = troop at max boost skill).
    public static float BonusFraction(float effectiveMaxBonus, float leadershipFactor, float troopSkillFactor) =>
        effectiveMaxBonus * (Balance.LeadershipWeight * leadershipFactor + Balance.TroopSkillWeight * troopSkillFactor);

    public static int MoraleGain(int leadership, int charm, TraitProfile traits)
    {
        float effectiveMaxGain = TraitInfluence.ScaleDirect(ModSettings.MaxMoraleGain, traits.Mercy, ModSettings.TraitInfluenceStrength, ModConfiguration.MaxMoraleGainMin, ModConfiguration.MaxMoraleGainMax);
        float bonus = BonusFraction(EffectiveMaxBonus(BoostType.MoraleBoost, traits), LeadershipFactor(leadership), LeadershipFactor(charm));
        return MathF.Round(MathF.Min(effectiveMaxGain * bonus, effectiveMaxGain));
    }

    public static float HealPerTick(int leadership, int medicine, TraitProfile traits, List<TraitContribution>? breakdown = null)
    {
        float multiplier = 1f + BonusFraction(EffectiveMaxBonus(BoostType.HealthRegenerationBoost, traits), LeadershipFactor(leadership), LeadershipFactor(medicine));

        int strength = ModSettings.TraitInfluenceStrength;
        float mercy = TraitInfluence.SignedFraction(traits.Mercy, strength);
        float valorRider = TraitInfluence.Rider(traits.Valor, strength);
        if (mercy != 0f) breakdown?.Add(new TraitContribution(TraitKind.Mercy, traits.Mercy, mercy));
        if (valorRider != 0f) breakdown?.Add(new TraitContribution(TraitKind.Valor, traits.Valor, valorRider));

        float normalCap = TraitInfluence.NormalCap(strength);
        float healFraction = MathF.Clamp(mercy + valorRider, -normalCap, normalCap);
        float effectiveHealAmount = MathF.Clamp(ModSettings.HealthRegenerationAmount * (1f + healFraction), ModConfiguration.HealthRegenerationAmountMin, ModConfiguration.HealthRegenerationAmountMax);
        return effectiveHealAmount * multiplier;
    }

    public static float HealInterval(TraitProfile traits) => MathF.Min(ModSettings.HealthRegenerationInterval, Duration(traits));
}