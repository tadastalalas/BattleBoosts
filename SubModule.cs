using Bannerlord.UIExtenderEx;
using BattleBoosts.Compat;
using BattleBoosts.Core;
using BattleBoosts.Diagnostics;
using BattleBoosts.Missions;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts;

public class SubModule : MBSubModuleBase
{
    private UIExtender? _extender;
    private Harmony? _harmony;

    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        _extender = UIExtender.Create(ModInfo.UIExtenderId);
        _extender.Register(typeof(SubModule).Assembly);
        _extender.Enable();
    }

    // PatchAll runs here, once: every module is loaded, so the optional-mod compat patches find their targets.
    protected override void OnBeforeInitialModuleScreenSetAsRoot()
    {
        base.OnBeforeInitialModuleScreenSetAsRoot();
        if (_harmony != null) return;

        _harmony = new Harmony(ModInfo.HarmonyId);
        // Settings are otherwise read on game start; read here so the compat lines below reach the log.
        ModSettings.Reload();
        // Assembly passed explicitly: the no-argument PatchAll() takes it from the call stack, which under the
        // module loader can be the loader's assembly, so no patch would be applied.
        _harmony.PatchAll(typeof(SubModule).Assembly);
        RBMCompat.TryApply(_harmony);
        RCMCompat.TryApply(_harmony);
        BbLog.Debug("Patches applied.");
    }

    // Campaign and custom battle.
    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        ModSettings.Reload();
    }

    public override void OnMissionBehaviorInitialize(Mission mission)
    {
        base.OnMissionBehaviorInitialize(mission);
        mission.AddMissionBehavior(new BattleBoostsMissionBehavior());
        mission.AddMissionBehavior(new BoostIconsMissionView());
    }

    protected override void OnSubModuleUnloaded()
    {
        base.OnSubModuleUnloaded();
        _harmony?.UnpatchAll(ModInfo.HarmonyId);
        _harmony = null;
    }
}