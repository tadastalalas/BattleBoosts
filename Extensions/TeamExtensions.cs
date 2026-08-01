using System;
using BattleBoosts.Enums;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Extensions
{
    internal static class TeamExtensions
    {
        public static Formation? GetBiggestFormation(this Team team, TroopCategory category)
        {
            MBList<Formation> formations = team.FormationsIncludingEmpty;
            Formation? biggest = null;
            int biggestCount = 0;

            for (int i = 0; i < formations.Count; i++)
            {
                Formation formation = formations[i];
                int count = formation.CountOfUnits;
                if (count == 0 || formation.GetTroopCategory() != category) continue;

                if (biggest == null || count > biggestCount)
                {
                    biggest = formation;
                    biggestCount = count;
                }
            }
            return biggest;
        }

        public static bool AnyFormationSatisfies(this Team team, TroopCategory category, Func<Formation, bool> predicate)
        {
            MBList<Formation> formations = team.FormationsIncludingEmpty;
            for (int i = 0; i < formations.Count; i++)
            {
                Formation formation = formations[i];
                if (formation.CountOfUnits == 0 || formation.GetTroopCategory() != category) continue;
                if (predicate(formation)) return true;
            }
            return false;
        }

        public static bool AreAllFormationsSafeExcept(this Team team, TroopCategory excludedCategory, float minSafeDistance)
        {
            MBList<Formation> formations = team.FormationsIncludingEmpty;
            for (int i = 0; i < formations.Count; i++)
            {
                Formation formation = formations[i];
                if (formation.CountOfUnits == 0 || formation.GetTroopCategory() == excludedCategory) continue;
                if (!formation.IsSafeFromClosestEnemyFormation(minSafeDistance)) return false;
            }
            return true;
        }

        public static float GetTroopRatio(this Team team, TroopCategory category) => category switch
        {
            TroopCategory.Cavalry       => team.QuerySystem.CavalryRatio,
            TroopCategory.Archers       => team.QuerySystem.RangedRatio,
            TroopCategory.MountedArchers => team.QuerySystem.RangedCavalryRatio,
            _                           => team.QuerySystem.InfantryRatio,
        };
    }
}