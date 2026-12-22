using System.Collections.Generic;
using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Missions;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Boosts;

internal static class BoostHelper
{
    private static readonly List<Agent> FollowerScratch = [];

    public static float CalculateBoostMultiplier(Agent leader, Agent troop, BoostType boostType, TraitProfile traits)
    {
        int leadershipValue = leader.GetEffectiveLeaderSkillValue(DefaultSkills.Leadership);
        int troopSkillValue = GetTroopSkillValue(leader, troop, boostType);

        float leadershipFactor = MathF.Min(leadershipValue / (float)ModSettings.SkillLevelForMaximumBoost, 1f);
        float troopSkillFactor = MathF.Min(troopSkillValue / (float)ModSettings.SkillLevelForMaximumBoost, 1f);
        float weightedFactor = Balance.LeadershipWeight * leadershipFactor + Balance.TroopSkillWeight * troopSkillFactor;

        float traitFraction = GetPowerTraitFraction(boostType, traits, ModSettings.TraitInfluenceStrength, troop == leader);
        float effectiveMaxBonus = MathF.Clamp(ModSettings.MaxBoostBonusMultiplier * (1f + traitFraction), ModConfiguration.MaxBoostBonusMultiplierMin, ModConfiguration.MaxBoostBonusMultiplierMax);
        return 1f + effectiveMaxBonus * weightedFactor;
    }

    // Boost length: Boost Duration scaled by the leader's Calculating trait.
    public static float GetDuration(TraitProfile traits) =>
        TraitInfluence.ScaleDirect(ModSettings.BoostDuration, traits.Calculating, ModSettings.TraitInfluenceStrength, ModConfiguration.BoostDurationMin, ModConfiguration.BoostDurationMax);

    // Cooldown: Boost Cooldown shortened by the leader's Honor trait.
    public static float GetCooldown(TraitProfile traits) =>
        TraitInfluence.ScaleInverse(ModSettings.BoostCooldown, traits.Honor, ModSettings.TraitInfluenceStrength, ModConfiguration.BoostCooldownMin, ModConfiguration.BoostCooldownMax);

    internal static float GetPowerTraitFraction(BoostType boostType, TraitProfile traits, int strength, bool isSelf, List<TraitContribution>? breakdown = null)
    {
        float fraction = 0f;

        if (IsCombatBoost(boostType))
        {
            float valor = TraitInfluence.SignedFraction(traits.Valor, strength);
            if (boostType == BoostType.DefenceBoost && valor < 0f) valor = 0f; // Cautious fully recovers Defence
            fraction += Contribute(TraitKind.Valor, traits.Valor, valor, breakdown);
        }

        if (boostType == BoostType.AttackDamageBoost)
        {
            fraction += Contribute(TraitKind.Honor, traits.Honor, TraitInfluence.Rider(traits.Honor, strength), breakdown);
            fraction += Contribute(TraitKind.Mercy, traits.Mercy, TraitInfluence.Rider(traits.Mercy, strength), breakdown);
        }

        if (boostType is BoostType.AttackSpeedBoost or BoostType.MovementSpeedBoost)
            fraction += Contribute(TraitKind.Calculating, traits.Calculating, TraitInfluence.Rider(traits.Calculating, strength), breakdown);

        if (isSelf)
            fraction += Contribute(TraitKind.Generosity, traits.Generosity, TraitInfluence.Rider(traits.Generosity, strength), breakdown);

        float cap = GetPowerCap(boostType, strength, isSelf);
        return MathF.Clamp(fraction, -cap, cap);
    }

    public static float GetAverageMorale(Agent leader)
    {
        BattleBoostsMissionBehavior.FillLeaderTroops(leader, FollowerScratch);
        int count = FollowerScratch.Count;
        if (count == 0) return Balance.NoFollowersMorale;

        float total = 0f;
        for (int i = 0; i < count; i++)
            total += FollowerScratch[i].GetMorale();
        FollowerScratch.Clear();
        return total / count;
    }

    private static float Contribute(TraitKind kind, int level, float fraction, List<TraitContribution>? breakdown)
    {
        if (fraction != 0f)
            breakdown?.Add(new TraitContribution(kind, level, fraction));
        return fraction;
    }

    private static bool IsCombatBoost(BoostType boostType) =>
        boostType is BoostType.AttackDamageBoost or BoostType.AttackSpeedBoost or BoostType.MovementSpeedBoost or BoostType.DefenceBoost;

    private static float GetPowerCap(BoostType boostType, int strength, bool isSelf)
    {
        if (boostType is BoostType.AttackSpeedBoost or BoostType.MovementSpeedBoost)
            return TraitInfluence.NormalCap(strength);
        return boostType == BoostType.AttackDamageBoost || isSelf
            ? TraitInfluence.OverdriveCap(strength)
            : TraitInfluence.NormalCap(strength);
    }

    private static int GetTroopSkillValue(Agent leader, Agent troop, BoostType boostType) => boostType switch
    {
        BoostType.MoraleBoost             => leader.GetEffectiveLeaderSkillValue(DefaultSkills.Charm),
        BoostType.MovementSpeedBoost      => troop.Character?.GetSkillValue(troop.HasMount ? DefaultSkills.Riding : DefaultSkills.Athletics) ?? 0,
        BoostType.AttackSpeedBoost        => GetWieldedWeaponSkillValue(troop),
        BoostType.DefenceBoost            => troop.Character?.GetSkillValue(troop.HasShieldCached ? DefaultSkills.OneHanded : DefaultSkills.Athletics) ?? 0,
        BoostType.AttackDamageBoost       => GetWieldedWeaponSkillValue(troop),
        BoostType.HealthRegenerationBoost => leader.GetEffectiveLeaderSkillValue(DefaultSkills.Medicine),
        _                                 => 0,
    };

    private static int GetWieldedWeaponSkillValue(Agent troop)
    {
        MissionWeapon wielded = troop.WieldedWeapon;
        SkillObject? skill = wielded.IsEmpty ? null : wielded.CurrentUsageItem.RelevantSkill;
        return skill != null ? troop.Character?.GetSkillValue(skill) ?? 0 : 0;
    }
}