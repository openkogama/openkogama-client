using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RegisteredPromotionPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text promotionHeader;
    [SerializeField]
    private RectTransform promotionImageParent;
    [SerializeField]
    private UnityEngine.UI.Text redirectButtonURLText;
    [SerializeField]
    private TouristPromotionLooksData looksData;
    [SerializeField]
    private GameObject goToKogamaPopupPrefab;
    [SerializeField]
    private CanvasGroup canvasGroup;
    [SerializeField]
    private UnityEngine.UI.Button continueButton;
    [SerializeField]
    private Image adIcon;
    private bool waitingForAd;
    private float startTime;
    private float timeoutDelay;
    private bool withAd;

    public RegisteredPromotionPopup() { }

    public void Initialize(bool isEmbeddedPromotion, bool withAd) { }
    protected void OnDestroy() { }
    public void KogamaRedirect() { }
    public void OnContinueClicked() { }
    public void OnViewAdClicked() { }
    private IEnumerator FadeOutAndPopPromotion() { return default; }
    private void OnWinningConditionFulfilled(IWinningCondition winningCondition) { }
    private void ShowGoToKogamaPopup() { }
    private void Update() { }
}
