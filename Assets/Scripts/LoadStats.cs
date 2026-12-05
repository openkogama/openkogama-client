using System;
using UnityEngine.Scripting;

public class LoadStats
{
    public double DOMReady;
    public double PluginInit;
    public double GameStartTime;

    [Preserve]
    public LoadStats() { }

    public override string ToString()
    {
        return $"DomReady {DOMReady}. PluginInit {PluginInit}. GameStartTime {GameStartTime}.";
    }
}
