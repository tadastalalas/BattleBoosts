using BattleBoosts.Data;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts;

internal interface ITickableBoost
{
    void Tick(Agent agent, ActiveBoost boost, float dt);
}