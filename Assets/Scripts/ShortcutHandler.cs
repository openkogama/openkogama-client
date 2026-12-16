using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class ShortcutHandler : MonoBehaviour
{
    [SerializeField]
    private KogamaControls kogamaControl;
    [SerializeField]
    private KeyState keyState;
    [SerializeField]
    private UnityEngine.UI.Button button;

    public KogamaControls KogamaControl => kogamaControl;

    public ShortcutHandler() { }

    private void Start()
    {
        RegisterShortcutKey();
    }

    private void Reset()
    {
        button = GetComponent<Button>();
    }

    private void Callback()
    {
        button.onClick.Invoke();
    }

    private void OnDestroy()
    {
        UnRegisterShortcutKey();
    }

    public void RegisterShortcutKey()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IShortcutKeyRegister x, BaseEventData y) =>
        {
            x.RegisterShortcutKey(kogamaControl, keyState, Callback);
        });
    }

    public void UnRegisterShortcutKey()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IShortcutKeyUnRegister x, BaseEventData y) =>
        {
            x.UnRegisterShortcutKey(kogamaControl, keyState);
        });
    }
}
