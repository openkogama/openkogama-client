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

    protected Image CurrentImage
    {
        get
        {
            if (!usingImageComponent)
            {
                return button.image;
            }
            return imageComponent;
        }
    }

    public bool ToggleState
    {
        get
        {
            return toggleState;
        }
        set
        {
            if (waitingForToggleCallback)
            {
                Debug.LogError("Overriding toggle state while waiting for callback. This is undefined behaviour");
            }
            toggleState = value;
            UpdateToggleState();
        }
    }

    protected ToggleStatHandlerBase() { }

    protected abstract void UpdateToggleState();

    protected virtual void Start()
    {
        if (OnStartSetValue == null)
        {
            UpdateToggleState();
        }
        else
        {
            ToggleState = OnStartSetValue();
        }
        button.onClick.AddListener(Toggle);
    }

    private void Reset()
    {
        button = GetComponent<Button>();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            UpdateToggleState();
        }
    }

    public virtual bool CurrentToggleState()
    {
        return toggleState;
    }

    public void Toggle()
    {
        if (!waitingForToggleCallback)
        {
            bool flag = !CurrentToggleState();
            if (toggleHandler != null)
            {
                waitingForToggleCallback = true;
                toggleHandler.ExecuteToggleState(flag, ToggleCallback);
            }
        }
    }

    private void ToggleCallback(bool toggleState)
    {
        this.toggleState = toggleState;
        UpdateToggleState();
        waitingForToggleCallback = false;
    }
}
