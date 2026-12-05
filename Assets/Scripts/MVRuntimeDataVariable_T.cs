using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class MVRuntimeDataVariable<T> : MVRuntimeDataVariable
{
    public new virtual T Value
    {
        get
        {
            return (T)base.Value;
        }
        set
        {
            base.Value = value;
        }
    }

    public MVRuntimeDataVariable(string variableId, float sendInterval, Dictionary<object, object> initialRuntimeData, bool writeThrough)
        : base(variableId, sendInterval, initialRuntimeData, writeThrough)
    {
    }
}
