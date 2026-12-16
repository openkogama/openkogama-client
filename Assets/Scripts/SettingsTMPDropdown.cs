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

    public void Initialize(string key, int value, string[] options, List<int> possibleWOData) { }
    private void ValueChanged(int value) { }

    private void Reset()
    {
        dropdown = GetComponent<TMP_Dropdown>();
    }
}
