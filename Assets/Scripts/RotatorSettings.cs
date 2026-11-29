using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class RotatorSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider slider;
    [SerializeField]
    private SettingsInputFieldSlider inputField;
    private Dictionary<object, object> blueprintData;
    private int woID;

    public RotatorSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
}
