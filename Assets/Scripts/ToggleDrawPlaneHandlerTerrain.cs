using System;
using UnityEngine;
using UnityEngine.Events;

public class ToggleDrawPlaneHandlerTerrain : ToggleHandler
{
    [SerializeField]
    private ToggleStatHandlerBase toggleStatHandlerBase;
    [SerializeField]
    private GameObject drawPlaneControls;

    public ToggleDrawPlaneHandlerTerrain() { }

    private void OnEnable() { }
    public override void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback) { }
}
