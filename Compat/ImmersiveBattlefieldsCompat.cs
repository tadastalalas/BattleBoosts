using System;
using System.Collections.Generic;
using System.Reflection;
using BattleBoosts.Diagnostics;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Compat;

// Reads the captain Immersive Battlefields tracks privately for each formation (no Harmony patch).
// IB_Core is added only to land field battles with deployment, so a loaded mod does not mean a running one.
internal static class ImmersiveBattlefieldsCompat
{
    // Fragile: Immersive Battlefields type and field names, re-verify when that mod updates.
    private const string CoreTypeName = "Immersive_Battlefields.IB_Core";
    private const string CaptainListFieldName = "IB_CaptainList";

    private static Type? _ibCoreType;
    private static FieldInfo? _captainListField;
    private static bool _typeResolved;
    private static bool _failureLogged;

    private static bool EnsureResolved()
    {
        if (_typeResolved) return _ibCoreType != null;

        _typeResolved = true;

        // Immersive Battlefields is optional and not referenced at build time.
#pragma warning disable BHA0003
        _ibCoreType = AccessTools.TypeByName(CoreTypeName);
#pragma warning restore BHA0003
        if (_ibCoreType != null)
        {
            _captainListField = _ibCoreType.GetField(CaptainListFieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            if (_captainListField == null)
                BbLog.Warn($"Immersive Battlefields found, but {CoreTypeName}.{CaptainListFieldName} was not (other version?): its captains are not adopted.");
        }

        return _ibCoreType != null;
    }

    // IB's pick for this formation, never the player (IB may pick him as the first hero of his formation); null when IB_Core is
    // not in this mission or has no usable pick.
    public static Agent? TryGetIBCaptainCandidate(Formation formation)
    {
        if (!EnsureResolved() || _captainListField == null || Mission.Current == null)
            return null;

        try
        {
            object? ibCore = null;
            List<MissionBehavior> behaviors = Mission.Current.MissionBehaviors;
            for (int i = 0; i < behaviors.Count; i++)
            {
                if (behaviors[i].GetType() == _ibCoreType)
                {
                    ibCore = behaviors[i];
                    break;
                }
            }

            if (ibCore == null) return null;

            if (_captainListField.GetValue(ibCore) is not List<Agent>[] captainLists)
                return null;

            for (int i = 0; i < captainLists.Length; i++)
            {
                List<Agent> list = captainLists[i];
                if (list == null) continue;
                for (int j = 0; j < list.Count; j++)
                {
                    Agent agent = list[j];
                    if (agent != null && agent.IsActive() && !agent.IsRetreating() && !agent.IsPlayerControlled && agent.Formation == formation)
                        return agent;
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            if (!_failureLogged)
            {
                _failureLogged = true;
                BbLog.Error("Reading Immersive Battlefields' captains failed (other version?). Logged once.", ex);
            }

            return null;
        }
    }
}