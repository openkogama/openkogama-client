using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AccessoryMenuButton : MonoBehaviour
{
    [SerializeField]
    private GameObject redDotNotification;
    [SerializeField]
    private AccessoryShinyButton shineEffect;
    [SerializeField]
    private UnityEngine.UI.Text redDotNotificationText;
    [SerializeField]
    private AccessoryPreviewPopup accessoryPreviewPopup;
    [SerializeField]
    private bool isSpecialEventActive;
    private bool playerReady;

    public AccessoryMenuButton() { }

    private void Start() { }
    private void OnJoinChanged(MVJoinState joinState) { }
    private void OnEnable() { }
    private void PlayerReady() { }
    private void OnAccessoryDataReady() { }
    private void CalculateShouldShowAccessoryPopup() { }
    private void CalculateShouldShowHighlightIcon() { }
    private void CalculateShouldShowBundleAd() { }
}
