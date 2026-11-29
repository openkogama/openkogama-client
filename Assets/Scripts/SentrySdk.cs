using System;
using System.Collections;
using System.Collections.Generic;
using Sentry;
using UnityEngine;
using UnityEngine.Networking;

public class SentrySdk : MonoBehaviour
{
    private float _timeLastError;
    private const float MinTime = 0.5f;
    private Breadcrumb[] _breadcrumbs;
    private int _lastBreadcrumbPos;
    private int _noBreadcrumbs;
    private Dsn _dsn;
    private bool _initialized;
    private bool sendDefaultPii;
    private bool Debug;
    private static SentrySdk _instance;

    public SentrySdk() { }

    public void Initialize(SentryConfig sentryConfig) { }
    public static void AddBreadcrumb(string message) { }
    public static void CaptureMessage(string message, Dictionary<string, object> extraSentryData, Dictionary<string, string> tags) { }
    public static void CaptureEvent(SentryEvent @event) { }
    private void DoCaptureMessage(string message, Dictionary<string, object> extraSentryData, Dictionary<string, string> tags) { }
    private void DoCaptureEvent(SentryEvent @event) { }
    private void DoAddBreadcrumb(string message) { }
    private List<Breadcrumb> GetBreadcrumbs() { return default; }
    public void ScheduleError(string condition, string stackTrace, Dictionary<string, object> extraSentryData, Dictionary<string, string> tags) { }
    public void ScheduleException(string condition, string stackTrace, Dictionary<string, object> extraSentryData, Dictionary<string, string> tags) { }
    private static IEnumerable<StackTraceSpec> GetStackTraces(string stackTrace) { return default; }
    public void OnLogMessageReceived(string condition, string stackTrace, LogType type, Dictionary<string, object> extraSentryData, Dictionary<string, string> tags) { }
    private void PrepareEvent(SentryEvent @event) { }
    private IEnumerator<UnityWebRequestAsyncOperation> ContinueSendingEvent<T>(T @event) where T : SentryEvent { return default; }
}
