using TaleWorlds.Library;

namespace BattleBoosts.Views
{
    internal class BoostIconsVM : ViewModel
    {
        private MBBindingList<BoostIconTargetVM> _icons = new();

        [DataSourceProperty]
        public MBBindingList<BoostIconTargetVM> Icons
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
    }
}