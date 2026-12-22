using System;
using BattleBoosts.Data;
using TaleWorlds.Library;

namespace BattleBoosts.UI;

// One boost slot on the boost wheel. IsSelected is written by the wheel widget (two-way binding).
internal class BoostRadialItemVM : ViewModel
{
    private const float AvailableOpacity = 0.85f;
    private const float SelectedOpacity = 1f;
    private const float UnavailableOpacity = 0.3f;
    private const float SelectedUnavailableOpacity = 0.5f;

    public readonly BoostType Type;

    private readonly Action<BoostRadialItemVM> _onSelectionChanged;
    private string _sprite;
    private bool _isSelected;
    private bool _isAvailable;
    private float _iconOpacity = UnavailableOpacity;
    private string _usesText = string.Empty;
    private string _cooldownText = string.Empty;
    private bool _hasCooldown;

    public BoostRadialItemVM(BoostType type, Action<BoostRadialItemVM> onSelectionChanged)
    {
        Type = type;
        _onSelectionChanged = onSelectionChanged;
        _sprite = type.GetIconSprite();
    }

    // Shown in the wheel centre while this slot is hovered.
    public string TroopsText { get; set; } = string.Empty;

    public string StrengthText { get; set; } = string.Empty;

    public string TimingText { get; set; } = string.Empty;

    public string StatusText { get; set; } = string.Empty;

    [DataSourceProperty]
    public string Sprite
    {
        get => _sprite;
        set
        {
            if (_sprite != value)
            {
                _sprite = value;
                OnPropertyChangedWithValue(value, nameof(Sprite));
            }
        }
    }

    [DataSourceProperty]
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                OnPropertyChangedWithValue(value, nameof(IsSelected));
                RecomputeOpacity();
                _onSelectionChanged(this);
            }
        }
    }

    [DataSourceProperty]
    public bool IsAvailable
    {
        get => _isAvailable;
        set
        {
            if (_isAvailable != value)
            {
                _isAvailable = value;
                OnPropertyChangedWithValue(value, nameof(IsAvailable));
                RecomputeOpacity();
            }
        }
    }

    [DataSourceProperty]
    public float IconOpacity
    {
        get => _iconOpacity;
        set
        {
            if (_iconOpacity != value)
            {
                _iconOpacity = value;
                OnPropertyChangedWithValue(value, nameof(IconOpacity));
            }
        }
    }

    [DataSourceProperty]
    public string UsesText
    {
        get => _usesText;
        set
        {
            if (_usesText != value)
            {
                _usesText = value;
                OnPropertyChangedWithValue(value, nameof(UsesText));
            }
        }
    }

    [DataSourceProperty]
    public string CooldownText
    {
        get => _cooldownText;
        set
        {
            if (_cooldownText != value)
            {
                _cooldownText = value;
                OnPropertyChangedWithValue(value, nameof(CooldownText));
            }
        }
    }

    [DataSourceProperty]
    public bool HasCooldown
    {
        get => _hasCooldown;
        set
        {
            if (_hasCooldown != value)
            {
                _hasCooldown = value;
                OnPropertyChangedWithValue(value, nameof(HasCooldown));
            }
        }
    }

    private void RecomputeOpacity()
    {
        if (_isAvailable)
            IconOpacity = _isSelected ? SelectedOpacity : AvailableOpacity;
        else
            IconOpacity = _isSelected ? SelectedUnavailableOpacity : UnavailableOpacity;
    }
}
