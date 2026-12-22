using System.Collections.Generic;
using BattleBoosts.Core;

namespace BattleBoosts.Data;

internal static class BoostTypes
{
    // Boost wheel order: first at the top, then clockwise.
    public static readonly IReadOnlyList<BoostType> All =
    [
        BoostType.AttackDamageBoost, BoostType.AttackSpeedBoost,
        BoostType.DefenceBoost, BoostType.MovementSpeedBoost,
        BoostType.MoraleBoost, BoostType.HealthRegenerationBoost
    ];

    public static string GetDisplayName(this BoostType type) => type switch
    {
        BoostType.AttackDamageBoost       => Texts.AttackDamage.ToString(),
        BoostType.AttackSpeedBoost        => Texts.AttackSpeed.ToString(),
        BoostType.DefenceBoost            => Texts.Defence.ToString(),
        BoostType.MovementSpeedBoost      => Texts.MovementSpeed.ToString(),
        BoostType.MoraleBoost             => Texts.Morale.ToString(),
        BoostType.HealthRegenerationBoost => Texts.HealthRegeneration.ToString(),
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