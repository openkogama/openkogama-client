using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;

public class MVRuntimeDataVariable
{
    private ObscuredString variableId;
    private object value;
    private object sendValue;
    private float sendInterval;
    private float lastSendTime;
    private bool writeThrough;
    public OnChangeDelegate OnChange;
    public OnWriteThroughDelegate OnWriteThrough;

    public bool WriteThrough { get => default; }
    public object Value { get => default; set { } }

    public delegate void OnChangeDelegate(object newValue);

    public delegate void OnWriteThroughDelegate(object newValue);

    public MVRuntimeDataVariable(string variableId, float sendInterval, Dictionary<object, object> initialRuntimeData, bool writeThrough) { }

    public void Receive(Dictionary<object, object> runtimeDataDelta) { }
    public void Send(ref Dictionary<object, object> runtimeDataDelta, bool immediateSend) { }
    private void NotifyChange() { }
}
