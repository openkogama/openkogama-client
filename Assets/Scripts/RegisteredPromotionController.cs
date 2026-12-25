using System;
using Assets.Scripts.AdIntegration;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using Object = UnityEngine.Object;

public class RegisteredPromotionController : MonoBehaviour, IRegisterPromotionAdController, IPromotionController
{
    [SerializeField]
    private RegisteredPromotionPopup registeredPromotionPopupPrefab;
    [SerializeField]
    private RegisteredPromotionPopup registeredElitePromotionPopupPrefab;
    [SerializeField]
    private float playFromKogamaPromoInterval = 60f;
    [SerializeField]
    private float joinTheElitePromoInterval = 180f;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    private float timer;
    private bool embedded;
    private bool subscriber;
    private bool showTouristPromotion;
    private float timeBeforeShownPromotion = 180f;
    private UnityAction<bool, bool> onPromotionWasPopped;
    private bool eligibleForPromotionOrAd;

    public bool IsPromotionOrAdWithoutPromotionAvailable
    {
        get
        {
            if (MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.IsInMode(SpawnRoleModeType.Playing) || MVGameControllerBase.JoinState != MVJoinState.Playing || !eligibleForPromotionOrAd || !MVGameControllerBase.IsPlaying)
            {
                return false;
            }
            return IsPromotionAvailable() || IsAdWithoutPromotionAvailable();
        }
    }

    public RegisteredPromotionController() { }

    public void Initialize()
    {
        enabled = true;
        joinTheElitePromoInterval = MVGameControllerBase.Game.EliteSettings.ElitePromotionInterval;
        EmbeddedSiteConfigData currentSiteData = embeddedPlayerConfig.GetCurrentSiteData();
        embedded = currentSiteData.siteEnum != EmbeddedSite.None;
        subscriber = MVClientSettings.IsSubscriber;
        showTouristPromotion = currentSiteData.showTouristPromotion;
        timeBeforeShownPromotion = Mathf.Min(playFromKogamaPromoInterval, joinTheElitePromoInterval);
        MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleMode.OnChange += OnChangeMode;
    }

    private void Update()
    {
        if (MVGameControllerBase.JoinState == MVJoinState.Playing)
        {
            timer += Time.deltaTime;
        }
    }

    private bool IsPromotionAvailable()
    {
        bool flag = embedded || !subscriber;
        bool flag2 = MVClientSettings.ShowTouristPromotion && timer >= timeBeforeShownPromotion;
        return flag2 && showTouristPromotion && flag;
    }

    private bool IsAdWithoutPromotionAvailable()
    {
        bool flag = !MVClientSettings.ShowTouristPromotion || !showTouristPromotion;
        return embedded && flag && MVClientSettings.InterstitialsAdsEnabled && MVGameControllerBase.AdManager.ReadyForInterstitialAdRequest;
    }

    private void OnChangeMode(SpawnRoleModeType type)
    {
        if (type == SpawnRoleModeType.Dead)
        {
            eligibleForPromotionOrAd = true;
        }
    }

    public void ShowPromotionOrAd(UnityAction<bool, bool> onPop)
    {
        eligibleForPromotionOrAd = false;
        onPromotionWasPopped = onPop;
        if (IsAdWithoutPromotionAvailable())
        {
            ShowAdWithoutPromotion();
        }
        else
        {
            ShowRegisteredPromotionPopup();
        }
    }

    private void ShowAdWithoutPromotion()
    {
        MVGameControllerBase.AdManager.RequestInterstitial(OnAdWithoutPromotionCallback, AdContext.RegisteredInterstitialWithoutPromotion);
    }

    private void OnAdWithoutPromotionCallback(InterstitialAdResult obj)
    {
        onPromotionWasPopped?.Invoke(arg0: false, arg1: true);
    }

    private void ShowRegisteredPromotionPopup()
    {
        if (embedded && !subscriber && timer > playFromKogamaPromoInterval)
        {
            PushPromotionSlide(registeredPromotionPopupPrefab, isEmbeddedPromotion: true);
        }
        else if (!subscriber && timer > joinTheElitePromoInterval && MVGameControllerBase.Game.EliteSettings.ElitePromotionEnabled)
        {
            PushPromotionSlide(registeredElitePromotionPopupPrefab, isEmbeddedPromotion: false);
        }
        else if (onPromotionWasPopped != null)
        {
            onPromotionWasPopped(arg0: false, arg1: false);
        }
    }

    private void PushPromotionSlide(RegisteredPromotionPopup popupPrefab, bool isEmbeddedPromotion)
    {
        RegisteredPromotionPopup registeredPromotion = Object.Instantiate(popupPrefab);
        registeredPromotion.Initialize(isEmbeddedPromotion, MVGameControllerBase.AdManager.ReadyForInterstitialAdRequest);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(registeredPromotion.gameObject, UIPushOption.InvisibleBlocker, OnPromotionPop, UIGroupFlags.Popup);
        });
        timer = 0f;
    }

    private void OnPromotionPop()
    {
        if (onPromotionWasPopped != null)
        {
            onPromotionWasPopped(arg0: true, arg1: true);
        }
    }

    public void ShowRegisteredPromotion()
    {
        MVGameControllerBase.AdManager.RequestInterstitial(OnRegisteredPromotionShownCallback, embedded ? AdContext.RegisteredEmbeddedPromotion : AdContext.RegisteredElitePromotion);
    }

    public void OnRegisteredPromotionShownCallback(InterstitialAdResult obj)
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Pop();
        });
    }

    private void OnDestroy()
    {
        if (MVGameControllerBase.IsAlive)
        {
            MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleMode.OnChange -= OnChangeMode;
        }
    }
}
