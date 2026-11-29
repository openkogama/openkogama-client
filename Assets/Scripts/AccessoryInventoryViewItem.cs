using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.Avatar.Accessories;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

public class AccessoryInventoryViewItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private bool locked;
    [SerializeField]
    private RectTransform previewImage;
    [SerializeField]
    private StreamedSpriteToImageManual previewImageStreaminAssetManual;
    [SerializeField]
    private GameObject loadingWheel;
    [SerializeField]
    private AccessoryItemBackground accessoryItemBackground;
    [SerializeField]
    private UnityEngine.UI.Button purchasePopupButton;
    [SerializeField]
    private AvatarAccessoryPurchasePopup purchasePopupPrefab;
    [SerializeField]
    private Toggle equipCheckbox;
    [SerializeField]
    private GameObject priceDisplay;
    [SerializeField]
    private UnityEngine.UI.Text priceText;
    [SerializeField]
    private GameObject priceStrikeout;
    [SerializeField]
    private UnityEngine.UI.Text priceStrikeoutText;
    [SerializeField]
    private AccessoryPreviewer accessoryPreviewerPrefab;
    [SerializeField]
    private GameObject discount;
    [SerializeField]
    private UnityEngine.UI.Text discountText;
    [SerializeField]
    private GameObject freeLabel;
    [SerializeField]
    private GameObject newAccessoryImage;
    [SerializeField]
    private GameObject redDotNotification;
    [SerializeField]
    private RawImage levelRequirement;
    [SerializeField]
    private AccessoryTimeLimitDisplayer timeLimitDisplayer;
    private Transform rootTransform;
    private AccessoryLoader accessoryLoader;
    private MVBody targetBody;
    private AccessoryDataClient accessoryDataClient;
    private Texture2D levelRequirementTextureAsset;
    private int highlightId;
    private bool bundleView;
    private bool wasDestroyed;
    private float effectDuration;

    public AccessoryInventoryViewItem() { }

    public void Initialize(AccessoryDataClient accessoryDataClient, Transform rootTransform, MVBody targetBody, bool bundleView = false) { }
    private void SetLevelBadge() { }
    private void OnLevelRequirementLoaded(UnityWebRequest www) { }
    public void OnClicked() { }
    public void OnEquip(bool onEquip) { }
    private void UnequipAccessoryCallback() { }
    private void OnPurchasePopupPop() { }
    private void OnDestroy() { }
    private void AccessoryCreatedCallback(AvatarAccessory avatarAccessory) { }
    private void OnPreviewImageDownloadFinished() { }
    public void OnPointerEnter(PointerEventData eventData) { }
    public void OnPointerExit(PointerEventData eventData) { }
    public void OnPointerClick(PointerEventData eventData) { }
    private IEnumerator OnAndroidEndHoverEvent() { return default; }
    private IEnumerator OnHoverEvent(float sizeOffset) { return default; }
}
