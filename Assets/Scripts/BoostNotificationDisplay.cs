using System;
using UnityEngine;
using UnityEngine.UI;

public class BoostNotificationDisplay : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text boostsActive;
    [SerializeField]
    private Image backgroundColor;
    [SerializeField]
    private Color boostActiveColor;
    [SerializeField]
    private Color boostInactiveColor;

    public BoostNotificationDisplay() { }

    private void Start() { }
    private void OnBoostCountChanged() { }
    private void OnDestroy() { }
}
