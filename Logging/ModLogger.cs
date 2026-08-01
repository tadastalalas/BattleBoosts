using System;
using System.IO;
using System.Reflection;
using MCM.Abstractions.Base.Global;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Logging
{
    internal static class ModLogger
    {
        private static StreamWriter? _writer;
        private static readonly object Lock = new object();
        private static MCMSettings Settings => AttributeGlobalSettings<MCMSettings>.Instance ?? new MCMSettings();

        public static bool ShouldLog(Agent leader) =>
            Settings.LoggingEnabled && (!Settings.LogForPlayerOnly || leader == Agent.Main);

        public static void Open()
        {
            if (!Settings.LoggingEnabled)
            {
                _writer = null;
                return;
            }

            try
            {
                string logsDir = GetLogsDirectory();
                Directory.CreateDirectory(logsDir);

                string fileName = $"battleboosts_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.log";
                string filePath = Path.Combine(logsDir, fileName);

                _writer = new StreamWriter(filePath, append: false) { AutoFlush = true };
                Write($"=== Battle Boosts — session started {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
            }
            catch (Exception e)
            {
                _writer = null;
                TaleWorlds.Library.InformationManager.DisplayMessage(
                    new TaleWorlds.Library.InformationMessage($"[Battle Boosts] Could not open log file: {e.Message}", TaleWorlds.Library.Colors.Red));
            }
        }

        public static void Write(string message)
        {
            if (!Settings.LoggingEnabled)
                return;

            if (_writer == null)
                Open();

            if (_writer == null)
                return;

            lock (Lock)
            {
                try { _writer.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}"); }
                catch { }
            }
        }

        public static void Close()
        {
            lock (Lock)
            {
                try
                {
                    _writer?.WriteLine($"[{DateTime.Now:HH:mm:ss}] === session ended ===");
                    _writer?.Close();
                }
                catch { }
                finally { _writer = null; }
            }
        }

        private static string GetLogsDirectory()
        {
            string dllPath = Assembly.GetExecutingAssembly().Location;
            string moduleRoot = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(dllPath)!, "..", ".."));
            return Path.Combine(moduleRoot, "logs");
        }
    }
}