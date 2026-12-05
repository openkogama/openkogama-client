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

    public KogamaControls KogamaControl { get => default; }

    public ShortcutHandler() { }

    private void Start()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IShortcutKeyRegister x, BaseEventData y) =>
        {
            x.RegisterShortcutKey(kogamaControl, keyState, Callback);
        });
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
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IShortcutKeyUnRegister x, BaseEventData y) =>
        {
            x.UnRegisterShortcutKey(kogamaControl, keyState);
        });
    }

    public void RegisterShortcutKey() { }
    public void UnRegisterShortcutKey() { }
}
