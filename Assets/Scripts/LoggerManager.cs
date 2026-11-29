using System;
using System.Collections.Generic;

public class LoggerManager
{
    private static LoggerManager instance;
    private Dictionary<string, Logger> loggers;
    private HashSet<string> interestingLoggers;
    private bool appendAll;
    private IAppender appender;

    public static LoggerManager Instance { get => default; }

    public class Logger : ILogger
    {
        private LoggerManager manager;
        private readonly string name;

        public Logger(LoggerManager manager, string name) { }

        public void Log(string message) { }
    }

    private LoggerManager() { }

    public static void Destroy() { }
    private void ApplySettingsFromIniFile() { }
    public ILogger GetLogger(System.Type type) { return default; }
    public ILogger GetLogger(string name) { return default; }
    private void Log(string loggerName, string message) { }
}
