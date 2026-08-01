namespace BattleBoosts
{
    internal static class Globals
    {
        public const float AIDecisionIntervalMin = 20f;
        public const float AIDecisionIntervalMax = 60f;

        public const float BoostIconVeryCloseDistance = 2f;
        public const float BoostIconVeryCloseOpacity = 0.10f;
        public const float BoostIconNearDistance = 10f;
        public const float BoostIconFarDistance = 20f;
        public const float BoostIconMaxVisibleDistance = 40f;
        public const float BoostIconOcclusionRayThickness = 0.035f;
        public const int BoostIconOcclusionCheckInterval = 6;
        public const float BoostIconMinScale = 0.5f;
        public static float BoostIconMaxOpacity => MCMSettings.Instance?.BoostIconMaxOpacity ?? 1f;
        public static bool EnableBoostIcons => MCMSettings.Instance?.EnableBoostIcons ?? true;
        public const float CheerEnemyProximityRadius = 5f;
        public const float MinimumMovingFormationSpeed = 0.75f;
        internal static Handlers.BoostHandler? ActiveBoostHandler;
    }
}