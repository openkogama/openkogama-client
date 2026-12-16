using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings.GameBoosterSettingTypes;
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

    public void Initialize(Boost boost, bool boostUnlocked)
    {
        this.boost = boost;
        boostDescription.text = boost.Description;
        Image image = UnityEngine.Object.Instantiate(boostImageController.GetBoostVisualization(boost.Type));
        image.transform.SetParent(boostActiveIcon.transform, worldPositionStays: false);
        SetBoostUIUnlocked(boostUnlocked);
        MVGameControllerBase.LocalPlayer.BoostController.SubscribeToBoostChanged(boost.Type, BoostChanged);
        for (int i = 0; i < boosterList.Count; i++)
        {
            if (boosterList[i].type == boost.Type)
            {
                GameObject gameObject = UnityEngine.Object.Instantiate(boosterList[i].iconPrefab);
                gameObject.transform.SetParent(boostTypeImageParent, worldPositionStays: false);
                break;
            }
        }
        if (boostUnlocked)
        {
            boostActiveIconCanvasGroup.alpha = 1f;
        }
        priceText.text = GetBoostPrice().ToString("N0").Replace(",", ".");
    }

    private void Update()
    {
        float num = activeIconScaleEffect.Evaluate((Time.time - activeIconScaleEffectStartTime) / activeIconScaleEffectDuration);
        boostActiveIcon.localScale = new Vector3(num, num);
    }

    private void SetBoostUIUnlocked(bool boostUnlocked)
    {
        bool isSubscriber = MVClientSettings.IsSubscriber;
        bool flag = MVClientSettings.BoostersEnabled || MVGameControllerBase.GameMode == MVGameMode.Edit || MVGameControllerBase.GameMode == MVGameMode.SpaceEdit;
        bool flag2 = MVClientSettings.RewardedAdsEnabled || MVGameControllerBase.GameMode == MVGameMode.Edit || MVGameControllerBase.GameMode == MVGameMode.SpaceEdit;
        timeLeftText.gameObject.SetActive(boostUnlocked);
        boostUnlockedGlow.SetActive(boostUnlocked);
        boostActiveUI.SetActive(boostUnlocked);
        getWithAdOrSubscriptionButton.gameObject.SetActive((isSubscriber || flag2) && !boostUnlocked && flag);
        getWithAdDisabled.gameObject.SetActive(!boostUnlocked && (!flag || (!flag2 && !isSubscriber)));
        buttonIcon.SetActive(MVGameControllerBase.GameMode != MVGameMode.Edit && MVGameControllerBase.GameMode != MVGameMode.SpaceEdit);
        EmbeddedSiteConfigData currentSiteData = embeddedPlayerConfig.GetCurrentSiteData();
        bool flag3 = currentSiteData.allowsModals || currentSiteData.allowsOpenInNewTab || currentSiteData.allowsRedirectToWebpage;
        getWithGold.gameObject.SetActive(!currentSiteData.hideGoldShop && !boostUnlocked && MVGameControllerBase.GameMode != MVGameMode.Edit && MVGameControllerBase.GameMode != MVGameMode.SpaceEdit && flag3);
    }

    private void ActivateActiveBoostIconEffect()
    {
        boostActiveIconFader.ShouldHideWhenDone = false;
        boostActiveIconFader.Activate();
        activeIconScaleEffectStartTime = Time.time;
    }

    public void OnUnlockBoostWithSubscriptionClicked()
    {
        MVGameControllerBase.Game.LocalPlayer.BoostController.ActivateBoost(boost.Type);
        SetBoostActive(MVGameControllerBase.LocalPlayer.BoostController.IsBoostActive(boost.Type));
    }

    public void OnUnlockBoostWithAdClicked()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IBoostAdController x, BaseEventData y) =>
        {
            x.TryShowAd(boost.Type, BoostUnlockedResponse);
        });
    }

    public void OnPurchaseBoostPressed()
    {
        if (MVGameControllerBase.IsTouristSession)
        {
            GameObject informationPopup = UnityEngine.Object.Instantiate(boostTouristInformation);
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
            {
                x.Push(informationPopup, UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
            });
            return;
        }
        BoostPurchasePopup boostPurchasePopup = UnityEngine.Object.Instantiate(purchasePopupPrefab);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(boostPurchasePopup.gameObject, UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
        });
        price = GetBoostPrice();
        boostPurchasePopup.Initialize(boost.Type, boost.BoostKey, boost.EditTitle, price, OnPurchaseSuccessful);
    }

    private int GetBoostPrice()
    {
        MVGameOptionDataObject singletonWorldObject = MVGameControllerBase.WOCM.GetSingletonWorldObject<MVGameOptionDataObject>();
        List<GameBoosterSettingWithGoldSetting> activeSettingsList = singletonWorldObject.GameBoosterSettingsManager.ActiveSettingsList;
        for (int i = 0; i < activeSettingsList.Count; i++)
        {
            if (activeSettingsList[i].Key == boost.BoostKey)
            {
                GameBoosterSettingWithGoldSetting gameBoosterSettingWithGoldSetting = activeSettingsList[i];
                return gameBoosterSettingWithGoldSetting.GoldPrice.NumericValue;
            }
        }
        return 0;
    }

    private void SetBoostActive(bool isBoostActive)
    {
        SetBoostUIUnlocked(isBoostActive);
        if (isBoostActive)
        {
            ActivateActiveBoostIconEffect();
        }
    }

    private void BoostChanged()
    {
        bool flag = MVGameControllerBase.LocalPlayer.BoostController.IsBoostActive(boost.Type);
        SetBoostUIUnlocked(flag);
        if (flag)
        {
            ActivateActiveBoostIconEffect();
        }
    }

    private void BoostUnlockedResponse(bool boostUnlocked)
    {
        SetBoostUIUnlocked(boostUnlocked);
        if (boostUnlocked)
        {
            ActivateActiveBoostIconEffect();
        }
    }

    private void OnPurchaseSuccessful()
    {
        MVGameControllerBase.Game.LocalPlayer.BoostController.ActivateBoost(boost.Type);
        StatHatWrapper.Count("Purchase.Booster." + boost.Type, 1);
        StatHatWrapper.Count("Purchase.Booster.GoldSpent", price);
        bool flag = MVGameControllerBase.LocalPlayer.BoostController.IsBoostActive(boost.Type);
        SetBoostUIUnlocked(flag);
        if (flag)
        {
            ActivateActiveBoostIconEffect();
        }
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive)
        {
            MVGameControllerBase.LocalPlayer.BoostController.UnSubscribeToBoostChanged(boost.Type, BoostChanged);
        }
    }
}
