using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.UI;

public class ProfileSettingButton : MonoBehaviour
{
    [SerializeField]
    private ProfileSettingButtonType profileSettingButtonType;
    [SerializeField]
    private ProfileSettingKey profileSettingKey;
    private UnityEngine.UI.Button button;
    private bool isIncrease;
    private int minValue;
    private int maxValue;

    private enum ProfileSettingButtonType
    {
        Increase = 0,
        Decrease = 1
    }

    public ProfileSettingButton() { }

    private void Start() { }

    private int GetTextureQualityLimit()
    {
        return 2;
    }

    public void OnClick() { }
    private void OnChange(object value) { }
    private object ProfileSettingValueToObj(int value) { return default; }
    private void OnDestroy() { }
}
