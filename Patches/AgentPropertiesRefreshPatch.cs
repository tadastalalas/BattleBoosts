using System;
using System.Reflection;
using HarmonyLib;
using BattleBoosts.Handlers;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Patches
{
    // Vanilla Agent.UpdateAgentProperties() rebuilds AgentDrivenProperties from scratch
    // (weapon switch, ammo consume/reload, mount/dismount, formation order changes),
    // silently wiping any driven-property boost. Re-apply active boosts right after.
    internal static class AgentPropertiesRefreshPatch
    {
        public static void ApplyPatches(Harmony harmony)
        {
            MethodInfo? target = typeof(Agent).GetMethod(nameof(Agent.UpdateAgentProperties), BindingFlags.Public | BindingFlags.Instance);
            MethodInfo? postfix = typeof(AgentPropertiesRefreshPatch).GetMethod(nameof(Postfix), BindingFlags.NonPublic | BindingFlags.Static);
            if (target == null || postfix == null) return;
            harmony.Patch(target, postfix: new HarmonyMethod(postfix));
        }

        [ThreadStatic] private static bool _reentry;

        private static void Postfix(Agent __instance)
        {
            if (_reentry) return;
            BoostHandler? handler = Globals.ActiveBoostHandler;
            if (handler == null || __instance?.AgentDrivenProperties == null) return;
            _reentry = true;
            try { handler.OnAgentPropertiesRecalculated(__instance); }
            finally { _reentry = false; }
        }
    }
}