using System;
using System.Collections;
using System.Collections.Generic;
using MV.WorldObject.AntiCheat;
using UnityEngine;

public class HackingToolDetector : MonoBehaviour
{
    [SerializeField]
    private HackingToolDetectorSO sharedProperties;
    public static readonly string CheatWarning;
    public Action<HackingToolReport> onHackToolDetected;
    private BitArray alreadyReported;
    private ApplicationDesc[] banList;
    private static HackingToolDetector instance;
    private bool _quitRequest;
    private object _quitLock;
    public ThreadSafeQueue<HackingToolReport> detectedHackingTools;

    public static bool InstallTracesDetected { get => default; }
    public static bool ProcessDetected { get => default; }
    private static HackingToolDetector Instance { get => default; }
    private static float WaitTime { get => default; }
    private bool QuitRequest { get => default; set { } }

    public enum ReportCategory
    {
        process = 0,
        regKey = 1,
        unknown = 2,
        SIZE = 3
    }

    public class HackingToolReport
    {
        public Kind kind;
        public ApplicationDesc app;
        public ApplicationDesc.RegistryKey foundKey;
        public string exactFind;

        public enum Kind
        {
            process = 0,
            suspectProcess = 1,
            regKey = 2,
            suspectKey = 3,
            debugLog = 4
        }

        public HackingToolReport(ApplicationDesc app) { }
        public HackingToolReport(ApplicationDesc app, string exactFind) { }
        public HackingToolReport(ApplicationDesc app, ApplicationDesc.RegistryKey foundKey) { }
        public HackingToolReport(ApplicationDesc app, ApplicationDesc.RegistryKey foundKey, string exactFind) { }
    }

    public HackingToolDetector() { }
    static HackingToolDetector() { }

    private static void DebugLogToChat(string str) { }
    public void TemporaryReportHandler(HackingToolReport a) { }
    public void InjectionDetectedCallback(string msg) { }
    protected void Start() { }
    public static void Initialize(ApplicationDesc[] banList) { }
    private void InitiateDetection() { }
    protected void OnDestroy() { }
    private IEnumerator Scan_Coroutine() { return default; }
    private static void ScanForForbiddenProcesses() { }
    private IEnumerator HandleReports() { return default; }
    public static void Report(HackingToolReport report) { }
}
