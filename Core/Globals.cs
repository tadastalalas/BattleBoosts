using BattleBoosts.Missions;

namespace BattleBoosts.Core;

// Runtime state shared with the patches.
internal static class Globals
{
    // The current battle's boost handler; null outside a battle.
    internal static BoostHandler? ActiveBoostHandler;
}
