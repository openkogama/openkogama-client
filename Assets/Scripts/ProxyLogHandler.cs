using System;
using UnityEngine;

public class ProxyLogHandler : ILogHandler
{
    private ILogHandler defaultLogHandler;
    public LogType filterLogTypeConsoleWrite;

    public event EventHandler<LogFormatData> OnLogReceived;

    public class LogFormatData : EventArgs
    {
        public LogType LogType;
        public UnityEngine.Object context;
        public string format;
        public object[] args;

        public string Message { get => default; }

        public LogFormatData(LogType logType, UnityEngine.Object context, string format, params object[] args) { }
    }

    public ProxyLogHandler() { }

    private bool isAllowed(LogType logType) { return default; }
    public void Disable() { }
    public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args) { }
    public void LogException(Exception exception, UnityEngine.Object context) { }
}
