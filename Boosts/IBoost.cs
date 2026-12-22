using BattleBoosts.Data;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts;

internal interface IBoost
{
    bool IsConditionMet(Agent leader);
    ActiveBoost? Init(Agent agent, Agent leader, TraitProfile traits);
    void Remove(Agent agent, ActiveBoost boost);
}