using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class LogicEvaluateInputSignalsAnd : LogicEvaluateSignalComponentBase
{
    private bool andIsTrue = true;

    public LogicEvaluateInputSignalsAnd() { }

    public override void UpdateSignal(bool isHot)
    {
        andIsTrue = andIsTrue && isHot;
    }

    public override bool GetResult()
    {
        bool result = andIsTrue;
        andIsTrue = true;
        return result;
    }
}
