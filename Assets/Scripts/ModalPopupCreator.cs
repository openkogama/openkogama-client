using System;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ModalPopupCreator : MonoBehaviour, IModalPopupCreator
{
    [SerializeField]
    private UIPushOption popupPushOption;
    [SerializeField]
    private ConfirmationPopup confirmationPopupPrefab;
    [SerializeField]
    private NotificationPopup notificationPopupPrefab;
    [SerializeField]
    private PleaseWaitPopup waitPopupPrefab;

    public ModalPopupCreator() { }

    public NotificationPopup Create(string text, string header = "") { return default; }
    public ConfirmationPopup Create(string text, UnityAction<bool, ConfirmationPopup> resultCallback, string header = "") { return default; }
    public PleaseWaitPopup Create() { return default; }
    public void Create(MVPurchaseReturnCode returnCode, int priceGold) { }
    public void CreateErrorNotificationPopup(string error, string header = "Error") { }
    private static void OnGoldPurchaseDialogResult(bool result, ConfirmationPopup confirmationPopup) { }
}
