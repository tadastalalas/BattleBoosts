using System.Collections.Generic;
using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Diagnostics;
using BattleBoosts.UI;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;

namespace BattleBoosts.Missions;

// BB-FEATURE: Icons above boosted troops' heads (red for enemies), fading with distance | gate: setting:EnableBoostIcons
internal class BoostIconsMissionView : MissionBehavior
{
    private const string MovieName = "BoostIconsMissionView";
    private const int LayerLocalOrder = 10;
    private const int MaxIcons = 60;
    private const int MaxIconCreationsPerTick = 8;

    public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

    private GauntletLayer? _layer;
    private BoostIconsVM? _dataSource;
    private BoostHandler? _boostHandler;
    private MissionScreen? _missionScreen;
    private readonly Dictionary<(Agent Agent, BoostType Type), BoostIconTargetVM> _iconsByKey = new();
    private readonly List<(Agent Agent, BoostType Type)> _staleScratch = new();
    private readonly Dictionary<Agent, int> _agentIconCounts = new();
    private readonly Dictionary<Agent, int> _agentAssignedSlots = new();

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

        if (!ModSettings.EnableBoostIcons)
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
        foreach (BoostIconTargetVM icon in _iconsByKey.Values)
            _dataSource?.Icons.Remove(icon);
        _iconsByKey.Clear();
    }

    private bool TryInitializeLayer()
    {
        _missionScreen = MissionState.Current?.Handler as MissionScreen;
        if (_missionScreen == null) return false;

        _dataSource = new BoostIconsVM();
        _layer = new GauntletLayer(MovieName, LayerLocalOrder);
        _layer.LoadMovie(MovieName, _dataSource);
        _missionScreen.AddLayer(_layer);
        BbLog.Debug("[BoostIcons] Layer initialized and added to MissionScreen.");
        return true;
    }

    private void SyncIcons(IReadOnlyDictionary<Agent, Dictionary<BoostType, ActiveBoost>> activeBoosts)
    {
        _staleScratch.Clear();
        foreach ((Agent Agent, BoostType Type) key in _iconsByKey.Keys)
        {
            if (!key.Agent.IsActive() || !activeBoosts.TryGetValue(key.Agent, out Dictionary<BoostType, ActiveBoost> boosts) || !boosts.ContainsKey(key.Type))
                _staleScratch.Add(key);
        }

        for (int i = 0; i < _staleScratch.Count; i++)
        {
            (Agent Agent, BoostType Type) key = _staleScratch[i];
            _dataSource!.Icons.Remove(_iconsByKey[key]);
            _iconsByKey.Remove(key);
        }

        int createdThisTick = 0;

        foreach (KeyValuePair<Agent, Dictionary<BoostType, ActiveBoost>> agentEntry in activeBoosts)
        {
            foreach (KeyValuePair<BoostType, ActiveBoost> boostEntry in agentEntry.Value)
            {
                (Agent Agent, BoostType Type) key = (agentEntry.Key, boostEntry.Key);
                if (_iconsByKey.ContainsKey(key)) continue;
                if (_iconsByKey.Count >= MaxIcons || createdThisTick >= MaxIconCreationsPerTick) return;
                createdThisTick++;

                string sprite = boostEntry.Key.GetIconSprite();
                BoostIconTargetVM icon = new(agentEntry.Key, sprite);
                _iconsByKey[key] = icon;
                _dataSource!.Icons.Add(icon);
                if (BbLog.IsDebugEnabled)
                    BbLog.Debug($"[BoostIcons] Added icon for {agentEntry.Key.Name} | Boost: {boostEntry.Key} | Sprite: {sprite} | Icons.Count now: {_dataSource.Icons.Count}");
            }
        }
    }

    private void UpdateIconPositions()
    {
        _agentIconCounts.Clear();
        foreach ((Agent Agent, BoostType Type) key in _iconsByKey.Keys)
            _agentIconCounts[key.Agent] = _agentIconCounts.TryGetValue(key.Agent, out int count) ? count + 1 : 1;

        _agentAssignedSlots.Clear();
        foreach (KeyValuePair<(Agent Agent, BoostType Type), BoostIconTargetVM> pair in _iconsByKey)
        {
            Agent agent = pair.Key.Agent;
            int totalSlots = _agentIconCounts[agent];
            int slotIndex = _agentAssignedSlots.TryGetValue(agent, out int used) ? used : 0;
            _agentAssignedSlots[agent] = slotIndex + 1;

            pair.Value.UpdateScreenPosition(_missionScreen!.CombatCamera, Mission.Scene, slotIndex, totalSlots);
        }
    }
}