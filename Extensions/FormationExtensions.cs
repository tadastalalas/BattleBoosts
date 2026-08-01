using System;
using BattleBoosts.Enums;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Extensions
{
    internal static class FormationExtensions
    {
        private static readonly Func<Agent, bool> IsWoundedPredicate = agent => agent.Health < agent.HealthLimit;

        public static TroopCategory GetTroopCategory(this Formation formation)
        {
            FormationQuerySystem query = formation.QuerySystem;
            if (query.IsRangedCavalryFormation) return TroopCategory.MountedArchers;
            if (query.IsCavalryFormation) return TroopCategory.Cavalry;
            if (query.IsRangedFormation) return TroopCategory.Archers;
            return TroopCategory.Infantry;
        }

        public static bool IsMoving(this Formation formation)
            => formation.CachedCurrentVelocity.LengthSquared >= Globals.MinimumMovingFormationSpeed * Globals.MinimumMovingFormationSpeed;
        
        public static float GetClosestEnemyFormationDistanceSquared(this Formation formation, bool excludeMountedArcherEnemies = false)
        {
            if (!excludeMountedArcherEnemies)
                return formation.CachedClosestEnemyFormationDistanceSquared;

            Team? team = formation.Team;
            if (team == null) return float.MaxValue;

            Vec3 origin = new(formation.CachedAveragePosition, formation.CachedMedianPosition.GetNavMeshZ());
            float closestSquared = float.MaxValue;

            foreach (Team otherTeam in Mission.Current.Teams)
            {
                if (!otherTeam.IsEnemyOf(team)) continue;

                MBList<Formation> enemyFormations = otherTeam.FormationsIncludingSpecialAndEmpty;
                for (int i = 0; i < enemyFormations.Count; i++)
                {
                    Formation enemyFormation = enemyFormations[i];
                    if (enemyFormation.CountOfUnits == 0 || enemyFormation.GetTroopCategory() == TroopCategory.MountedArchers) continue;

                    float distanceSquared = enemyFormation.CachedMedianPosition.GetNavMeshVec3().DistanceSquared(origin);
                    if (distanceSquared < closestSquared) closestSquared = distanceSquared;
                }
            }
            return closestSquared;
        }

        public static bool IsClosestEnemyFormationWithin(this Formation formation, float maxDistance, bool excludeMountedArcherEnemies = false)
            => formation.GetClosestEnemyFormationDistanceSquared(excludeMountedArcherEnemies) <= maxDistance * maxDistance;

        public static bool IsClosestEnemyFormationInRange(this Formation formation, float minDistance, float maxDistance)
        {
            float distanceSquared = formation.GetClosestEnemyFormationDistanceSquared();
            return distanceSquared >= minDistance * minDistance && distanceSquared <= maxDistance * maxDistance;
        }

        public static bool IsSafeFromClosestEnemyFormation(this Formation formation, float minSafeDistance, bool excludeMountedArcherEnemies = false)
            => formation.GetClosestEnemyFormationDistanceSquared(excludeMountedArcherEnemies) >= minSafeDistance * minSafeDistance;

        public static float GetWoundedTroopRatio(this Formation formation)
        {
            int total = formation.CountOfUnits;
            return total == 0 ? 0f : formation.GetCountOfUnitsWithCondition(IsWoundedPredicate) / (float)total;
        }
    }
}