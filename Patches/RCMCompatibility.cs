using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using BattleBoosts.Boosts;
using BattleBoosts.Enums;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Patches
{
    public static class RCMCompatibility
    {
        private const string RCMAssembly = "RealisticCombatMod";

        private static Type? _materialClassifierType;
        private static FieldInfo? _agentCacheField;
        private static MethodInfo? _removeAgentCacheMethod;
        private static FieldInfo? _headField;
        private static FieldInfo? _bodyField;
        private static FieldInfo? _handsField;
        private static FieldInfo? _legsField;
        private static FieldInfo? _capeField;
        private static FieldInfo? _headArmorField;
        private static FieldInfo? _faceArmorField;
        private static FieldInfo? _neckArmorField;
        private static FieldInfo? _bodyArmorField;
        private static FieldInfo? _armArmorField;
        private static FieldInfo? _legArmorField;
        private static bool _typeResolved;
        private static bool _fullyResolved;

        private static bool EnsureResolved()
        {
            if (_typeResolved)
                return _fullyResolved;

            _typeResolved = true;
            _materialClassifierType = Type.GetType($"RCM.MaterialClassifier, {RCMAssembly}");
            if (_materialClassifierType == null)
                return false;

            Type? agentArmorSetType = _materialClassifierType.GetNestedType("AgentArmorSet", BindingFlags.Public);
            Type? armorProfileType = Type.GetType($"RCM.ArmorProfile, {RCMAssembly}");
            if (agentArmorSetType == null || armorProfileType == null)
                return false;

            _agentCacheField = _materialClassifierType.GetField("_agentCache", BindingFlags.NonPublic | BindingFlags.Static);
            _removeAgentCacheMethod = _materialClassifierType.GetMethod("RemoveAgentCache", BindingFlags.Public | BindingFlags.Static);

            _headField = agentArmorSetType.GetField("Head");
            _bodyField = agentArmorSetType.GetField("Body");
            _handsField = agentArmorSetType.GetField("Hands");
            _legsField = agentArmorSetType.GetField("Legs");
            _capeField = agentArmorSetType.GetField("Cape");

            _headArmorField = armorProfileType.GetField("HeadArmor");
            _faceArmorField = armorProfileType.GetField("FaceArmor");
            _neckArmorField = armorProfileType.GetField("NeckArmor");
            _bodyArmorField = armorProfileType.GetField("BodyArmor");
            _armArmorField = armorProfileType.GetField("ArmArmor");
            _legArmorField = armorProfileType.GetField("LegArmor");

            _fullyResolved = _agentCacheField != null && _removeAgentCacheMethod != null
                && _headField != null && _bodyField != null && _handsField != null && _legsField != null && _capeField != null
                && _headArmorField != null && _faceArmorField != null && _neckArmorField != null
                && _bodyArmorField != null && _armArmorField != null && _legArmorField != null;

            return _fullyResolved;
        }

        public static bool IsRCMActive => EnsureResolved();

        public static void ApplyPatches(Harmony harmony)
        {
            if (!EnsureResolved())
                return;

            MethodInfo? cacheMethod = _materialClassifierType!.GetMethod("CacheAgentArmor", BindingFlags.Public | BindingFlags.Static);
            MethodInfo? postfix = typeof(RCMArmorCachePatch).GetMethod("Postfix", BindingFlags.Public | BindingFlags.Static);
            if (cacheMethod != null && postfix != null)
                harmony.Patch(cacheMethod, postfix: new HarmonyMethod(postfix));
        }

        public static void InvalidateAgentArmorCache(Agent agent)
        {
            if (!EnsureResolved() || agent == null)
                return;

            try
            {
                _removeAgentCacheMethod!.Invoke(null, new object[] { agent });
            }
            catch
            {
                // Best-effort — a reflection mismatch must never break combat.
            }
        }

        internal static void ScaleCachedArmor(Agent agent, float multiplier)
        {
            if (!EnsureResolved())
                return;

            try
            {
                if (_agentCacheField!.GetValue(null) is not IDictionary cache)
                    return;

                object key = agent.Index;
                if (!cache.Contains(key))
                    return;

                object armorSet = cache[key]!;
                ScaleSlot(armorSet, _headField!, multiplier);
                ScaleSlot(armorSet, _bodyField!, multiplier);
                ScaleSlot(armorSet, _handsField!, multiplier);
                ScaleSlot(armorSet, _legsField!, multiplier);
                ScaleSlot(armorSet, _capeField!, multiplier);
                cache[key] = armorSet;
            }
            catch
            {
                // Best-effort — a reflection mismatch must never break combat.
            }
        }

        private static void ScaleSlot(object armorSetBoxed, FieldInfo slotField, float multiplier)
        {
            object? profileBoxed = slotField.GetValue(armorSetBoxed);
            if (profileBoxed == null)
                return;

            ScaleField(profileBoxed, _headArmorField!, multiplier);
            ScaleField(profileBoxed, _faceArmorField!, multiplier);
            ScaleField(profileBoxed, _neckArmorField!, multiplier);
            ScaleField(profileBoxed, _bodyArmorField!, multiplier);
            ScaleField(profileBoxed, _armArmorField!, multiplier);
            ScaleField(profileBoxed, _legArmorField!, multiplier);
            slotField.SetValue(armorSetBoxed, profileBoxed);
        }

        private static void ScaleField(object profileBoxed, FieldInfo field, float multiplier)
        {
            float value = (float)field.GetValue(profileBoxed)!;
            field.SetValue(profileBoxed, value * multiplier);
        }
    }

    internal static class RCMArmorCachePatch
    {
        public static void Postfix(Agent agent)
        {
            if (agent == null || Mission.Current == null)
                return;

            var missionBehavior = Mission.Current.GetMissionBehavior<BattleBoostsMissionBehavior>();
            var boostHandler = missionBehavior?.BoostHandler;
            if (boostHandler == null || !boostHandler.IsDefenceBoostActiveFor(agent))
                return;

            var activeBoost = boostHandler.GetActiveBoost(agent, BoostType.DefenceBoost);
            if (activeBoost == null)
                return;

            float boostMultiplier = BoostHelper.CalculateBoostMultiplier(activeBoost.Leader, agent, BoostType.DefenceBoost, MCMSettings.Instance ?? new MCMSettings(), activeBoost.Traits);
            RCMCompatibility.ScaleCachedArmor(agent, boostMultiplier);
        }
    }
}