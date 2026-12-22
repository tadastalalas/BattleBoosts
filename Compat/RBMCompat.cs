using System;
using System.Reflection;
using BattleBoosts.Boosts;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using BattleBoosts.Missions;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Compat;

// BB-FEATURE: Realistic Battle Mod compat: Defence scales RBM's armor and Attack Damage scales the final blow damage | gate: RBM installed | Postfix: RBM computes armor itself, so the driven-property armor and damage bonuses never reach its combat
internal static class RBMCompat
{
    // Fragile: RBM type and method names, re-verify when RBM updates.
    private const string ArmorReworkTypeName = "RBMCombat.ArmorRework";
    private const string ArmorMethodName = "GetBaseArmorEffectivenessForBodyPartRBM";

    // Fragile: private vanilla method, re-verify on every game version (1.5.7: in AttackInformation, out int inflictedDamage).
    private const string ComputeBlowDamageMethodName = "ComputeBlowDamage";

    // Matches vanilla's own clamp in MissionCombatMechanicsHelper.ComputeBlowDamage, so a boosted
    // hit can never exceed what the engine itself treats as the maximum sane single-blow damage.
    private const int VanillaMaxBlowDamage = 2000;

    private static Type? _armorReworkType;
    private static bool _typeResolved;

    internal static bool IsRBMActive => ArmorReworkType != null;

    private static Type? ArmorReworkType
    {
        get
        {
            if (_typeResolved) return _armorReworkType;

            // RBM is optional and not referenced at build time.
#pragma warning disable BHA0003
            _armorReworkType = AccessTools.TypeByName(ArmorReworkTypeName);
#pragma warning restore BHA0003
            _typeResolved = true;
            return _armorReworkType;
        }
    }

    // Called once, after every module is loaded.
    internal static void TryApply(Harmony harmony)
    {
        Type? armorReworkType = ArmorReworkType;
        if (armorReworkType == null)
        {
            BbLog.Debug("RBM not installed: RBM compat off.");
            return;
        }

        MethodInfo? rbmMethod = armorReworkType.GetMethod(ArmorMethodName, BindingFlags.Public | BindingFlags.Static);
        if (rbmMethod != null)
        {
            harmony.Patch(rbmMethod, postfix: new HarmonyMethod(AccessTools.Method(typeof(RBMCompat), nameof(ArmorPostfix))));
            BbLog.Debug($"Patched {ArmorReworkTypeName}.{ArmorMethodName}: Defence boosts RBM armor.");
        }
        else
        {
            BbLog.Warn($"{ArmorReworkTypeName}.{ArmorMethodName} not found (other RBM version?): Defence does not boost RBM armor.");
        }

        MethodInfo? computeBlowDamage = AccessTools.Method(typeof(MissionCombatMechanicsHelper), ComputeBlowDamageMethodName);
        if (computeBlowDamage != null)
        {
            harmony.Patch(computeBlowDamage, postfix: new HarmonyMethod(AccessTools.Method(typeof(RBMCompat), nameof(DamagePostfix))));
            BbLog.Debug($"Patched {nameof(MissionCombatMechanicsHelper)}.{ComputeBlowDamageMethodName}: Attack Damage boosts blow damage under RBM.");
        }
        else
        {
            BbLog.Warn($"{nameof(MissionCombatMechanicsHelper)}.{ComputeBlowDamageMethodName} not found: Attack Damage does not work with RBM.");
        }
    }

    private static void ArmorPostfix(ref float __result, Agent? agent)
    {
        if (agent == null || Mission.Current == null)
            return;

        BoostHandler? boostHandler = Mission.Current.GetMissionBehavior<BattleBoostsMissionBehavior>()?.BoostHandler;
        if (boostHandler == null || !boostHandler.IsDefenceBoostActiveFor(agent))
            return;

        ActiveBoost? activeBoost = boostHandler.GetActiveBoost(agent, BoostType.DefenceBoost);
        if (activeBoost == null)
            return;

        __result *= BoostHelper.CalculateBoostMultiplier(activeBoost.Leader, agent, BoostType.DefenceBoost, activeBoost.Traits);
    }

    private static void DamagePostfix(ref AttackInformation attackInformation, ref int inflictedDamage)
    {
        Agent? attacker = attackInformation.AttackerAgent;
        if (attacker == null || inflictedDamage <= 0 || Mission.Current == null)
            return;

        BoostHandler? boostHandler = Mission.Current.GetMissionBehavior<BattleBoostsMissionBehavior>()?.BoostHandler;
        if (boostHandler == null || !boostHandler.IsAttackDamageBoostActiveFor(attacker))
            return;

        ActiveBoost? activeBoost = boostHandler.GetActiveBoost(attacker, BoostType.AttackDamageBoost);
        if (activeBoost == null)
            return;

        float boostMultiplier = BoostHelper.CalculateBoostMultiplier(activeBoost.Leader, attacker, BoostType.AttackDamageBoost, activeBoost.Traits);
        inflictedDamage = MBMath.ClampInt(MathF.Round(inflictedDamage * boostMultiplier), 0, VanillaMaxBlowDamage);
    }
}