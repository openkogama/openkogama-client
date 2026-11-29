using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BoostMenuItem : MonoBehaviour
{
    [SerializeField]
    private GameObject boostUnlockedGlow;
    [SerializeField]
    private GameObject boostActiveUI;
    [SerializeField]
    private RectTransform boostActiveIcon;
    [SerializeField]
    private NotificationFade boostActiveIconFader;
    [SerializeField]
    private CanvasGroup boostActiveIconCanvasGroup;
    [SerializeField]
    private RectTransform boostTypeImageParent;
    [SerializeField]
    private UnityEngine.UI.Button getWithAdOrSubscriptionButton;
    [SerializeField]
    private GameObject buttonIcon;
    [SerializeField]
    private UnityEngine.UI.Button getWithAdDisabled;
    [SerializeField]
    private UnityEngine.UI.Button getWithGold;
    [SerializeField]
    private UnityEngine.UI.Text boostDescription;
    [SerializeField]
    private UnityEngine.UI.Text timeLeftText;
    [SerializeField]
    private UnityEngine.UI.Text priceText;
    [SerializeField]
    private BoostPurchasePopup purchasePopupPrefab;
    [SerializeField]
    private GameObject boostTouristInformation;
    [SerializeField]
    private List<BoosterDef> boosterList;
    [SerializeField]
    private BoostImageController boostImageController;
    [SerializeField]
    private AnimationCurve activeIconScaleEffect;
    [SerializeField]
    private float activeIconScaleEffectDuration;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    private float activeIconScaleEffectStartTime;
    private Boost boost;
    private int price;

    [Serializable]
    private struct BoosterDef
    {
        public BoostType type;
        public GameObject iconPrefab;
    }

    public BoostMenuItem() { }

    public void Initialize(Boost boost, bool boostUnlocked) { }
    private void Update() { }
    private void SetBoostUIUnlocked(bool boostUnlocked) { }
    private void ActivateActiveBoostIconEffect() { }
    public void OnUnlockBoostWithSubscriptionClicked() { }
    public void OnUnlockBoostWithAdClicked() { }
    public void OnPurchaseBoostPressed() { }
    private int GetBoostPrice() { return default; }
    private void SetBoostActive(bool isBoostActive) { }
    private void BoostChanged() { }
    private void BoostUnlockedResponse(bool boostUnlocked) { }
    private void OnPurchaseSuccessful() { }
    private void OnDestroy() { }
}
