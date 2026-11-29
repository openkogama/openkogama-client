using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TouristPromotion : MonoBehaviour
{
    [SerializeField]
    private RectTransform promotionImageParent;
    [SerializeField]
    private CanvasGroup canvasGroup;
    [SerializeField]
    private UnityEngine.UI.Text promotionHeader;
    [SerializeField]
    private TouristPromotionLooksData looksData;
    [SerializeField]
    private GameObject adIcon;
    protected bool promotionShowsAd;
    protected bool embedded;

    public TouristPromotion() { }

    public static void TPLog(string msg) { }
    protected virtual void Start() { }
    public void Initialize(bool withAd) { }
    public void OnRegisterClicked() { }
    public void OnLoginClicked() { }
    public virtual void OnContinueClicked() { }
    private IEnumerator FadeOutAndPopPromotion() { return default; }
}
