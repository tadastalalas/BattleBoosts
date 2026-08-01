using BattleBoosts.Enums;
using BattleBoosts.Handlers;
using BattleBoosts.Logging;
using BattleBoosts.Models;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;

namespace BattleBoosts.Views
{
    internal class BoostSelectorMissionView : MissionBehavior
    {
        private const float RefreshInterval = 0.5f;

        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

        private GauntletLayer? _layer;
        private BoostSelectorVM? _dataSource;
        private MissionScreen? _missionScreen;
        private BattleBoostsMissionBehavior? _behavior;
        private float _refreshTimer;

        public override void OnRemoveBehavior()
        {
            if (_layer != null) _missionScreen?.RemoveLayer(_layer);
            _layer = null;
            _dataSource = null;
            base.OnRemoveBehavior();
        }

        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);
            if (_dataSource == null && !TryInitializeLayer()) return;

            _behavior ??= Mission.GetMissionBehavior<BattleBoostsMissionBehavior>();
            if (_behavior == null) return;

            bool eligible = _behavior.IsMissionEligibleForBoosting();
            _dataSource!.IsVisible = eligible;
            if (!eligible) return;

            Agent? player = BattleBoostsMissionBehavior.GetControlledAgent();

            UpdateSelection();
            UpdateActiveTimer(player);

            _refreshTimer += dt;
            if (_refreshTimer < RefreshInterval) return;
            _refreshTimer = 0f;

            UpdateAvailability(player);
        }

        private void UpdateActiveTimer(Agent? player)
        {
            ActiveBoost? active = player != null ? _behavior!.BoostHandler?.GetOwnActiveBoost(player) : null;

            foreach (var icon in _dataSource!.Icons)
            {
                bool isActive = active != null && icon.Type == active.Type;
                icon.IsActive = isActive;
                if (isActive)
                    icon.SetRemainingSeconds(active!.Timer);
            }
        }

        private bool TryInitializeLayer()
        {
            _missionScreen = MissionState.Current?.Handler as MissionScreen;
            if (_missionScreen == null) return false;

            _dataSource = new BoostSelectorVM();
            _layer = new GauntletLayer("BoostSelectorMissionView", 10);
            _layer.LoadMovie("BoostSelectorMissionView", _dataSource);
            _missionScreen.AddLayer(_layer);
            ModLogger.Write("[BoostSelector] Layer initialized and added to MissionScreen.");
            return true;
        }

        private void UpdateSelection()
        {
            BoostType selected = _behavior!.SelectedBoost;
            foreach (var icon in _dataSource!.Icons)
                icon.IsSelected = icon.Type == selected;
        }

        private void UpdateAvailability(Agent? player)
        {
            BoostHandler? boostHandler = _behavior!.BoostHandler;
            LeaderHandler? leaderHandler = _behavior!.LeaderHandler;

            foreach (var icon in _dataSource!.Icons)
            {
                if (player == null || boostHandler == null || leaderHandler == null)
                {
                    icon.IsAvailable = false;
                    icon.UsesRemainingText = "0";
                    continue;
                }

                int uses = leaderHandler.GetUsesRemaining(player, icon.Type);
                bool ready = leaderHandler.IsBoostReadyForPlayer(player, icon.Type);
                bool hasOwnActiveBoost = boostHandler.GetOwnActiveBoost(player) != null;

                icon.UsesRemainingText = uses.ToString();
                icon.IsAvailable = uses > 0 && ready && !hasOwnActiveBoost;
            }
            
            float refillProgress = player != null && leaderHandler != null ? leaderHandler.GetKillRewardProgress(player) : 0f;
            _dataSource!.SetRefillProgress(refillProgress);
        }
    }
}