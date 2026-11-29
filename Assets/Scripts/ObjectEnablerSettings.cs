using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectEnablerSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsToggle toggle;

    public ObjectEnablerSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
}
