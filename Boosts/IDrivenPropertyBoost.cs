using BattleBoosts.Models;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts
{
    internal interface IDrivenPropertyBoost
    {
        // Re-applies the boost after the engine recalculated AgentDrivenProperties from scratch.
        // Must rebase the stored Original* values to the fresh engine baseline before multiplying,
        // so Remove() later restores the correct (current) base. Returns true if properties changed.
        bool Reapply(Agent recalculatedAgent, ActiveBoost boost, MCMSettings settings);
    }
}