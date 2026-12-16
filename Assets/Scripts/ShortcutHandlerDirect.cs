using System;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(ToggleStatHandlerBase))]
public class ShortcutHandlerDirect : MonoBehaviour
{
    [SerializeField]
    private KogamaControls kogamaControl;
    [SerializeField]
    private KeyState keyState = KeyState.Down;
    [SerializeField]
    private ToggleStatHandlerBase toggleStatHandlerBase;

    public KogamaControls KogamaControl => kogamaControl;

    public ShortcutHandlerDirect() { }

    private void Start() { }

    private void Reset()
    {
        toggleStatHandlerBase = GetComponent<ToggleStatHandlerBase>();
    }

    protected virtual void Callback()
    {
        toggleStatHandlerBase.Toggle();
    }

    private void OnDestroy() { }
    public void RegisterShortcutKey() { }
    public void UnRegisterShortcutKey() { }
}
