using BattleBoosts.Enums;
using TaleWorlds.Library;

namespace BattleBoosts.Views
{
    internal class BoostSelectorVM : ViewModel
    {
        private MBBindingList<BoostSelectorItemVM> _icons = new();
        private bool _isVisible;

        private const float ItemWidth = 42f;
        private const float ItemSpacing = 16f;
        private float _refillBarWidth;
        private float _refillFillWidth;

        public BoostSelectorVM()
        {
            foreach (var type in BoostTypes.All)
                Icons.Add(new BoostSelectorItemVM(type));

            _refillBarWidth = Icons.Count * ItemWidth + Icons.Count * ItemSpacing;
        }

        [DataSourceProperty]
        public MBBindingList<BoostSelectorItemVM> Icons
        {
            get => _icons;
            set
            {
                if (_icons != value)
                {
                    _icons = value;
                    OnPropertyChangedWithValue(value, nameof(Icons));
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
        public float RefillBarWidth
        {
            get => _refillBarWidth;
            set { if (_refillBarWidth != value) { _refillBarWidth = value; OnPropertyChangedWithValue(value, nameof(RefillBarWidth)); } }
        }

        [DataSourceProperty]
        public float RefillFillWidth
        {
            get => _refillFillWidth;
            set { if (_refillFillWidth != value) { _refillFillWidth = value; OnPropertyChangedWithValue(value, nameof(RefillFillWidth)); } }
        }

        public void SetRefillProgress(float progress) => RefillFillWidth = MathF.Clamp(progress, 0f, 1f) * _refillBarWidth;
    }
}