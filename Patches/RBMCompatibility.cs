using System;
using System.Reflection;
using HarmonyLib;
using BattleBoosts.Boosts;
using BattleBoosts.Enums;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;
// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global

namespace BattleBoosts.Patches
{
    public static class RBMCompatibility
    {
        private static Type? _rbmArmorReworkType;
        private static bool _typeResolved;

        private static Type? RbmArmorReworkType
        {
            get
            {
                if (_typeResolved)
                    return _rbmArmorReworkType;
                
                _rbmArmorReworkType = Type.GetType("RBMCombat.ArmorRework, RBMCombat");
                _typeResolved = true;
                return _rbmArmorReworkType;
            }
        }
        
        public static bool IsRBMActive => RbmArmorReworkType != null;
        
        public static void ApplyPatches(Harmony harmony)
        {
            if (RbmArmorReworkType == null)
                return;
            
            MethodInfo? rbmMethod = RbmArmorReworkType.GetMethod("GetBaseArmorEffectivenessForBodyPartRBM", BindingFlags.Public | BindingFlags.Static);
            MethodInfo? armorPostfix = typeof(RBMArmorPatch).GetMethod("Postfix", BindingFlags.Public | BindingFlags.Static);
            if (rbmMethod == null || armorPostfix == null) return;
            harmony.Patch(rbmMethod, postfix: new HarmonyMethod(armorPostfix));

            MethodInfo? computeBlowDamageMethod = typeof(MissionCombatMechanicsHelper).GetMethod("ComputeBlowDamage", BindingFlags.NonPublic | BindingFlags.Static);
            MethodInfo? damagePostfix = typeof(RBMDamagePatch).GetMethod("Postfix", BindingFlags.Public | BindingFlags.Static);
            if (computeBlowDamageMethod == null || damagePostfix == null) return;
            harmony.Patch(computeBlowDamageMethod, postfix: new HarmonyMethod(damagePostfix));
        }
    }

    internal static class RBMArmorPatch
    {
        public static void Postfix(ref float __result, Agent? agent)
        {
            if (agent == null || Mission.Current == null)
                return;
            
            var missionBehavior = Mission.Current.GetMissionBehavior<BattleBoostsMissionBehavior>();
            var boostHandler = missionBehavior?.BoostHandler;
            
            if (boostHandler == null)
                return;

            if (!boostHandler.IsDefenceBoostActiveFor(agent))
                return;
            
            var activeBoost = boostHandler.GetActiveBoost(agent, BoostType.DefenceBoost);
            if (activeBoost == null)
                return;

            float boostMultiplier = BoostHelper.CalculateBoostMultiplier(activeBoost.Leader, agent, BoostType.DefenceBoost, MCMSettings.Instance ?? new MCMSettings(), activeBoost.Traits);
            __result *= boostMultiplier;
        }
    }

    internal static class RBMDamagePatch
    {
        // Matches vanilla's own clamp in MissionCombatMechanicsHelper.ComputeBlowDamage, so a boosted
        // hit can never exceed what the engine itself treats as the maximum sane single-blow damage.
        private const int VanillaMaxBlowDamage = 2000;

        public static void Postfix(ref AttackInformation attackInformation, ref int inflictedDamage)
        {
            Agent? attacker = attackInformation.AttackerAgent;
            if (attacker == null || inflictedDamage <= 0 || Mission.Current == null)
                return;

            var missionBehavior = Mission.Current.GetMissionBehavior<BattleBoostsMissionBehavior>();
            var boostHandler = missionBehavior?.BoostHandler;

            if (boostHandler == null || !boostHandler.IsAttackDamageBoostActiveFor(attacker))
                return;

            var activeBoost = boostHandler.GetActiveBoost(attacker, BoostType.AttackDamageBoost);
            if (activeBoost == null)
                return;

            float boostMultiplier = BoostHelper.CalculateBoostMultiplier(activeBoost.Leader, attacker, BoostType.AttackDamageBoost, MCMSettings.Instance ?? new MCMSettings(), activeBoost.Traits);
            inflictedDamage = MBMath.ClampInt(MathF.Round(inflictedDamage * boostMultiplier), 0, VanillaMaxBlowDamage);
        }
    }
}