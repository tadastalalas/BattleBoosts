using HarmonyLib;
using BattleBoosts.Logging;
using BattleBoosts.Patches;
using BattleBoosts.Views;
using TaleWorlds.MountAndBlade;
using Bannerlord.UIExtenderEx;

namespace BattleBoosts
{
    public class SubModule : MBSubModuleBase
    {
        private const string HarmonyId = "BattleBoosts";
        private readonly UIExtender _extender = new("BattleBoosts");

        private Harmony? _harmony;
        private bool _patched;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            ModLogger.Open();
            _extender.Register(typeof(SubModule).Assembly);
            _extender.Enable();
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();

            if (_patched)
                return;

            _harmony = new Harmony(HarmonyId);
            AgentPropertiesRefreshPatch.ApplyPatches(_harmony);
            RBMCompatibility.ApplyPatches(_harmony);
            RCMCompatibility.ApplyPatches(_harmony);
            _patched = true;
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            mission.AddMissionBehavior(new BattleBoostsMissionBehavior());
            mission.AddMissionBehavior(new BoostIconsMissionView());
            mission.AddMissionBehavior(new BoostSelectorMissionView());
        }

        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();

            if (_patched)
            {
                _harmony?.UnpatchAll(HarmonyId);
                _harmony = null;
                _patched = false;
            }

            ModLogger.Close();
        }
    }
}