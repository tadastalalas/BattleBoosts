using System.Collections.Generic;
using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Missions;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.UI;

// Boost wheel data: one slot per boost plus the centre panel (role, hovered boost details, active boost, kill refill).
internal class BoostRadialVM : ViewModel
{
    // Must match the refill bar width in BoostRadialMissionView.xml.
    private const float RefillBarWidth = 160f;
    private const float PercentScale = 100f;
    private const string WholeFormat = "0";
    private const string OneDecimalFormat = "0.#";

    private readonly List<Agent> _troopScratch = new();
    private MBBindingList<BoostRadialItemVM> _items = new();
    private bool _isVisible;
    private string _roleText = string.Empty;
    private bool _hasHovered;
    private string _hintText = string.Empty;
    private string _hoveredName = string.Empty;
    private string _troopsText = string.Empty;
    private string _strengthText = string.Empty;
    private string _timingText = string.Empty;
    private string _statusText = string.Empty;
    private bool _hasStatus;
    private string _activeText = string.Empty;
    private bool _hasActive;
    private bool _showRefill;
    private string _refillText = string.Empty;
    private float _refillFillWidth;

    public BoostRadialVM()
    {
        for (int i = 0; i < BoostTypes.All.Count; i++)
            _items.Add(new BoostRadialItemVM(BoostTypes.All[i], OnItemSelectionChanged));
        RefreshValues();
    }

    public override void RefreshValues()
    {
        base.RefreshValues();
        HintText = Texts.WheelHint.ToString();
        RefillText = Texts.WheelRefill.ToString();
    }

