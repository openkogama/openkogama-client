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

    private void Start()
    {
        RegisterShortcutKey();
    }

    private void Reset()
    {
        toggleStatHandlerBase = GetComponent<ToggleStatHandlerBase>();
    }

    protected virtual void Callback()
    {
        toggleStatHandlerBase.Toggle();
    }

    private void OnDestroy()
    {
        UnRegisterShortcutKey();
    }

    public void RegisterShortcutKey()
    {
        ExecuteEvents.ExecuteHierarchy(base.gameObject, null, (IShortcutKeyRegister x, BaseEventData y) =>
        {
            x.RegisterShortcutKey(kogamaControl, keyState, Callback);
        });
    }

    public void UnRegisterShortcutKey()
    {
        ExecuteEvents.ExecuteHierarchy(base.gameObject, null, (IShortcutKeyUnRegister x, BaseEventData y) =>
        {
            x.UnRegisterShortcutKey(kogamaControl, keyState);
        });
    }
}
