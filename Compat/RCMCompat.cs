using System;
using System.Collections;
using System.Reflection;
using BattleBoosts.Boosts;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using BattleBoosts.Missions;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Compat;

// BB-FEATURE: Realistic Combat Mod compat: Defence scales RCM's cached armor | gate: RCM installed | Postfix: RCM caches each agent's armor itself (MaterialClassifier.CacheAgentArmor), so the cache is scaled after it is built
internal static class RCMCompat
{
    // Fragile: RCM type, field and method names, re-verify when RCM updates.
    private const string MaterialClassifierTypeName = "RCM.MaterialClassifier";
    private const string ArmorProfileTypeName = "RCM.ArmorProfile";
    private const string AgentArmorSetTypeName = "AgentArmorSet";
    private const string AgentCacheFieldName = "_agentCache";
    private const string RemoveAgentCacheMethodName = "RemoveAgentCache";
    private const string CacheAgentArmorMethodName = "CacheAgentArmor";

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
    private static bool _reflectionFailureLogged;

    internal static bool IsRCMActive => EnsureResolved();

    private static bool EnsureResolved()
    {
        if (_typeResolved)
            return _fullyResolved;

        _typeResolved = true;

        // RCM is optional and not referenced at build time.
#pragma warning disable BHA0003
        _materialClassifierType = AccessTools.TypeByName(MaterialClassifierTypeName);
        if (_materialClassifierType == null)
            return false;

        Type? agentArmorSetType = _materialClassifierType.GetNestedType(AgentArmorSetTypeName, BindingFlags.Public);
        Type? armorProfileType = AccessTools.TypeByName(ArmorProfileTypeName);
#pragma warning restore BHA0003
        if (agentArmorSetType == null || armorProfileType == null)
            return false;

        _agentCacheField = _materialClassifierType.GetField(AgentCacheFieldName, BindingFlags.NonPublic | BindingFlags.Static);
        _removeAgentCacheMethod = _materialClassifierType.GetMethod(RemoveAgentCacheMethodName, BindingFlags.Public | BindingFlags.Static);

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

    // Called once, after every module is loaded.
    internal static void TryApply(Harmony harmony)
    {
        if (!EnsureResolved())
        {
            if (_materialClassifierType == null)
                BbLog.Debug("RCM not installed: RCM compat off.");
            else
                BbLog.Warn("RCM found, but its armor cache members were not (other RCM version?): Defence does not boost RCM armor.");
            return;
        }

        MethodInfo? cacheMethod = _materialClassifierType!.GetMethod(CacheAgentArmorMethodName, BindingFlags.Public | BindingFlags.Static);
        if (cacheMethod == null)
        {
            BbLog.Warn($"{MaterialClassifierTypeName}.{CacheAgentArmorMethodName} not found (other RCM version?): Defence does not boost RCM armor.");
            return;
        }

        harmony.Patch(cacheMethod, postfix: new HarmonyMethod(AccessTools.Method(typeof(RCMCompat), nameof(ArmorCachePostfix))));
        BbLog.Debug($"Patched {MaterialClassifierTypeName}.{CacheAgentArmorMethodName}: Defence boosts RCM armor.");
    }

    internal static void InvalidateAgentArmorCache(Agent agent)
    {
        if (!EnsureResolved() || agent == null)
            return;

        try
        {
            _removeAgentCacheMethod!.Invoke(null, [agent]);
        }
        catch (Exception ex)
        {
            // Best-effort — a reflection mismatch must never break combat.
            LogReflectionFailureOnce(ex);
        }
    }

    private static void ScaleCachedArmor(Agent agent, float multiplier)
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
        catch (Exception ex)
        {
            // Best-effort — a reflection mismatch must never break combat.
            LogReflectionFailureOnce(ex);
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

    private static void LogReflectionFailureOnce(Exception ex)
    {
        if (_reflectionFailureLogged) return;
        _reflectionFailureLogged = true;
        BbLog.Error("RCM armor cache could not be updated (other RCM version?). Logged once.", ex);
    }

    private static void ArmorCachePostfix(Agent agent)
    {
        if (agent == null || Mission.Current == null)
            return;

        BoostHandler? boostHandler = Mission.Current.GetMissionBehavior<BattleBoostsMissionBehavior>()?.BoostHandler;
        if (boostHandler == null || !boostHandler.IsDefenceBoostActiveFor(agent))
            return;

        ActiveBoost? activeBoost = boostHandler.GetActiveBoost(agent, BoostType.DefenceBoost);
        if (activeBoost == null)
            return;

        ScaleCachedArmor(agent, BoostHelper.CalculateBoostMultiplier(activeBoost.Leader, agent, BoostType.DefenceBoost, activeBoost.Traits));
    }
}