using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public interface IInputSignalReceiver
{
    bool CurrentlyIsHot { get; }
    bool DefaultInput { get; }

    void UpdateSignal(bool isHot);
    void Reset();
}
