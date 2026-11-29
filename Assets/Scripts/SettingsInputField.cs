using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public class SettingsInputField : MonoBehaviour
{
    public InputField inputField;
    private string key;

    public SettingsInputField() { }

    public void Initialize(string key, string value) { }
    private void Update() { }
    private void ValueChanged(string value) { }
    private void Reset() { }
}
