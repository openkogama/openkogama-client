using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using MV.WorldObject.AntiCheat;
using UnityEngine;

public class HackingToolDetector : MonoBehaviour
{
    [SerializeField]
    private HackingToolDetectorSO sharedProperties;
    public static readonly string CheatWarning = TM._("Cheating/Hacking is not allowed and will cause a permanent, irrevocable ban.");
    public Action<HackingToolReport> onHackToolDetected;
    private BitArray alreadyReported = new BitArray(3);
    private ApplicationDesc[] banList;
    private static HackingToolDetector instance = null;
    private bool _quitRequest;
    private object _quitLock = new object();
    public ThreadSafeQueue<HackingToolReport> detectedHackingTools = new ThreadSafeQueue<HackingToolReport>(2);

    public static bool InstallTracesDetected => Instance.alreadyReported[1];
    public static bool ProcessDetected => Instance.alreadyReported[0];
    private static HackingToolDetector Instance => instance;
    private static float WaitTime => 1f / Instance.sharedProperties.ScanFrequency;

    private bool QuitRequest
    {
        get
        {
            lock (_quitLock)
            {
                return _quitRequest;
            }
        }
        set
        {
            lock (_quitLock)
            {
                _quitRequest = value;
            }
        }
    }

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

        public HackingToolReport(ApplicationDesc app)
        {
            kind = Kind.process;
            this.app = app;
        }

        public HackingToolReport(ApplicationDesc app, string exactFind)
        {
            kind = Kind.suspectProcess;
            this.app = app;
            this.exactFind = exactFind;
        }

        public HackingToolReport(ApplicationDesc app, ApplicationDesc.RegistryKey foundKey)
        {
            kind = Kind.regKey;
            this.app = app;
            this.foundKey = foundKey;
        }

        public HackingToolReport(ApplicationDesc app, ApplicationDesc.RegistryKey foundKey, string exactFind)
        {
            kind = Kind.suspectKey;
            this.app = app;
            this.foundKey = foundKey;
            this.exactFind = exactFind;
        }
    }

    public HackingToolDetector() { }
    static HackingToolDetector() { }

    private static void DebugLogToChat(string str)
    {
    }

    public void TemporaryReportHandler(HackingToolReport a)
    {
        ReportCategory reportCategory = ReportCategory.unknown;
        string text;
        switch (a.kind)
        {
        case HackingToolReport.Kind.process:
            reportCategory = ReportCategory.process;
            text = "Running process \"" + a.app.ExeCertSubjectName + "\" associated with \"" + a.app.ProgramName + "\" detected.";
            break;
        case HackingToolReport.Kind.suspectProcess:
            reportCategory = ReportCategory.process;
            text = "Running process \"" + a.app.ExeCertSubjectName + "\" associated with \"" + a.app.ProgramName + "\" detected as \"" + a.exactFind + "\"";
            break;
        case HackingToolReport.Kind.regKey:
            reportCategory = ReportCategory.regKey;
            text = "Registry key \"" + a.foundKey.Name + "\" associated with \"" + a.app.ProgramName + "\" detected.";
            break;
        case HackingToolReport.Kind.suspectKey:
            reportCategory = ReportCategory.regKey;
            text = "Registry key \"" + a.foundKey.Name + "\" associated with \"" + a.app.ProgramName + "\" detected as \"" + a.exactFind + "\"";
            break;
        case HackingToolReport.Kind.debugLog:
            return;
        default:
            text = "Report default label have been hit. Tampering with HackingToolDetector suspected.";
            Debug.LogError(text);
            break;
        }
        DebugLogToChat(text);
        if (!alreadyReported[(int)reportCategory])
        {
            Debug.Log(text);
            StatHatWrapper.Count("cheatDetected.ReportCategory." + reportCategory, 1);
            alreadyReported[(int)reportCategory] = true;
            if (reportCategory == ReportCategory.process)
            {
                Debug.Log("Application quit!");
                CheatHandling.CheatSoftwareRunningDetected();
            }
        }
    }

    public void InjectionDetectedCallback(string msg)
    {
        Debug.LogWarning("Injection detector: " + msg);
    }

    protected void Start()
    {
        if (instance == null)
        {
            instance = this;
            onHackToolDetected = TemporaryReportHandler;
        }
        else
        {
            Debug.LogWarning("There's already a HackingToolDetector present. Selfdestructing this.");
            UnityEngine.Object.Destroy(this);
        }
    }

    public static void Initialize(ApplicationDesc[] banList)
    {
        DebugLogToChat("Ban list received.");
        instance.banList = banList;
        instance.InitiateDetection();
    }

    private void InitiateDetection()
    {
        scanThread.Start();
        DebugLogToChat("Scan thread started.");
        StartCoroutine(HandleReports());
    }

    protected void OnDestroy()
    {
        QuitRequest = true;
        if (instance != null)
        {
            try
            {
                scanThread.Interrupt();
                scanThread.Join();
                Debug.Log("Hacking tool scan thread joined successfully.");
            }
            catch (Exception)
            {
                Debug.LogError("Hacking tool scan thread join failed.");
            }
        }
        instance = null;
    }

    private IEnumerator Scan_Coroutine() { return default; }

    private static void ScanForForbiddenProcesses()
    {
        ProcessScanner.StartScan(Instance.banList);
    }

    private IEnumerator HandleReports()
    {
        float waitDuration = WaitTime;
        yield return new WaitForSeconds(1f);
        while (!QuitRequest)
        {
            while (detectedHackingTools.Count > 0)
            {
                HackingToolReport obj = detectedHackingTools.Dequeue();
                onHackToolDetected(obj);
            }
            yield return new WaitForSeconds(waitDuration);
        }
    }

    public static void Report(HackingToolReport report)
    {
        instance.detectedHackingTools.Enqueue(report);
    }
}
