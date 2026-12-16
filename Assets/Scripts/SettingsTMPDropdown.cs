using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(TMP_Dropdown))]
public class SettingsTMPDropdown : MonoBehaviour
{
    [SerializeField]
    private TMP_Dropdown dropdown;
    private string key;
    private List<int> possibleWOData;

    public SettingsTMPDropdown() { }

    public void Initialize(string key, int value, string[] options, List<int> possibleWOData)
    {
        this.key = key;
        this.possibleWOData = possibleWOData;
        List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
        for (int i = 0; i < options.Length; i++)
        {
            list.Add(new TMP_Dropdown.OptionData
            {
                text = TM._(options[i])
            });
        }
        int num = possibleWOData.IndexOf(value);
        dropdown.options = list;
        dropdown.value = num;
        dropdown.onValueChanged.AddListener(ValueChanged);
    }

    private void ValueChanged(int value)
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IHandleSettingChanged handler, BaseEventData data) =>
        {
            handler.OnSettingChanged(key, possibleWOData[value]);
        });
    }

    private void Reset()
    {
        dropdown = GetComponent<TMP_Dropdown>();
    }
}
