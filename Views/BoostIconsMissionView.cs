using System.Collections.Generic;
using BattleBoosts.Models;
using BattleBoosts.Enums;
using BattleBoosts.Handlers;
using BattleBoosts.Logging;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;

namespace BattleBoosts.Views
{
    internal class BoostIconsMissionView : MissionBehavior
    {
        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

        private GauntletLayer? _layer;
        private BoostIconsVM? _dataSource;
        private BoostHandler? _boostHandler;
        private MissionScreen? _missionScreen;
        private readonly Dictionary<(Agent Agent, BoostType Type), BoostIconTargetVM> _iconsByKey = new();
        private readonly List<(Agent Agent, BoostType Type)> _staleScratch = new();
        private readonly Dictionary<Agent, int> _agentIconCounts = new();
        private readonly Dictionary<Agent, int> _agentAssignedSlots = new();
        private const int MaxIcons = 60;
        private const int MaxIconCreationsPerTick = 8;

        public override void OnRemoveBehavior()
        {
            if (_layer != null) _missionScreen?.RemoveLayer(_layer);
            _layer = null;
            _dataSource = null;
            _iconsByKey.Clear();
            base.OnRemoveBehavior();
        }

        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);

            if (!Globals.EnableBoostIcons)
            {
                ClearAllIcons();
                return;
            }

            if (_dataSource == null && !TryInitializeLayer()) return;

            _boostHandler ??= Mission.GetMissionBehavior<BattleBoostsMissionBehavior>()?.BoostHandler;
            if (_boostHandler == null) return;

            SyncIcons(_boostHandler.ActiveBoosts);
            UpdateIconPositions();
        }

        private void ClearAllIcons()
        {
            if (_iconsByKey.Count == 0) return;
            foreach (var icon in _iconsByKey.Values)
                _dataSource?.Icons.Remove(icon);
            _iconsByKey.Clear();
        }

        private bool TryInitializeLayer()
        {
            _missionScreen = MissionState.Current?.Handler as MissionScreen;
            if (_missionScreen == null) return false;

            _dataSource = new BoostIconsVM();
            _layer = new GauntletLayer("BoostIconsMissionView", 10);
            _layer.LoadMovie("BoostIconsMissionView", _dataSource);
            _missionScreen.AddLayer(_layer);
            if (MCMSettings.Instance?.LoggingEnabled ?? false)
                ModLogger.Write("[BoostIcons] Layer initialized and added to MissionScreen.");
            return true;
        }

        private void SyncIcons(IReadOnlyDictionary<Agent, Dictionary<BoostType, ActiveBoost>> activeBoosts)
        {
            _staleScratch.Clear();
            foreach (var key in _iconsByKey.Keys)
            {
                if (!key.Agent.IsActive() || !activeBoosts.TryGetValue(key.Agent, out var boosts) || !boosts.ContainsKey(key.Type))
                    _staleScratch.Add(key);
            }

            foreach (var key in _staleScratch)
            {
                _dataSource!.Icons.Remove(_iconsByKey[key]);
                _iconsByKey.Remove(key);
            }

            foreach (var agentEntry in activeBoosts)
            {
                int createdThisTick = 0;
                foreach (var boostEntry in agentEntry.Value)
                {
                    var key = (agentEntry.Key, boostEntry.Key);
                    if (_iconsByKey.ContainsKey(key)) continue;
                    if (_iconsByKey.Count >= MaxIcons || createdThisTick >= MaxIconCreationsPerTick) return;
                    createdThisTick++;

                    string sprite = boostEntry.Key.GetIconSprite();
                    BoostIconTargetVM icon = new(agentEntry.Key, sprite);
                    _iconsByKey[key] = icon;
                    _dataSource!.Icons.Add(icon);
                    if (MCMSettings.Instance?.LoggingEnabled ?? false)
                        ModLogger.Write($"[BoostIcons] Added icon for {agentEntry.Key.Name} | Boost: {boostEntry.Key} | Sprite: {sprite} | Icons.Count now: {_dataSource.Icons.Count}");
                }
            }
        }

        private void UpdateIconPositions()
        {
            _agentIconCounts.Clear();
            foreach (var key in _iconsByKey.Keys)
                _agentIconCounts[key.Agent] = _agentIconCounts.TryGetValue(key.Agent, out int count) ? count + 1 : 1;

            _agentAssignedSlots.Clear();
            foreach (var pair in _iconsByKey)
            {
                Agent agent = pair.Key.Agent;
                int totalSlots = _agentIconCounts[agent];
                int slotIndex = _agentAssignedSlots.TryGetValue(agent, out int used) ? used : 0;
                _agentAssignedSlots[agent] = slotIndex + 1;

                pair.Value.UpdateScreenPosition(_missionScreen!.CombatCamera, Mission.Scene, slotIndex, totalSlots);
            }
        }
    }
}