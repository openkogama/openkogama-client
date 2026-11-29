using System;
using System.Collections.Generic;

public class MVRuntimeDataVariables
{
    private MVWorldObjectClient owner;
    private List<MVRuntimeDataVariable> variables;

    public MVRuntimeDataVariables(MVWorldObjectClient owner) { }

    public MVRuntimeDataVariable New(string variableId, float sendInterval, bool writeThrough) { return default; }
    public MVRuntimeDataVariable<T> New<T>(string variableId, float sendInterval, bool writeThrough) { return default; }
    public MVRuntimeDataVariableClampedFloat NewClampedFloat(string variableId, float sendInterval, bool writeThrough, float minValue, float maxValue) { return default; }
    public void Receive(Dictionary<object, object> runtimeData) { }
    public Dictionary<object, object> Send(bool immediateSend) { return default; }
    public void OnWriteThrough(object value) { }
}
