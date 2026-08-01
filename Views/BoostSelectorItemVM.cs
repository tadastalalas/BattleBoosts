using BattleBoosts.Enums;
using TaleWorlds.Library;

namespace BattleBoosts.Views
{
    internal class BoostSelectorItemVM : ViewModel
    {
        private const float NormalIconSize = 32f;
        private const float SelectedIconSize = 38f;

        private const float FullOpacity = 1f;
        private const float AvailableNotSelectedOpacity = 0.75f;
        private const float UnavailableOpacity = 0.4f;

        public readonly BoostType Type;

        private string _sprite;
        private bool _isSelected;
        private bool _isAvailable;
        private bool _isUnavailable = true;
        private bool _isActive;
        private float _iconSize = NormalIconSize;
        private float _iconOpacity = UnavailableOpacity;
        private string _usesRemainingText = "0";
        private string _timerText = string.Empty;
        private int _lastShownSeconds = -1;

        public BoostSelectorItemVM(BoostType type)
        {
            Type = type;
            _sprite = type.GetIconSprite();
        }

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
                    IconSize = value ? SelectedIconSize : NormalIconSize;
                    RecomputeOpacity();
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
                    IsUnavailable = !value;
                    RecomputeOpacity();
                }
            }
        }

        [DataSourceProperty]
        public bool IsUnavailable
        {
            get => _isUnavailable;
            set
            {
                if (_isUnavailable != value)
                {
                    _isUnavailable = value;
                    OnPropertyChangedWithValue(value, nameof(IsUnavailable));
                }
            }
        }

        [DataSourceProperty]
        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                    OnPropertyChangedWithValue(value, nameof(IsActive));
                    RecomputeOpacity();
                    if (!value)
                    {
                        _lastShownSeconds = -1;
                        TimerText = string.Empty;
                    }
                }
            }
        }

        [DataSourceProperty]
        public float IconSize
        {
            get => _iconSize;
            set
            {
                if (_iconSize != value)
                {
                    _iconSize = value;
                    OnPropertyChangedWithValue(value, nameof(IconSize));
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
        public string UsesRemainingText
        {
            get => _usesRemainingText;
            set
            {
                if (_usesRemainingText != value)
                {
                    _usesRemainingText = value;
                    OnPropertyChangedWithValue(value, nameof(UsesRemainingText));
                }
            }
        }

        [DataSourceProperty]
        public string TimerText
        {
            get => _timerText;
            set
            {
                if (_timerText != value)
                {
                    _timerText = value;
                    OnPropertyChangedWithValue(value, nameof(TimerText));
                }
            }
        }

        public void SetRemainingSeconds(float seconds)
        {
            int rounded = MathF.Ceiling(seconds > 0f ? seconds : 0f);
            if (rounded == _lastShownSeconds) return;
            _lastShownSeconds = rounded;
            TimerText = rounded.ToString();
        }

        private void RecomputeOpacity()
        {
            if (_isActive) { IconOpacity = FullOpacity; return; }
            if (!_isAvailable) { IconOpacity = UnavailableOpacity; return; }
            IconOpacity = _isSelected ? FullOpacity : AvailableNotSelectedOpacity;
        }
    }
}