using System;
using BattleBoosts.Core;
using BattleBoosts.Missions;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Patches;

// BB-FEATURE: Stat boosts survive the game recalculating a troop's stats (weapon switch, ammo, reload, mount/dismount, orders) | gate: always (only acts while a battle has active boosts) | Postfix: Agent.UpdateAgentProperties rebuilds AgentDrivenProperties from scratch, so active boosts are re-applied right after
[HarmonyPatch(typeof(Agent), nameof(Agent.UpdateAgentProperties))]
internal class AgentPatch
{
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