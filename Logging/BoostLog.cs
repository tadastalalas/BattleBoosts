using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Logging
{
    internal static class BoostLog
    {
        public static void Write(Agent agent, string message)
        {
            var settings = MCMSettings.Instance ?? new MCMSettings();
            if (!settings.LoggingEnabled) return;
            if (settings.LogForPlayerOnly && agent != Agent.Main) return;

            var color = agent == Agent.Main ? new Color(1f, 0.92f, 0.016f) : new Color(0f, 0.8f, 0.9f);
            var line = $"[Battle Boosts] {agent.Name}: {message}";
            InformationManager.DisplayMessage(new InformationMessage(line, color));
            ModLogger.Write(line);
        }
    }
}