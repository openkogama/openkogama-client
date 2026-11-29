using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.UI;

public class ProfileSettingsValue : MonoBehaviour
{
    [SerializeField]
    private ProfileSettingKey profileSettingKey;
    private UnityEngine.UI.Text text;

    public ProfileSettingsValue() { }

    public void Start() { }
    private void OnChange(object value) { }
    private string TargetFrameRateValueToString(TargetFrameRateValue value) { return default; }
    private void OnDestroy() { }
}
