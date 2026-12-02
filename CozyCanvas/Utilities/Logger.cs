using BepInEx.Logging;

namespace CozyCanvas.Utilities
{
    internal static class Logger
    {
        private static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("CozyCanvas");

        public static void LogWarning(object message) => Log.LogWarning(message);
        public static void LogError(object message) => Log.LogError(message);
    }
}
