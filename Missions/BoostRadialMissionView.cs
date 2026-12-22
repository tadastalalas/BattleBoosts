using BattleBoosts.Core;
using BattleBoosts.Diagnostics;
using BattleBoosts.UI;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.ViewModelCollection;
using MathF = TaleWorlds.Library.MathF;
using RawInput = TaleWorlds.InputSystem.Input;

namespace BattleBoosts.Missions;

// BB-FEATURE: Boost wheel: hold the Boost Wheel Key (or controller button), point at a boost, release to use it | gate: setting:EnableThisModification | Wrapper: MissionView radial menu, same open/close rules as vanilla's cheer wheel
// [DefaultView]: the game creates it with the mission screen. Added in SubModule.OnMissionBehaviorInitialize, its MissionScreen stays null.
[DefaultView]
internal class BoostRadialMissionView : MissionView
{
    private const string MovieName = "BoostRadialMissionView";
    private const float RefreshInterval = 0.5f;
    private const float FadeInDuration = 0.15f;

    private GauntletLayer? _layer;
    private BoostRadialVM? _dataSource;
    private BattleBoostsMissionBehavior? _behavior;
    private bool _isOpen;
    private bool _isPhotoMode;
    private float _fade;
    private float _refreshTimer;

    public override void OnMissionScreenInitialize()
    {
        base.OnMissionScreenInitialize();
        _dataSource = new BoostRadialVM();
        _layer = new GauntletLayer(MovieName, ViewOrderPriority);
        _layer.LoadMovie(MovieName, _dataSource);
        MissionScreen.AddLayer(_layer);
        Mission.OnMainAgentChanged += OnMainAgentChanged;
    }

    public override void OnMissionScreenFinalize()
    {
        Close(false);
        Mission.OnMainAgentChanged -= OnMainAgentChanged;
        if (_layer != null) MissionScreen.RemoveLayer(_layer);
        _layer = null;
        _dataSource?.OnFinalize();
        _dataSource = null;
        base.OnMissionScreenFinalize();
    }

    public override void OnMissionScreenTick(float dt)
    {
        base.OnMissionScreenTick(dt);
        if (_dataSource == null) return;

        _behavior ??= Mission.GetMissionBehavior<BattleBoostsMissionBehavior>();
        bool canUse = _behavior != null && _behavior.IsMissionEligibleForBoosting() && IsMainAgentAvailable()
                      && Mission.Mode != MissionMode.Deployment && !MissionScreen.IsPhotoModeEnabled
                      && (!MissionScreen.IsRadialMenuActive || _isOpen);

        if (canUse)
            TickControls();
        else if (_isOpen)
            Close(false);

        if (_isOpen)
        {
            _refreshTimer += dt;
            if (_refreshTimer >= RefreshInterval)
                Refresh();
        }

        TickFade(dt);
    }

    private void TickControls()
    {
        bool held = IsWheelKeyDown();
        if (!_isOpen && held && !IsDisplayingADialog())
            Open();
        else if (_isOpen && !held)
            Close(true);
    }

    private void Open()
    {
        _isOpen = true;
        _dataSource!.ClearSelection();
        Refresh();
        MissionScreen.RegisterRadialMenuObject(this);
        if (BbLog.IsDebugEnabled)
            BbLog.Debug("[BoostWheel] Opened.");
    }

    private void Close(bool applySelection)
    {
        if (!_isOpen) return;
        _isOpen = false;
        MissionScreen?.UnregisterRadialMenuObject(this);
        if (_dataSource == null) return;

        BoostRadialItemVM? selected = _dataSource.SelectedItem;
        _dataSource.ClearSelection();
        // Hide at once (fade in only): the selector keeps the old mouse direction until it is hidden.
        _fade = 0f;

        if (BbLog.IsDebugEnabled)
            BbLog.Debug($"[BoostWheel] Closed. Apply: {applySelection} | Selected: {(selected != null ? selected.Type.ToString() : "none")}");

        if (applySelection && selected != null)
            _behavior?.LeaderHandler?.OnPlayerCheer(BattleBoostsMissionBehavior.GetControlledAgent(), selected.Type);
    }

    private void Refresh()
    {
        _refreshTimer = 0f;
        _dataSource!.Refresh(BattleBoostsMissionBehavior.GetControlledAgent(), _behavior?.LeaderHandler, _behavior?.BoostHandler);
    }

    private void TickFade(float dt)
    {
        _fade = _isOpen ? MathF.Min(_fade + dt / FadeInDuration, 1f) : 0f;
        _dataSource!.IsVisible = _fade > 0f;
        if (_layer?.UIContext != null)
            _layer.UIContext.ContextAlpha = _isPhotoMode ? 0f : _fade;
    }

    private static bool IsWheelKeyDown() =>
        RawInput.IsKeyDown(ModSettings.CheerKey) || RawInput.IsKeyDown(ModSettings.CheerControllerKey);

    private bool IsDisplayingADialog() =>
        ((IMissionScreen)MissionScreen).GetDisplayDialog() || MissionScreen.IsRadialMenuActive || Mission.IsOrderMenuOpen;

    private static bool IsMainAgentAvailable()
    {
        Agent? main = Agent.Main;
        return main != null && main.IsActive() && !main.IsUsingGameObject && !main.IsInWater();
    }

    private void OnMainAgentChanged(Agent oldAgent)
    {
        if (Mission.MainAgent == null)
            Close(false);
    }

    public override void OnPhotoModeActivated()
    {
        base.OnPhotoModeActivated();
        _isPhotoMode = true;
    }

    public override void OnPhotoModeDeactivated()
    {
        base.OnPhotoModeDeactivated();
        _isPhotoMode = false;
    }
}
