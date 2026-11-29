using System;
using UnityEngine;
using UnityEngine.Events;

public abstract class ToggleHandler : MonoBehaviour
{
    protected ToggleHandler() { }

    public abstract void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback);
}
