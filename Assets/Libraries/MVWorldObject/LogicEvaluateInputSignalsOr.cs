using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class LogicEvaluateInputSignalsOr : LogicEvaluateSignalComponentBase
{
    private bool orIsTrue;

    public LogicEvaluateInputSignalsOr() { }

    public override void UpdateSignal(bool isHot) { }
    public override bool GetResult() { return default; }
}
