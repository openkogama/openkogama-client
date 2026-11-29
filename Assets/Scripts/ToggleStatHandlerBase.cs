using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class ToggleStatHandlerBase : MonoBehaviour
{
    [SerializeField]
    protected UnityEngine.UI.Button button;
    [SerializeField]
    protected bool toggleState;
    [SerializeField]
    protected UnityAction<bool> toggleCallback;
    [SerializeField]
    protected ToggleHandler toggleHandler;
    [SerializeField]
    protected bool usingImageComponent;
    [SerializeField]
    protected Image imageComponent;
    public ToggleStateHandlerOnStartSetValue OnStartSetValue;
    private bool waitingForToggleCallback;

    protected Image CurrentImage { get => default; }
    public bool ToggleState { get => default; set { } }

    protected ToggleStatHandlerBase() { }

    protected abstract void UpdateToggleState();
    protected virtual void Start() { }
    private void Reset() { }
    private void OnValidate() { }
    public virtual bool CurrentToggleState() { return default; }
    public void Toggle() { }
    private void ToggleCallback(bool newState) { }
}
