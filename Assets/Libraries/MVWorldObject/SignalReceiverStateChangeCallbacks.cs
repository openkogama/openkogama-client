using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

public class SignalReceiverStateChangeCallbacks : IInputSignalReceiver
{
    private readonly InputSignalReceiverBase _inputSignalReceiverBase;
    public Action<bool, bool, LogicObjectManager> OnSignal;
    public Action<LogicInputState, LogicObjectManager> OnInputStateUpdate;

    public bool CurrentlyIsHot { get => default; }
    public bool DefaultInput { get => default; }

    public SignalReceiverStateChangeCallbacks(InputSignalReceiverBase _inputSignalReceiverBase) { }

    public void Reset() { }
    private void HandleOnSignal(bool isHot, bool wasHot, LogicObjectManager logicObjectManager) { }
    public void UpdateSignal(bool isHot) { }
}
