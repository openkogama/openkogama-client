using System;
using System.Collections.Generic;

public class MVRuntimeDataVariable<T> : MVRuntimeDataVariable
{
    public virtual new T Value { get => default; set { } }

    public MVRuntimeDataVariable(string variableId, float sendInterval, Dictionary<object, object> initialRuntimeData, bool writeThrough) : base(default(string), default(float), default(Dictionary<object, object>), default(bool)) { }
}
