using System;
using System.Collections.Generic;

public class MVRuntimeDataVariableClampedFloat : MVRuntimeDataVariable<float>
{
    private float min;
    private float max;

    public override float Value { get => default; set { } }

    public MVRuntimeDataVariableClampedFloat(string variableId, float sendInterval, Dictionary<object, object> initialRuntimeData, bool writeThrough, float min, float max) : base(default(string), default(float), default(Dictionary<object, object>), default(bool)) { }
}
