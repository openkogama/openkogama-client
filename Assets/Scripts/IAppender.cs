using System;

public interface IAppender
{
    void Log(string loggerName, string message);
}