    public BoostRadialItemVM? SelectedItem
    {
        get
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].IsSelected) return _items[i];
            }

            return null;
        }
    }

    public void ClearSelection()
    {
        for (int i = 0; i < _items.Count; i++)
            _items[i].IsSelected = false;
    }

    public void Refresh(Agent? player, LeaderHandler? leaderHandler, BoostHandler? boostHandler)
    {
        if (player == null || leaderHandler == null || boostHandler == null || !player.IsActive())
        {
            RefreshAsNonLeader();
            return;
        }

        BattleBoostsMissionBehavior.FillLeaderTroops(player, _troopScratch);
        int troopCount = _troopScratch.Count;
        _troopScratch.Clear();

        bool isGeneral = player.IsArmyGeneral();
        Formation? captained = isGeneral ? null : player.GetCaptainedFormation();
        bool isLeader = isGeneral || captained != null;

        if (isGeneral)
            RoleText = Texts.WheelGeneral(troopCount).ToString();
        else if (captained != null)
            RoleText = Texts.WheelCaptain(captained.FormationIndex.GetLocalizedName(), troopCount).ToString();
        else
            RoleText = Texts.WheelNoTroops.ToString();

        if (!leaderHandler.TryGetTraits(player, out TraitProfile traits))
            traits = TraitProfile.Create(player);

        int leadership = player.GetEffectiveLeaderSkillValue(DefaultSkills.Leadership);
        float leadershipFactor = HeroBoostStats.LeadershipFactor(leadership);
        string troopsText = Texts.WheelTroopsAffected((int)MathF.Round(leadershipFactor * PercentScale), (int)(troopCount * leadershipFactor)).ToString();
        string timingText = Texts.WheelTiming(HeroBoostStats.Duration(traits).ToString(WholeFormat), HeroBoostStats.Cooldown(traits).ToString(WholeFormat)).ToString();
        ActiveBoost? ownActive = boostHandler.GetOwnActiveBoost(player);

        for (int i = 0; i < _items.Count; i++)
        {
            BoostRadialItemVM item = _items[i];
            int uses = leaderHandler.GetUsesRemaining(player, item.Type);
            float cooldown = leaderHandler.GetCooldownRemaining(player, item.Type);
            bool ready = cooldown <= 0f;
            bool carried = boostHandler.HasActiveBoostOfType(player, item.Type);

            item.UsesText = uses.ToString();
            item.HasCooldown = !ready;
            item.CooldownText = ready ? string.Empty : MathF.Ceiling(cooldown).ToString();
            item.TroopsText = troopsText;
            item.TimingText = timingText;
            item.StrengthText = BuildStrengthText(item.Type, player, traits, leadership, leadershipFactor);
            item.StatusText = !isLeader ? Texts.OnlyLeadersCanBoost.ToString()
                : ownActive != null ? Texts.WheelOwnBoostActive.ToString()
                : carried ? Texts.TroopsAlreadyCarryBoost.ToString()
                : uses <= 0 ? Texts.WheelNoUses.ToString()
                : !ready ? Texts.WheelReadyIn(MathF.Ceiling(cooldown)).ToString()
                : string.Empty;
            item.IsAvailable = item.StatusText.Length == 0;
        }

        HasActive = ownActive != null;
        ActiveText = ownActive != null ? Texts.WheelActiveBoost(ownActive.Type.GetDisplayName(), MathF.Ceiling(ownActive.Timer)).ToString() : string.Empty;

        ShowRefill = isLeader && ModSettings.EnableKillRewards;
        RefillFillWidth = MathF.Clamp(leaderHandler.GetKillRewardProgress(player), 0f, 1f) * RefillBarWidth;

        RefreshHovered();
    }

    private void RefreshAsNonLeader()
    {
        RoleText = Texts.WheelNoTroops.ToString();
        string status = Texts.OnlyLeadersCanBoost.ToString();
        for (int i = 0; i < _items.Count; i++)
        {
            BoostRadialItemVM item = _items[i];
            item.UsesText = string.Empty;
            item.HasCooldown = false;
            item.CooldownText = string.Empty;
            item.TroopsText = string.Empty;
            item.StrengthText = string.Empty;
            item.TimingText = string.Empty;
            item.StatusText = status;
            item.IsAvailable = false;
        }

        HasActive = false;
        ActiveText = string.Empty;
        ShowRefill = false;
        RefillFillWidth = 0f;
        RefreshHovered();
    }

    private static string BuildStrengthText(BoostType type, Agent player, TraitProfile traits, int leadership, float leadershipFactor)
    {
        switch (type)
        {
            case BoostType.MoraleBoost:
                int charm = player.GetEffectiveLeaderSkillValue(DefaultSkills.Charm);
                return Texts.MoraleGainValue(HeroBoostStats.MoraleGain(leadership, charm, traits).ToString()).ToString();
            case BoostType.HealthRegenerationBoost:
                int medicine = player.GetEffectiveLeaderSkillValue(DefaultSkills.Medicine);
                float amount = HeroBoostStats.HealPerTick(leadership, medicine, traits);
                return Texts.HealValue(amount.ToString(OneDecimalFormat), HeroBoostStats.HealInterval(traits).ToString(OneDecimalFormat)).ToString();
            default:
                float effectiveMaxBonus = HeroBoostStats.EffectiveMaxBonus(type, traits);
                int minPct = (int)MathF.Round(HeroBoostStats.BonusFraction(effectiveMaxBonus, leadershipFactor, 0f) * PercentScale);
                int maxPct = (int)MathF.Round(HeroBoostStats.BonusFraction(effectiveMaxBonus, leadershipFactor, 1f) * PercentScale);
                return Texts.BonusRange(minPct.ToString(), maxPct.ToString()).ToString();
        }
    }

    private void OnItemSelectionChanged(BoostRadialItemVM item) => RefreshHovered();

    private void RefreshHovered()
    {
        BoostRadialItemVM? hovered = SelectedItem;
        HasHovered = hovered != null;
        HoveredName = hovered?.Type.GetDisplayName() ?? string.Empty;
        TroopsText = hovered?.TroopsText ?? string.Empty;
        StrengthText = hovered?.StrengthText ?? string.Empty;
        TimingText = hovered?.TimingText ?? string.Empty;
        StatusText = hovered?.StatusText ?? string.Empty;
        HasStatus = StatusText.Length > 0;
    }

    [DataSourceProperty]
    public MBBindingList<BoostRadialItemVM> Items
    {
        get => _items;
        set
        {
            if (_items != value)
            {
                _items = value;
                OnPropertyChangedWithValue(value, nameof(Items));
            }
        }
    }

    [DataSourceProperty]
    public bool IsVisible
    {
        get => _isVisible;
        set
        {
            if (_isVisible != value)
            {
                _isVisible = value;
                OnPropertyChangedWithValue(value, nameof(IsVisible));
            }
        }
    }

    [DataSourceProperty]
    public string RoleText
    {
        get => _roleText;
        set
        {
            if (_roleText != value)
            {
                _roleText = value;
                OnPropertyChangedWithValue(value, nameof(RoleText));
            }
        }
    }

    [DataSourceProperty]
    public bool HasHovered
    {
        get => _hasHovered;
        set
        {
            if (_hasHovered != value)
            {
                _hasHovered = value;
                OnPropertyChangedWithValue(value, nameof(HasHovered));
            }
        }
    }

    [DataSourceProperty]
    public string HintText
    {
        get => _hintText;
        set
        {
            if (_hintText != value)
            {
                _hintText = value;
                OnPropertyChangedWithValue(value, nameof(HintText));
            }
        }
    }

    [DataSourceProperty]
    public string HoveredName
    {
        get => _hoveredName;
        set
        {
            if (_hoveredName != value)
            {
                _hoveredName = value;
                OnPropertyChangedWithValue(value, nameof(HoveredName));
            }
        }
    }

    [DataSourceProperty]
    public string TroopsText
    {
        get => _troopsText;
        set
        {
            if (_troopsText != value)
            {
                _troopsText = value;
                OnPropertyChangedWithValue(value, nameof(TroopsText));
            }
        }
    }

    [DataSourceProperty]
    public string StrengthText
    {
        get => _strengthText;
        set
        {
            if (_strengthText != value)
            {
                _strengthText = value;
                OnPropertyChangedWithValue(value, nameof(StrengthText));
            }
        }
    }

    [DataSourceProperty]
    public string TimingText
    {
        get => _timingText;
        set
        {
            if (_timingText != value)
            {
                _timingText = value;
                OnPropertyChangedWithValue(value, nameof(TimingText));
            }
        }
    }

    [DataSourceProperty]
    public string StatusText
    {
        get => _statusText;
        set
        {
            if (_statusText != value)
            {
                _statusText = value;
                OnPropertyChangedWithValue(value, nameof(StatusText));
            }
        }
    }

    [DataSourceProperty]
    public bool HasStatus
    {
        get => _hasStatus;
        set
        {
            if (_hasStatus != value)
            {
                _hasStatus = value;
                OnPropertyChangedWithValue(value, nameof(HasStatus));
            }
        }
    }

    [DataSourceProperty]
    public string ActiveText
    {
        get => _activeText;
        set
        {
            if (_activeText != value)
            {
                _activeText = value;
                OnPropertyChangedWithValue(value, nameof(ActiveText));
            }
        }
    }

    [DataSourceProperty]
    public bool HasActive
    {
        get => _hasActive;
        set
        {
            if (_hasActive != value)
            {
                _hasActive = value;
                OnPropertyChangedWithValue(value, nameof(HasActive));
            }
        }
    }

    [DataSourceProperty]
    public bool ShowRefill
    {
        get => _showRefill;
        set
        {
            if (_showRefill != value)
            {
                _showRefill = value;
                OnPropertyChangedWithValue(value, nameof(ShowRefill));
            }
        }
    }

    [DataSourceProperty]
    public string RefillText
    {
        get => _refillText;
        set
        {
            if (_refillText != value)
            {
                _refillText = value;
                OnPropertyChangedWithValue(value, nameof(RefillText));
            }
        }
    }

    [DataSourceProperty]
    public float RefillFillWidth
    {
        get => _refillFillWidth;
        set
        {
            if (_refillFillWidth != value)
            {
                _refillFillWidth = value;
                OnPropertyChangedWithValue(value, nameof(RefillFillWidth));
            }
        }
    }
}
