using System.Collections.Generic;
using TaleWorlds.Localization;

namespace BattleBoosts.Enums
{
    internal enum BoostType { AttackDamageBoost, AttackSpeedBoost, DefenceBoost, MovementSpeedBoost, MoraleBoost, HealthRegenerationBoost }

    internal static class BoostTypes
    {
        public static readonly IReadOnlyList<BoostType> All = new[]
        {
            BoostType.AttackDamageBoost, BoostType.AttackSpeedBoost,
            BoostType.DefenceBoost, BoostType.MovementSpeedBoost,
            BoostType.MoraleBoost, BoostType.HealthRegenerationBoost
        };
    }

    internal static class BoostTypeExtensions
    {
        public static string GetDisplayName(this BoostType type) => type switch
        {
            BoostType.AttackDamageBoost       => new TextObject("{=BB_013}Attack Damage").ToString(),
            BoostType.AttackSpeedBoost        => new TextObject("{=BB_014}Attack Speed").ToString(),
            BoostType.DefenceBoost            => new TextObject("{=BB_015}Defence").ToString(),
            BoostType.MovementSpeedBoost      => new TextObject("{=BB_016}Movement Speed").ToString(),
            BoostType.MoraleBoost             => new TextObject("{=BB_017}Morale").ToString(),
            BoostType.HealthRegenerationBoost => new TextObject("{=BB_018}Health Regeneration").ToString(),
            _                                 => type.ToString()
        };

        public static string GetIconSprite(this BoostType type) => type switch
        {
            BoostType.AttackDamageBoost       => "custom_battleboosts_attack_damage_sprite",
            BoostType.AttackSpeedBoost        => "custom_battleboosts_attack_speed_sprite",
            BoostType.DefenceBoost            => "custom_battleboosts_defence_sprite",
            BoostType.MovementSpeedBoost      => "custom_battleboosts_movement_speed_sprite",
            BoostType.MoraleBoost             => "custom_battleboosts_morale_sprite",
            BoostType.HealthRegenerationBoost => "custom_battleboosts_health_regeneration_sprite",
            _                                 => "custom_battleboosts_morale_sprite"
        };
    }
}