using System;
using AdIntegration.InHouse;
using Assets.Scripts.AdIntegration;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class TouristAdController : MonoBehaviour, ITouristAdController, IPromotionController
{
    [SerializeField]
    private GeneralPromotionAd generalPromotionPrefab;
    [SerializeField]
    private AdIntegration.InHouse.PromotionLooksData touristLooksData;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    [SerializeField]
    private TouristPromotionExternalEvaluator touristPromotionExternalEvaluator;
    [SerializeField]
    private float timeBeforeAdShown = 180f;
    private float timer;
    private bool showTouristPromotion;
    private UnityAction<bool, bool> onPromotionWasPopped;
    private bool eligibleForPromotionOrAd;
    private bool withAd;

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

    public TouristAdController() { }

    public void Initialize()
    {
        enabled = true;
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
        return MVClientSettings.ShowTouristPromotion && showTouristPromotion;
    }

    private bool IsAdWithoutPromotionAvailable()
    {
        bool flag = !MVClientSettings.ShowTouristPromotion || !showTouristPromotion;
        return flag && MVClientSettings.InterstitialsAdsEnabled && MVGameControllerBase.AdManager.ReadyForInterstitialAdRequest;
    }

    private void OnChangeMode(SpawnRoleModeType type)
    {
        if (type == SpawnRoleModeType.Dead)
        {
            eligibleForPromotionOrAd = true;
        }
    }

    private void OnPromotionPopped()
    {
        if (onPromotionWasPopped != null)
        {
            onPromotionWasPopped(arg0: true, withAd);
        }
    }

    public void ShowPromotionOrAd(UnityAction<bool, bool> onPop)
    {
        eligibleForPromotionOrAd = false;
        onPromotionWasPopped = onPop;
        withAd = MVClientSettings.InterstitialsAdsEnabled && MVGameControllerBase.AdManager.ReadyForInterstitialAdRequest;
        if (IsPromotionAvailable())
        {
            ShowPromotion(withAd);
        }
        else
        {
            ShowAdWithoutPromotion(withAd);
        }
    }

    private void ShowPromotion(bool withAd)
    {
        if (timer < timeBeforeAdShown)
        {
            withAd = false;
        }
        if (touristPromotionExternalEvaluator.TryGetExternalPromotion(out TouristPromotion externalPromotion))
        {
            TouristPromotion createdPromotion = Instantiate(externalPromotion);
            createdPromotion.Initialize(withAd);
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData _) =>
            {
                x.Push(createdPromotion.gameObject, UIPushOption.Blocking, OnPromotionPopped, UIGroupFlags.Popup);
            });
            return;
        }
        GeneralPromotionAd createdAd = Instantiate(generalPromotionPrefab);
        createdAd.InitializeWithAd(new GeneralPromotionInitWithAd
        {
            looksData = touristLooksData,
            hasAd = withAd,
            showWhyText = true
        });
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData _) =>
        {
            x.Push(createdAd.gameObject, UIPushOption.Blocking, OnPromotionPopped, UIGroupFlags.Popup);
        });
    }

    private void ShowAdWithoutPromotion(bool withAd)
    {
        if (!withAd)
        {
            OnPromotionPopped();
            return;
        }
        MVGameControllerBase.AdManager.RequestInterstitial(OnAdWithoutPromotionCallback, AdContext.TouristInterstitialWithoutPromotion);
    }

    private void OnAdWithoutPromotionCallback(InterstitialAdResult obj)
    {
        onPromotionWasPopped?.Invoke(arg0: false, withAd);
    }

    public void ShowAd()
    {
        MVGameControllerBase.AdManager.RequestInterstitial(OnAdCallback, AdContext.TouristPromotion);
    }

    private void OnAdCallback(InterstitialAdResult obj)
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData _) =>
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
