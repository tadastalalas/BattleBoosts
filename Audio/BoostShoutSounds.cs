using System.Collections.Generic;
using BattleBoosts.Enums;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Audio
{
    internal static class BoostShoutSounds
    {
        private static readonly Dictionary<BoostType, string> BaseNames = new()
        {
            { BoostType.MoraleBoost, "battleboosts_shout_morale" },
            { BoostType.MovementSpeedBoost, "battleboosts_shout_movement_speed" },
            { BoostType.AttackSpeedBoost, "battleboosts_shout_attack_speed" },
            { BoostType.DefenceBoost, "battleboosts_shout_defence" },
            { BoostType.AttackDamageBoost, "battleboosts_shout_attack_damage" },
            { BoostType.HealthRegenerationBoost, "battleboosts_shout_health_regeneration" },
        };

        private static readonly Dictionary<string, int> SoundIdCache = new();

        public static void Play(Agent leader, BoostType boostType)
        {
            if (leader == null || Mission.Current == null || !BaseNames.TryGetValue(boostType, out string baseName))
                return;

            string soundName = baseName + (leader.IsFemale ? "_female" : "_male");

            if (!SoundIdCache.TryGetValue(soundName, out int soundId))
            {
                soundId = SoundEvent.GetEventIdFromString(soundName);
                if (soundId >= 0)
                    SoundIdCache[soundName] = soundId;
            }

            if (soundId < 0) return;

            Mission.Current.MakeSound(soundId, leader.Position, false, true, -1, -1);
        }
    }
}