using BattleBoosts.Models;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Boosts
{
    internal interface ITickableBoost
    {
        void Tick(Agent agent, ActiveBoost boost, MCMSettings settings, float dt);
    }
}