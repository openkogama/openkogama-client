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

    public bool IsPromotionOrAdWithoutPromotionAvailable { get => default; }

    public RegisteredPromotionController() { }

    public void Initialize()
    {
        enabled = true;
        joinTheElitePromoInterval = MVGameControllerBase.Game.EliteSettings.ElitePromotionInterval;
        embedded = MVGameControllerBase.GameSessionData.embedded;
        subscriber = MVClientSettings.IsSubscriber();
        timeBeforeShownPromotion = Mathf.Min(playFromKogamaPromoInterval, joinTheElitePromoInterval);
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
    private void OnChangeMode(SpawnRoleModeType type) { }
    public void ShowPromotionOrAd(UnityAction<bool, bool> onPop) { }
    private void ShowAdWithoutPromotion() { }
    private void OnAdWithoutPromotionCallback(InterstitialAdResult obj) { }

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

    public void ShowRegisteredPromotion() { }
    public void OnRegisteredPromotionShownCallback(InterstitialAdResult obj) { }
    private void OnDestroy() { }
}
