using System;
using Assets.Scripts.AdIntegration;
using MV.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class RegisteredPromotionController : MonoBehaviour, IRegisterPromotionAdController, IPromotionController
{
    [SerializeField]
    private RegisteredPromotionPopup registeredPromotionPopupPrefab;
    [SerializeField]
    private RegisteredPromotionPopup registeredElitePromotionPopupPrefab;
    [SerializeField]
    private float playFromKogamaPromoInterval;
    [SerializeField]
    private float joinTheElitePromoInterval;
    [SerializeField]
    private EmbeddedPlayerConfig embeddedPlayerConfig;
    private float timer;
    private bool embedded;
    private bool subscriber;
    private bool showTouristPromotion;
    private float timeBeforeShownPromotion;
    private UnityAction<bool, bool> onPromotionWasPopped;
    private bool eligibleForPromotionOrAd;

    public bool IsPromotionOrAdWithoutPromotionAvailable { get => default; }

    public RegisteredPromotionController() { }

    public void Initialize() { }
    private void Update() { }
    private bool IsPromotionAvailable() { return default; }
    private bool IsAdWithoutPromotionAvailable() { return default; }
    private void OnChangeMode(SpawnRoleModeType type) { }
    public void ShowPromotionOrAd(UnityAction<bool, bool> onPop) { }
    private void ShowAdWithoutPromotion() { }
    private void OnAdWithoutPromotionCallback(InterstitialAdResult obj) { }
    private void ShowRegisteredPromotionPopup() { }
    private void PushPromotionSlide(RegisteredPromotionPopup popupPrefab, bool isEmbeddedPromotion) { }
    private void OnPromotionPop() { }
    public void ShowRegisteredPromotion() { }
    public void OnRegisteredPromotionShownCallback(InterstitialAdResult obj) { }
    private void OnDestroy() { }
}
