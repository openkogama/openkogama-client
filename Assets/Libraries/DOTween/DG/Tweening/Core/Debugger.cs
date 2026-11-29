using System;
using System.Reflection;
using System.Runtime.InteropServices;
using DG.Tweening;

namespace DG.Tweening.Core
{
    public static class Debugger
    {
        private static int _logPriority;

        public static int logPriority { get => default; }

        internal static class Sequence
        {
            public static void LogAddToNullSequence() { }
            public static void LogAddToInactiveSequence() { }
            public static void LogAddToLockedSequence() { }
            public static void LogAddNullTween() { }
            public static void LogAddInactiveTween(Tween t) { }
            public static void LogAddAlreadySequencedTween(Tween t) { }
        }

        public static void Log(object message) { }
        public static void LogWarning(object message, Tween t = null) { }
        public static void LogError(object message, Tween t = null) { }
        public static void LogSafeModeCapturedError(object message, Tween t = null) { }
        public static void LogReport(object message) { }
        public static void LogSafeModeReport(object message) { }
        public static void LogInvalidTween(Tween t) { }
        public static void LogNestedTween(Tween t) { }
        public static void LogNullTween(Tween t) { }
        public static void LogMissingMaterialProperty(string propertyName) { }
        public static void LogMissingMaterialProperty(int propertyId) { }
        public static void LogRemoveActiveTweenError(string errorInfo, Tween t) { }
        public static void LogAddActiveTweenError(string errorInfo, Tween t) { }
        public static void SetLogPriority(LogBehaviour logBehaviour) { }
        public static bool ShouldLogSafeModeCapturedError() { return default; }
        private static string GetDebugDataMessage(Tween t) { return default; }
        private static void AddDebugDataToMessage(ref string message, Tween t) { }
    }
}
