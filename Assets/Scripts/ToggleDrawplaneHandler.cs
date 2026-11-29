using System;
using UnityEngine;
using UnityEngine.Events;

public class ToggleDrawplaneHandler : ToggleHandler
{
    [SerializeField]
    private ToggleStatHandlerBase toggleStatHandlerBase;
    [SerializeField]
    private GameObject drawPlaneControls;

    public ToggleDrawplaneHandler() { }

    private void OnEnable() { }
    public override void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback) { }
}
