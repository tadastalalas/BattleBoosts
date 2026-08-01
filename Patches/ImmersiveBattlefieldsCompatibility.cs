using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Patches
{
    internal static class ImmersiveBattlefieldsCompatibility
    {
        private static Type? _ibCoreType;
        private static FieldInfo? _captainListField;
        private static bool _typeResolved;

        private static bool EnsureResolved()
        {
            if (_typeResolved) return _ibCoreType != null;

            _typeResolved = true;
            _ibCoreType = Type.GetType("Immersive_Battlefields.IB_Core, Immersive_Battlefields");
            if (_ibCoreType != null)
                _captainListField = _ibCoreType.GetField("IB_CaptainList", BindingFlags.NonPublic | BindingFlags.Instance);

            return _ibCoreType != null;
        }

        public static bool IsIBActive => EnsureResolved();

        public static Agent? TryGetIBCaptainCandidate(Formation formation)
        {
            if (!EnsureResolved() || _captainListField == null || Mission.Current == null)
                return null;

            try
            {
                object? ibCore = null;
                foreach (var behavior in Mission.Current.MissionBehaviors)
                {
                    if (behavior.GetType() == _ibCoreType)
                    {
                        ibCore = behavior;
                        break;
                    }
                }
                if (ibCore == null) return null;

                if (_captainListField.GetValue(ibCore) is not List<Agent>[] captainLists)
                    return null;

                foreach (var list in captainLists)
                {
                    if (list == null) continue;
                    foreach (var agent in list)
                    {
                        if (agent != null && agent.IsActive() && !agent.IsRetreating() && agent.Formation == formation)
                            return agent;
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}