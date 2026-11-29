using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public abstract class LogicEvaluateSignalComponentBase
{
    public int evaluatedSignals;
    public int signalsToEvaluate;

    protected LogicEvaluateSignalComponentBase() { }

    public abstract bool GetResult();
    public abstract void UpdateSignal(bool isHot);
}
