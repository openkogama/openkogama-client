using System;
using System.Collections.Generic;
using UnityEngine;

public class DebugLogHandler : MonoBehaviour
{
    private const int maxErrorBeforeReport = 50;
    private const int sampleErrorFrequency = 100;
    private static List<string> sanitizeLogSubstrings;
    private static HashSet<string> ignoreLogStrings;
    private int maxLogContextQueueCount;
    private ProxyLogHandler kogamaLogHandler;
    private StatHatErrorCount statHatErrorCount;
    [SerializeField]
    private SentrySdk sentrySdk;
    private int timeFrameCount;
    private int errorCount;
    private bool logErrorHasBeenSendOnce;
    private Queue<Dictionary<string, object>> logContextQueue;
    private string sanitizedString;
    private bool isSampling;
    private bool isInBrokenState;
    private static bool didConnectToGameServer;
    private static string firstError;

    public static bool DidConnectToGameServer { get => default; set { } }
    private bool SendOnGoingError { get => default; }
    private bool AlwaysSampling { get => default; }

    private class StatHatErrorCount
    {
        private bool reportedError;
        private bool reportedOngoingError;

        public StatHatErrorCount() { }

        public void Increment(bool errorDetected, bool onGoingErrorDetected) { }
        private void IncrementErrorCountOnGoing() { }
        private void IncrementErrorCount() { }
    }

    public DebugLogHandler() { }
    static DebugLogHandler() { }

    public void Initialize(DebugLogHandlerConfig debugLogHandlerConfig, SentryConfig sentryConfig) { }
    private void KogamaLogHandlerOnOnLogReceived(object sender, ProxyLogHandler.LogFormatData e) { }
    public void Destroy() { }
    private void HandleLog(string logString, string stackTrace, LogType type) { }
    private static string CleanStackTrace(string stackTrace) { return default; }
    private void HandleLogExecute(string logString, string stackTrace, LogType type) { }
    private void ReportError(string logString, string stackTrace, LogType type) { }
    private string SanitizeLogStringForUniqueErrors(string logString) { return default; }
    private static void SendToConsole(string logString, string stackTrace) { }
    private static bool IsIgnored(string logString) { return default; }
    private bool AddLogToLogContext(string logString, LogType type) { return default; }
    private void Update() { }
    private Dictionary<string, object> GetExtraSentryData() { return default; }
    private static Dictionary<string, string> GetTags() { return default; }
    private static string GetIsTouristSession() { return default; }
    private static string GetPlanetID() { return default; }
    private static string GetProfileID() { return default; }
    private static string GetGameMode() { return default; }
    private static string GetJoinState() { return default; }
    private static string GetPlayersCount() { return default; }
    private static string GetPendingPlayersCount() { return default; }
    private static string TryGetExtraString(Func<string> getFunc) { return default; }
    private static string GetSystemInfo() { return default; }
    private static string GenerateSystemInfoString(Dictionary<string, string> systemInfo) { return default; }
    private string GetLogContext() { return default; }
    private static string GetBrowserInfo() { return default; }
}
