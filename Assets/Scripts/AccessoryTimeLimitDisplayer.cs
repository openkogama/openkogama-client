using System;
using MV.WorldObject.Accessories;
using UnityEngine;
using UnityEngine.UI;

public class AccessoryTimeLimitDisplayer : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text timeLeftText;
    private AccessoryTimelimit accessoryTimeLimitData;
    private static readonly string format;

    public AccessoryTimeLimitDisplayer() { }
    static AccessoryTimeLimitDisplayer() { }

    public void Initialize(AccessoryTimelimit accessoryData) { }
    private void Update() { }
}
