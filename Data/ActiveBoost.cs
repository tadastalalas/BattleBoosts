using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Data;

// One boost on one agent: its timer and the stats it replaced, so they can be restored when it ends.
internal class ActiveBoost
{
    public float Timer { get; set; }
    public Agent Leader { get; }
    public BoostType Type { get; }

    public float OriginalArmorHead;
    public float OriginalArmorTorso;
    public float OriginalArmorArms;
    public float OriginalArmorLegs;
    public float OriginalMountArmorTorso;

    public float OriginalSwingSpeed;
    public float OriginalThrustOrRangedReadySpeed;
    public float OriginalReloadSpeed;
    public float OriginalDamageMultiplierBonus;
    public float HealthRegenTimer;
    public float HealthRegenInterval;

    public float OriginalMountSpeed;
    public float OriginalFootMaxSpeed;
    public Agent? BoostedMount;
    public float Multiplier = 1f;
    public TraitProfile Traits = TraitProfile.Neutral;

    public ActiveBoost(Agent leader, BoostType type, float duration)
    {
        Leader = leader;
        Type = type;
        Timer = duration;
    }
}