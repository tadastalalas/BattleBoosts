using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Views
{
    internal class BoostIconTargetVM : ViewModel
    {
        private int _occlusionCheckCounter = MBRandom.RandomInt(Globals.BoostIconOcclusionCheckInterval);
        private bool _isOccluded;
        
        private const float BaseIconSize = 28f;
        private const float SlotGap = 4f;

        public readonly Agent Agent;

        private string _sprite;
        private float _positionX;
        private float _positionY;
        private float _opacity;
        private float _iconSize = BaseIconSize;
        private bool _isVisible;
        private bool _isEnemy;
        private bool _isAlly = true;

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
        public float PositionX
        {
            get => _positionX;
            set
            {
                if (_positionX != value)
                {
                    _positionX = value;
                    OnPropertyChangedWithValue(value, nameof(PositionX));
                }
            }
        }

        [DataSourceProperty]
        public float PositionY
        {
            get => _positionY;
            set
            {
                if (_positionY != value)
                {
                    _positionY = value;
                    OnPropertyChangedWithValue(value, nameof(PositionY));
                }
            }
        }

        [DataSourceProperty]
        public float Opacity
        {
            get => _opacity;
            set
            {
                if (_opacity != value)
                {
                    _opacity = value;
                    OnPropertyChangedWithValue(value, nameof(Opacity));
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
        public bool IsEnemy
        {
            get => _isEnemy;
            set
            {
                if (_isEnemy != value)
                {
                    _isEnemy = value;
                    OnPropertyChangedWithValue(value, nameof(IsEnemy));
                    IsAlly = !value;
                }
            }
        }

        [DataSourceProperty]
        public bool IsAlly
        {
            get => _isAlly;
            set
            {
                if (_isAlly != value)
                {
                    _isAlly = value;
                    OnPropertyChangedWithValue(value, nameof(IsAlly));
                }
            }
        }

        public BoostIconTargetVM(Agent agent, string sprite)
        {
            Agent = agent;
            _sprite = sprite;
        }

        public void UpdateScreenPosition(Camera camera, Scene scene, int slotIndex, int totalSlots)
        {
            if (!Agent.IsActive())
            {
                IsVisible = false;
                return;
            }

            Vec3 position = Agent.GetEyeGlobalPosition();
            position.z += 0.5f;

            float x = 0f, y = 0f, w = 0f;
            MBWindowManager.WorldToScreen(camera, position, ref x, ref y, ref w);

            bool onScreen = w > 0f && x > 0f && y > 0f && x < Screen.RealScreenResolutionWidth && y < Screen.RealScreenResolutionHeight;
            if (!onScreen)
            {
                IsVisible = false;
                return;
            }

            float distance = camera.Position.Distance(Agent.Position);
            float opacity = CalculateOpacity(distance);
            if (opacity <= 0f)
            {
                IsVisible = false;
                return;
            }

            _occlusionCheckCounter++;
            if (_occlusionCheckCounter >= Globals.BoostIconOcclusionCheckInterval)
            {
                _occlusionCheckCounter = 0;
                _isOccluded = scene.RayCastForClosestEntityOrTerrain(camera.Position, position, out float _, Globals.BoostIconOcclusionRayThickness);
            }
            if (_isOccluded)
            {
                IsVisible = false;
                return;
            }

            IconSize = BaseIconSize * CalculateIconScale(distance);

            Team? attackerTeam = Agent.Team;
            Team? mainTeam = Agent.Main?.Team;
            IsEnemy = attackerTeam != null && mainTeam != null && attackerTeam.IsEnemyOf(mainTeam);

            float slotOffset = ComputeSlotOffset(slotIndex, totalSlots, IconSize);

            IsVisible = true;
            PositionX = x - IconSize / 2f + slotOffset;
            PositionY = y - IconSize / 2f;
            Opacity = opacity;
        }

        private static float ComputeSlotOffset(int slotIndex, int totalSlots, float iconSize)
        {
            if (totalSlots <= 1) return 0f;

            float halfSpacing = iconSize / 2f + SlotGap / 2f;
            return slotIndex == 0 ? -halfSpacing : halfSpacing;
        }

        private static float CalculateOpacity(float distance)
        {
            float maxOpacity = Globals.BoostIconMaxOpacity;
            if (distance <= Globals.BoostIconVeryCloseDistance) return Globals.BoostIconVeryCloseOpacity;
            if (distance < Globals.BoostIconNearDistance) return MathF.Lerp(Globals.BoostIconVeryCloseOpacity, maxOpacity, (distance - Globals.BoostIconVeryCloseDistance) / (Globals.BoostIconNearDistance - Globals.BoostIconVeryCloseDistance));
            if (distance <= Globals.BoostIconFarDistance) return maxOpacity;
            if (distance < Globals.BoostIconMaxVisibleDistance) return MathF.Lerp(maxOpacity, 0f, (distance - Globals.BoostIconFarDistance) / (Globals.BoostIconMaxVisibleDistance - Globals.BoostIconFarDistance));
            return 0f;
        }

        private static float CalculateIconScale(float distance)
        {
            if (distance <= Globals.BoostIconFarDistance) return 1f;
            if (distance < Globals.BoostIconMaxVisibleDistance) return MathF.Lerp(1f, Globals.BoostIconMinScale, (distance - Globals.BoostIconFarDistance) / (Globals.BoostIconMaxVisibleDistance - Globals.BoostIconFarDistance));
            return Globals.BoostIconMinScale;
        }
    }
}