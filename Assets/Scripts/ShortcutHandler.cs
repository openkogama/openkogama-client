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

    private void Start() { }
    private void Reset() { }
    private void Callback() { }
    private void OnDestroy() { }
    public void RegisterShortcutKey() { }
    public void UnRegisterShortcutKey() { }
}
