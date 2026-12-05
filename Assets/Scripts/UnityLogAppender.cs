using System;
using UnityEngine;

public class UnityLogAppender : IAppender
{
    public UnityLogAppender() { }

    public void Log(string loggerName, string message)
    {
        Debug.Log("[" + loggerName + "] " + message);
    }
}
