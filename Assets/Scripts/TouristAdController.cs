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

    public bool IsPromotionOrAdWithoutPromotionAvailable { get => default; }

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

    private bool IsPromotionAvailable() { return default; }
    private bool IsAdWithoutPromotionAvailable() { return default; }

    private void OnChangeMode(SpawnRoleModeType type)
    {
        if (type == SpawnRoleModeType.Dead)
        {
            eligableForPromotion = true;
        }
    }

    private void OnPromotionPopped()
    {
        if (onPromotionWasPopped != null)
        {
            onPromotionWasPopped(arg0: true, withAd);
        }
    }

    public void ShowPromotionOrAd(UnityAction<bool, bool> onPop) { }
    private void ShowPromotion(bool withAd) { }
    private void ShowAdWithoutPromotion(bool withAd) { }
    private void OnAdWithoutPromotionCallback(InterstitialAdResult obj) { }

    public void ShowAd()
    {
        MVGameControllerBase.AdManager.RequestInterstitial(InterstitialAdResult, AdContext.TouristPromotion);
    }

    private void OnAdCallback(InterstitialAdResult obj) { }
    private void OnDestroy() { }
}
