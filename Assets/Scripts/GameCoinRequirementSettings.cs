using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameCoinRequirementSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider slider;
    [SerializeField]
    private SettingsInputFieldSlider inputField;

    public GameCoinRequirementSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
}
