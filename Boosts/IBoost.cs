using BattleBoosts.Models;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts
{
    internal interface IBoost
    {
        bool IsConditionMet(Agent leader, MCMSettings settings);
        ActiveBoost? Init(Agent agent, Agent leader, MCMSettings settings, TraitProfile traits);
        void Remove(Agent agent, ActiveBoost boost, MCMSettings settings);
    }
}