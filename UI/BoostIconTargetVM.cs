using BattleBoosts.Core;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.UI;

internal class BoostIconTargetVM : ViewModel
{
    private const float BaseIconSize = 28f;
    private const float SlotGap = 4f;
    private const float IconHeightAboveEyes = 0.5f;

    // Opacity and size by distance from the camera (metres).
    private const float VeryCloseDistance = 2f;
    private const float VeryCloseOpacity = 0.10f;
    private const float NearDistance = 10f;
    private const float FarDistance = 20f;
    private const float MaxVisibleDistance = 40f;
    private const float MinScale = 0.5f;

    // Line-of-sight check: every n-th frame, with a thin ray.
    private const int OcclusionCheckInterval = 6;
    private const float OcclusionRayThickness = 0.035f;

    public readonly Agent Agent;

    private int _occlusionCheckCounter = MBRandom.RandomInt(OcclusionCheckInterval);
    private bool _isOccluded;
    private string _sprite;
    private float _positionX;
    private float _positionY;
    private float _opacity;
    private float _iconSize = BaseIconSize;
    private bool _isVisible;
    private bool _isEnemy;
    private bool _isAlly = true;

    public BoostIconTargetVM(Agent agent, string sprite)
    {
        Agent = agent;
        _sprite = sprite;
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

    public void UpdateScreenPosition(Camera camera, Scene scene, int slotIndex, int totalSlots)
    {
        if (!Agent.IsActive())
        {
            IsVisible = false;
            return;
        }

        Vec3 position = Agent.GetEyeGlobalPosition();
        position.z += IconHeightAboveEyes;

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
        if (_occlusionCheckCounter >= OcclusionCheckInterval)
        {
            _occlusionCheckCounter = 0;
            _isOccluded = scene.RayCastForClosestEntityOrTerrain(camera.Position, position, out float _, OcclusionRayThickness);
        }

        if (_isOccluded)
        {
            IsVisible = false;
            return;
        }

        IconSize = BaseIconSize * CalculateIconScale(distance);

        Team? attackerTeam = Agent.Team;
        Team? mainTeam = Mission.Current?.PlayerTeam;
        IsEnemy = attackerTeam != null && mainTeam != null && attackerTeam.IsEnemyOf(mainTeam);

        float slotOffset = ComputeSlotOffset(slotIndex, totalSlots, IconSize);

        IsVisible = true;
        PositionX = x - IconSize / 2f + slotOffset;
        PositionY = y - IconSize / 2f;
        Opacity = opacity;
    }

    private static float ComputeSlotOffset(int slotIndex, int totalSlots, float iconSize) => (slotIndex - (totalSlots - 1) / 2f) * (iconSize + SlotGap);

    private static float CalculateOpacity(float distance)
    {
        float maxOpacity = ModSettings.BoostIconMaxOpacity;
        if (distance <= VeryCloseDistance) return VeryCloseOpacity;
        if (distance < NearDistance) return MathF.Lerp(VeryCloseOpacity, maxOpacity, (distance - VeryCloseDistance) / (NearDistance - VeryCloseDistance));
        if (distance <= FarDistance) return maxOpacity;
        if (distance < MaxVisibleDistance) return MathF.Lerp(maxOpacity, 0f, (distance - FarDistance) / (MaxVisibleDistance - FarDistance));
        return 0f;
    }

    private static float CalculateIconScale(float distance)
    {
        if (distance <= FarDistance) return 1f;
        if (distance < MaxVisibleDistance) return MathF.Lerp(1f, MinScale, (distance - FarDistance) / (MaxVisibleDistance - FarDistance));
        return MinScale;
    }
}