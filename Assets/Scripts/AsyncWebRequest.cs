using System;
using UnityEngine.Networking;

public abstract class AsyncWebRequest
{
    protected Action<UnityWebRequest> callback;
    protected readonly string path;
    protected int retries;
    protected TimeSpan currentTimeout;
    protected System.DateTime retryTime;
    protected State state;
    protected UnityWebRequest request;
    protected bool isDone;
    public readonly WWWRequestPriority requestPriority;

    protected static bool CacheCompatibility { get => default; }
    public Action<UnityWebRequest> Callback { get => default; set { } }

    protected enum State
    {
        Created = 0,
        Running = 1,
        Waiting = 2
    }

    protected AsyncWebRequest(string path, Action<UnityWebRequest> callback, WWWRequestPriority requestPriority) { }

    private static bool CheckCacheCompatibility() { return default; }
    public bool Update() { return default; }
    public void Dispose() { }
    private void GotoRunState() { }
    protected virtual bool UpdateRunningState() { return default; }
    protected bool ReadyToDoCallback() { return default; }
    private bool IsWaitingStateDone() { return default; }
    protected abstract UnityWebRequest Create();
    public override string ToString() { return default; }
}
