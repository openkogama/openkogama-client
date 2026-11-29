using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameRankRequirementSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider slider;
    [SerializeField]
    private SettingsInputFieldSlider gameTierRequirementInputField;

    public GameRankRequirementSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
}
