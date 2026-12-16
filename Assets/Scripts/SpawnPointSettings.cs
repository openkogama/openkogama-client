using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnPointSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsToggle toggle;

    public SpawnPointSettings() { }

    public void Initialize(int woID, GameObject root) { }

    public void OnSettingChanged(string key, object value)
    {
        settingsBase.OnSettingChanged(key, value);
    }
}
