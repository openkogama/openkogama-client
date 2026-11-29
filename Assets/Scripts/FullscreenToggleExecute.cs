using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class FullscreenToggleExecute : ToggleHandler
{
    [SerializeField]
    private ToggleStateHandler toggleStateHandler;

    public FullscreenToggleExecute() { }

    private void Awake() { }
    private bool StartSetValue() { return default; }
    public override void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback) { }
    private void FullscreenChanged(bool fullscreenState) { }
}
