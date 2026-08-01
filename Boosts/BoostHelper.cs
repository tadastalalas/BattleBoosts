using System.Collections.Generic;
using BattleBoosts.Enums;
using BattleBoosts.Extensions;
using BattleBoosts.Models;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Boosts
{
    internal enum TraitKind { Valor, Calculating, Honor, Generosity, Mercy }
    internal readonly record struct TraitContribution(TraitKind Kind, int Level, float Fraction);
    
    internal static class BoostHelper
    {
        internal const float LeadershipWeight = 0.3f;
        internal const float TroopSkillWeight = 0.7f;

        public static float CalculateBoostMultiplier(Agent leader, Agent troop, BoostType boostType, MCMSettings settings, TraitProfile traits)
        {
            int leadershipValue = leader.GetEffectiveLeaderSkillValue(DefaultSkills.Leadership);
            int troopSkillValue = GetTroopSkillValue(leader, troop, boostType);

            float leadershipFactor = MathF.Min(leadershipValue / (float)settings.SkillLevelForMaximumBoost, 1f);
            float troopSkillFactor = MathF.Min(troopSkillValue / (float)settings.SkillLevelForMaximumBoost, 1f);
            float weightedFactor = LeadershipWeight * leadershipFactor + TroopSkillWeight * troopSkillFactor;

            float traitFraction = GetPowerTraitFraction(boostType, traits, settings.TraitInfluenceStrength, troop == leader);
            float effectiveMaxBonus = MathF.Clamp(settings.MaxBoostBonusMultiplier * (1f + traitFraction), 0f, 3f);
            return 1f + effectiveMaxBonus * weightedFactor;
        }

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

        public static float GetAverageMorale(Agent leader)
        {
            List<Agent> followers = BattleBoostsMissionBehavior.GetLeaderTroops(leader);
            if (followers.Count == 0) return 100f;

            float total = 0f;
            for (int i = 0; i < followers.Count; i++)
                total += followers[i].GetMorale();
            return total / followers.Count;
        }
    }
}