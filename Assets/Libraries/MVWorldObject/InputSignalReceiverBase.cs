using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject;

public abstract class InputSignalReceiverBase : IInputSignalReceiver
{
    protected readonly LogicEvaluateSignalComponentBase logicEvaluateSignalComponentBase;
    protected LogicObjectManager logicObjectManager;
    private int woID;
    protected bool firstFrame;
    protected bool trackloops;
    public Action<bool, bool, LogicObjectManager> OnSignal;

    public abstract bool CurrentlyIsHot { get; set; }
    public bool DefaultInput { get; private set; }

    public InputSignalReceiverBase(MVWorldObject worldObject, LogicEvaluateSignalComponentBase logicEvaluateSignalComponentBase, bool defaultInput, LogicObjectManager logicObjectManager) { }

    public void Reset() { }
    private void HandleSignalToEvaluateChange(int newNumberOfSignals) { }
    public void UpdateSignal(bool isHot) { }
    public void HandleInputLinkChanged(List<Link> inputLinkRefs) { }
    private void SendSignal(bool isHot) { }
}
