using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsBase : MonoBehaviour
{
    public const string InfinitySign = "\u221E";
    [SerializeField]
    private UnityEngine.UI.Text headerText;
    private int woID;
    private Dictionary<object, object> result;

    public SettingsBase() { }

    public void Initialize(int woID, GameObject root, MVWorldObjectDocumentationType documentationType) { }
    public void Initialize(int woID, GameObject root, string header) { }
    private void InitializeHierarchy(int woID, GameObject root) { }
    private void OnPop() { }
    public void RemoveData(string key) { }
    public void OnSettingChanged(string key, object value) { }
    private void Update() { }
}
